using WordGame.Data;
using WordGame.Models;

namespace WordGame.Services;

/// <summary>
/// 6 Sefer tekrar algoritması:
/// - Bir kelimeyi "öğrenmiş" saymak için 6 kez üst üste doğru cevap gerekir.
/// - Yanlış cevapta streak sıfırlanır.
/// - 6 kez doğru bilindikten sonra aralıklı tekrar: 1 gün, 1 hafta, 1 ay, 3 ay, 6 ay, 1 yıl
/// - Tüm 6 aralık tamamlanırsa kelime "öğrenildi" havuzuna alınır.
/// </summary>
public class QuizService
{
    private readonly int _userId;
    private static readonly TimeSpan[] ReviewIntervals = {
        TimeSpan.FromDays(1),
        TimeSpan.FromDays(7),
        TimeSpan.FromDays(30),
        TimeSpan.FromDays(90),
        TimeSpan.FromDays(180),
        TimeSpan.FromDays(365)
    };

    public QuizService(int userId) => _userId = userId;

    /// <summary>
    /// Bugünkü quiz için kelime listesi oluşturur:
    /// 1. Tekrar zamanı gelen bilinen kelimeler
    /// 2. Henüz 6 streaki tamamlanmamış kelimeler
    /// 3. Yeni kelimeler (kullanıcı limitine kadar)
    /// </summary>
    public List<Word> GetTodaysWords(int dailyNewCount)
    {
        var today = DateTime.Today;
        var allWords = DatabaseHelper.GetAllWords();
        var progressMap = DatabaseHelper.GetAllProgress(_userId)
            .ToDictionary(p => p.WordID);

        var result = new List<Word>();
        var usedIds = new HashSet<int>();

        // 1. Tekrar vakti gelen kelimeler (ReviewStage 1-6 arası, NextReviewDate <= bugün)
        foreach (var w in allWords)
        {
            if (progressMap.TryGetValue(w.WordID, out var p)
                && !p.IsLearned
                && p.ReviewStage > 0
                && p.NextReviewDate.HasValue
                && p.NextReviewDate.Value.Date <= today)
            {
                result.Add(w);
                usedIds.Add(w.WordID);
            }
        }

        // 2. Streak devam eden (streak > 0, stage == 0, daha önce görülmüş ama bitmemiş)
        foreach (var w in allWords)
        {
            if (usedIds.Contains(w.WordID)) continue;
            if (progressMap.TryGetValue(w.WordID, out var p)
                && !p.IsLearned
                && p.ReviewStage == 0
                && p.CorrectStreak > 0)
            {
                result.Add(w);
                usedIds.Add(w.WordID);
            }
        }

        // 3. Yeni kelimeler
        var newWords = allWords
            .Where(w => !progressMap.ContainsKey(w.WordID) && !usedIds.Contains(w.WordID))
            .Take(dailyNewCount)
            .ToList();
        result.AddRange(newWords);

        return result;
    }

    /// <summary>
    /// Cevabı işler ve ilerlemeyi günceller.
    /// </summary>
    public (bool streakCompleted, bool fullyLearned) ProcessAnswer(int wordId, bool correct)
    {
        var p = DatabaseHelper.GetProgress(_userId, wordId) ?? new UserWordProgress
        {
            UserID = _userId,
            WordID = wordId
        };

        var now = DateTime.Now;
        p.LastSeen = now;

        if (correct)
        {
            p.TotalCorrect++;
            p.CorrectStreak++;

            if (p.ReviewStage == 0)
            {
                // Henüz ilk 6'yı tamamlama aşaması
                if (p.CorrectStreak >= 6)
                {
                    // İlk 6 tamamlandı → aralıklı tekrara geç
                    p.CorrectStreak = 0;
                    p.ReviewStage = 1;
                    p.NextReviewDate = DateTime.Today.Add(ReviewIntervals[0]);
                    DatabaseHelper.UpsertProgress(p);
                    return (true, false);
                }
            }
            else
            {
                // Aralıklı tekrar aşaması
                if (p.ReviewStage >= 6)
                {
                    // Tüm aşamalar tamamlandı
                    p.IsLearned = true;
                    p.ReviewStage = 6;
                    DatabaseHelper.UpsertProgress(p);
                    return (false, true);
                }
                else
                {
                    p.ReviewStage++;
                    if (p.ReviewStage <= 6)
                        p.NextReviewDate = DateTime.Today.Add(ReviewIntervals[p.ReviewStage - 1]);
                    if (p.ReviewStage >= 6)
                    {
                        p.IsLearned = true;
                        DatabaseHelper.UpsertProgress(p);
                        return (false, true);
                    }
                }
            }
        }
        else
        {
            p.TotalWrong++;
            p.CorrectStreak = 0;
            p.ReviewStage = 0;   // Başa döner
            p.NextReviewDate = null;
        }

        DatabaseHelper.UpsertProgress(p);
        return (false, false);
    }

    public (int learned, int inProgress, int notStarted, double accuracy) GetStats()
    {
        var all = DatabaseHelper.GetAllProgress(_userId);
        int learned = all.Count(p => p.IsLearned);
        int inProgress = all.Count(p => !p.IsLearned && (p.CorrectStreak > 0 || p.ReviewStage > 0));
        int totalWords = DatabaseHelper.GetTotalWordCount();
        int notStarted = totalWords - all.Count;

        int totalCorrect = all.Sum(p => p.TotalCorrect);
        int totalAnswers = totalCorrect + all.Sum(p => p.TotalWrong);
        double accuracy = totalAnswers == 0 ? 0 : (double)totalCorrect / totalAnswers * 100;

        return (learned, inProgress, notStarted, accuracy);
    }

    public List<(Word word, UserWordProgress progress)> GetProgressDetails()
    {
        var words = DatabaseHelper.GetAllWords().ToDictionary(w => w.WordID);
        var progresses = DatabaseHelper.GetAllProgress(_userId);
        var result = new List<(Word, UserWordProgress)>();
        foreach (var p in progresses)
        {
            if (words.TryGetValue(p.WordID, out var word))
                result.Add((word, p));
        }
        return result.OrderByDescending(x => x.Item2.ReviewStage).ToList();
    }
}

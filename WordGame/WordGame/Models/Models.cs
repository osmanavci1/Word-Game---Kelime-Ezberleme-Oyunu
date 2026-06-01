namespace WordGame.Models;

public class User
{
    public int UserID { get; set; }
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string Email { get; set; } = "";
    public int DailyNewWordCount { get; set; } = 10;
}

public class Word
{
    public int WordID { get; set; }
    public string EngWordName { get; set; } = "";
    public string TurWordName { get; set; } = "";
    public string Picture { get; set; } = "";
    public string AudioPath { get; set; } = "";
    public List<WordSample> Samples { get; set; } = new();
}

public class WordSample
{
    public int WordSamplesID { get; set; }
    public int WordID { get; set; }
    public string Sample { get; set; } = "";
}

public class UserWordProgress
{
    public int ProgressID { get; set; }
    public int UserID { get; set; }
    public int WordID { get; set; }
    public int CorrectStreak { get; set; }      // Ardışık doğru sayısı (max 6)
    public int TotalCorrect { get; set; }
    public int TotalWrong { get; set; }
    public DateTime? LastSeen { get; set; }
    public DateTime? NextReviewDate { get; set; }
    public bool IsLearned { get; set; }
    public int ReviewStage { get; set; }         // 0-6: hangi aşamada (gün/hafta/ay...)
}

public class QuizSession
{
    public int SessionID { get; set; }
    public int UserID { get; set; }
    public DateTime SessionDate { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
}

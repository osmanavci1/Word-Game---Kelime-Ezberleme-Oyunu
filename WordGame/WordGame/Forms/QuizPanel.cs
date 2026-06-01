using WordGame.Data;
using WordGame.Models;
using WordGame.Services;

namespace WordGame.Forms;

public class QuizPanel : Panel
{
    private readonly User _user;
    private readonly QuizService _quiz;
    private readonly List<Word> _words;
    private int _currentIndex = 0;
    private int _correct = 0, _wrong = 0;
    private bool _answered = false;

    private Label lblProgress = null!, lblQuestion = null!, lblStreak = null!, lblFeedback = null!;
    private Button[] _optionButtons = null!;
    private Panel pnlResult = null!;
    private PictureBox picWord = null!;

    public QuizPanel(User user, QuizService quiz, List<Word> words)
    {
        _user = user;
        _quiz = quiz;
        _words = words.OrderBy(_ => Guid.NewGuid()).ToList(); // Shuffle
        BackColor = Color.Transparent;
        Build();
        ShowQuestion();
    }

    private void Build()
    {
        lblProgress = new Label { Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(0, 0) };

        var lblTitle = new Label { Text = "🎯 Quiz", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 25) };

        lblStreak = new Label { Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(237, 137, 54),
            AutoSize = true, Location = new Point(0, 60) };

       
        var card = new Panel { Location = new Point(0, 95), Size = new Size(760, 160),
            BackColor = Color.FromArgb(26, 32, 53) };

        picWord = new PictureBox { Location = new Point(600, 10), Size = new Size(140, 140),
            SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };

        lblQuestion = new Label { Text = "", Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.FromArgb(99, 179, 237), AutoSize = false, Size = new Size(580, 80),
            TextAlign = ContentAlignment.MiddleLeft, Location = new Point(20, 20) };

        var lblHint = new Label { Text = "Bu kelimenin Türkçe karşılığı nedir?",
            Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(20, 120) };

        card.Controls.AddRange(new Control[] { picWord, lblQuestion, lblHint });

       
        _optionButtons = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            int row = i / 2, col = i % 2;
            _optionButtons[i] = new Button
            {
                Location = new Point(col * 390, 275 + row * 65),
                Size = new Size(375, 52),
                Font = new Font("Segoe UI", 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 55, 72),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Tag = i
            };
            _optionButtons[i].FlatAppearance.BorderSize = 1;
            _optionButtons[i].FlatAppearance.BorderColor = Color.FromArgb(74, 85, 104);
            int idx = i;
            _optionButtons[i].Click += (_, _) => HandleAnswer(idx);
        }

        lblFeedback = new Label { Text = "", Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 410) };

        var btnNext = new Button { Text = "Sonraki ▶", Location = new Point(600, 405), Size = new Size(160, 40),
            BackColor = Color.FromArgb(66, 153, 225), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand, Visible = false };
        btnNext.FlatAppearance.BorderSize = 0;
        btnNext.Click += (_, _) =>
        {
            btnNext.Visible = false;
            lblFeedback.Text = "";
            foreach (var b in _optionButtons)
            {
                b.BackColor = Color.FromArgb(45, 55, 72);
                b.FlatAppearance.BorderColor = Color.FromArgb(74, 85, 104);
                b.Enabled = true;
            }
            _answered = false;
            _currentIndex++;
            if (_currentIndex >= _words.Count) ShowResult();
            else ShowQuestion();
        };

        
        btnNext.Name = "btnNext";

        pnlResult = new Panel { Location = new Point(0, 0), Size = new Size(760, 500),
            BackColor = Color.FromArgb(23, 25, 45), Visible = false };
        BuildResultPanel();

        Controls.AddRange(new Control[] { lblProgress, lblTitle, lblStreak, card });
        foreach (var b in _optionButtons) Controls.Add(b);
        Controls.AddRange(new Control[] { lblFeedback, btnNext, pnlResult });
    }

    private List<Word> GetOptions(Word correct)
    {
        var all = DatabaseHelper.GetAllWords().Where(w => w.WordID != correct.WordID).ToList();
        var rng = new Random();
        var wrong = all.OrderBy(_ => rng.Next()).Take(3).ToList();
        var opts = new List<Word>(wrong) { correct };
        return opts.OrderBy(_ => rng.Next()).ToList();
    }

    private List<Word>? _currentOptions;
    private Word? _currentWord;

    private void ShowQuestion()
    {
        _currentWord = _words[_currentIndex];
        _currentOptions = GetOptions(_currentWord);

        lblProgress.Text = $"Soru {_currentIndex + 1} / {_words.Count}";

        var prog = DatabaseHelper.GetProgress(_user.UserID, _currentWord.WordID);
        int streak = prog?.CorrectStreak ?? 0;
        int stage = prog?.ReviewStage ?? 0;
        string streakTxt = stage > 0 ? $"📅 Tekrar Aşaması {stage}/6" : $"🔥 Streak: {streak}/6";
        lblStreak.Text = streakTxt;

        lblQuestion.Text = _currentWord.EngWordName;

       
        var sample = _currentWord.Samples.FirstOrDefault();
        if (sample != null)
        {
            var masked = sample.Sample.Replace(_currentWord.EngWordName, "______", StringComparison.OrdinalIgnoreCase);
            lblQuestion.Text = _currentWord.EngWordName;
        }

        
        if (!string.IsNullOrEmpty(_currentWord.Picture) && File.Exists(_currentWord.Picture))
        {
            try { picWord.Image = Image.FromFile(_currentWord.Picture); }
            catch { picWord.Image = null; }
        }
        else picWord.Image = null;

        var labels = new[] { "A", "B", "C", "D" };
        for (int i = 0; i < 4; i++)
            _optionButtons[i].Text = $"  {labels[i]})  {_currentOptions[i].TurWordName}";
    }

    private void HandleAnswer(int idx)
    {
        if (_answered) return;
        _answered = true;

        var chosen = _currentOptions![idx];
        bool isCorrect = chosen.WordID == _currentWord!.WordID;

        var (streakDone, fullyLearned) = _quiz.ProcessAnswer(_currentWord.WordID, isCorrect);

        
        for (int i = 0; i < 4; i++)
        {
            _optionButtons[i].Enabled = false;
            if (_currentOptions[i].WordID == _currentWord.WordID)
            {
                _optionButtons[i].BackColor = Color.FromArgb(72, 187, 120);
                _optionButtons[i].FlatAppearance.BorderColor = Color.FromArgb(72, 187, 120);
            }
            else if (i == idx && !isCorrect)
            {
                _optionButtons[i].BackColor = Color.FromArgb(245, 101, 101);
                _optionButtons[i].FlatAppearance.BorderColor = Color.FromArgb(245, 101, 101);
            }
        }

        if (isCorrect)
        {
            _correct++;
            lblFeedback.ForeColor = Color.FromArgb(72, 187, 120);
            if (fullyLearned) lblFeedback.Text = "🎉 Bu kelimeyi tamamen öğrendiniz!";
            else if (streakDone) lblFeedback.Text = "✅ 6 streak tamamlandı! Tekrar planlandı.";
            else lblFeedback.Text = "✅ Doğru!";
        }
        else
        {
            _wrong++;
            lblFeedback.ForeColor = Color.FromArgb(245, 101, 101);
            lblFeedback.Text = $"❌ Yanlış! Doğru: {_currentWord.TurWordName}";
        }

        var btnNext = Controls.Find("btnNext", false).FirstOrDefault() as Button;
        if (btnNext != null) btnNext.Visible = true;
    }

    private void BuildResultPanel()
    {
        pnlResult.Controls.Clear();
        
    }

    private void ShowResult()
    {
        foreach (var b in _optionButtons) b.Visible = false;
        lblQuestion.Visible = false;
        Controls.Find("btnNext", false).FirstOrDefault()!.Visible = false;

        pnlResult.Visible = true;
        pnlResult.Controls.Clear();

        int total = _correct + _wrong;
        double pct = total == 0 ? 0 : (double)_correct / total * 100;
        string grade = pct >= 80 ? "🏆 Harika!" : pct >= 60 ? "👍 İyi!" : "💪 Daha çok çalış!";

        DatabaseHelper.SaveSession(_user.UserID, total, _correct);

        var lblR = new Label { Text = "Quiz Tamamlandı!", Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(200, 50) };

        var lblScore = new Label { Text = $"{grade}", Font = new Font("Segoe UI", 36, FontStyle.Bold),
            ForeColor = pct >= 60 ? Color.FromArgb(72,187,120) : Color.FromArgb(245,101,101),
            AutoSize = true, Location = new Point(250, 120) };

        var lblDetails = new Label
        {
            Text = $"Doğru: {_correct}   Yanlış: {_wrong}   Başarı: %{pct:F0}",
            Font = new Font("Segoe UI", 14), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(160, 200)
        };

        var btnHome = new Button { Text = "Ana Sayfaya Dön", Location = new Point(270, 270), Size = new Size(220, 44),
            BackColor = Color.FromArgb(66,153,225), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 12, FontStyle.Bold), Cursor = Cursors.Hand };
        btnHome.FlatAppearance.BorderSize = 0;
        btnHome.Click += (_, _) =>
        {
           
            var main = FindForm();
            if (main is MainForm mf)
            {
               
                var dash = new DashboardPanel(_user, _quiz);
                dash.Dock = DockStyle.Fill;
                Parent!.Controls.Clear();
                Parent.Controls.Add(dash);
            }
        };

        pnlResult.Controls.AddRange(new Control[] { lblR, lblScore, lblDetails, btnHome });
    }
}

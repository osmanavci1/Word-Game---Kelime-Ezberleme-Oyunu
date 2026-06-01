using WordGame.Models;
using WordGame.Services;

namespace WordGame.Forms;

public class DashboardPanel : Panel
{
    public DashboardPanel(User user, QuizService quiz)
    {
        BackColor = Color.Transparent;
        AutoScroll = true;

        var (learned, inProgress, notStarted, accuracy) = quiz.GetStats();
        int total = learned + inProgress + notStarted;
        var todayWords = quiz.GetTodaysWords(user.DailyNewWordCount);

        // Title
        var lblTitle = new Label
        {
            Text = $"Hoş geldin, {user.UserName}! 👋",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(0, 0)
        };

        var lblSub = new Label
        {
            Text = $"Bugün {todayWords.Count} kelime seni bekliyor.",
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.FromArgb(160, 174, 192),
            AutoSize = true,
            Location = new Point(0, 45)
        };

        // Stat cards
        var cards = new[]
        {
            ("✅ Öğrenilen", learned.ToString(), Color.FromArgb(72, 187, 120)),
            ("🔄 Devam Eden", inProgress.ToString(), Color.FromArgb(66, 153, 225)),
            ("📝 Başlanmamış", notStarted.ToString(), Color.FromArgb(237, 137, 54)),
            ("🎯 Doğruluk", $"%{accuracy:F0}", Color.FromArgb(159, 122, 234))
        };

        int cx = 0;
        foreach (var (title, val, color) in cards)
        {
            var card = MakeCard(title, val, color, new Point(cx, 90));
            Controls.Add(card);
            cx += 200;
        }

       
        var lblProg = new Label
        {
            Text = "Genel İlerleme",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(0, 210)
        };

        var progBg = new Panel { Location = new Point(0, 235), Size = new Size(780, 18), BackColor = Color.FromArgb(45, 55, 72) };
        int progW = total == 0 ? 0 : (int)(780.0 * learned / total);
        var progFg = new Panel { Location = new Point(0, 0), Size = new Size(progW, 18), BackColor = Color.FromArgb(72, 187, 120) };
        progBg.Controls.Add(progFg);

        var lblProgPct = new Label
        {
            Text = total == 0 ? "Henüz kelime yok" : $"{learned}/{total} kelime öğrenildi (%{(double)learned / total * 100:F0})",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(160, 174, 192),
            AutoSize = true,
            Location = new Point(0, 260)
        };

        
        var lblToday = new Label
        {
            Text = "Bugünkü Kelimeler",
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(0, 290)
        };

        var listView = new ListView
        {
            Location = new Point(0, 325),
            Size = new Size(780, 200),
            View = View.Details,
            BackColor = Color.FromArgb(26, 32, 53),
            ForeColor = Color.White,
            FullRowSelect = true,
            GridLines = false,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10)
        };
        listView.Columns.Add("İngilizce", 220);
        listView.Columns.Add("Türkçe", 220);
        listView.Columns.Add("Durum", 150);

        foreach (var w in todayWords.Take(15))
        {
            var prog = quiz.GetTodaysWords(user.DailyNewWordCount);
            var progressData = Data.DatabaseHelper.GetProgress(user.UserID, w.WordID);
            string status = progressData == null ? "🆕 Yeni"
                : progressData.ReviewStage > 0 ? $"📅 Tekrar {progressData.ReviewStage}/6"
                : $"🔥 Streak {progressData.CorrectStreak}/6";
            listView.Items.Add(new ListViewItem(new[] { w.EngWordName, w.TurWordName, status }));
        }

        Controls.AddRange(new Control[] { lblTitle, lblSub, lblProg, progBg, lblProgPct, lblToday, listView });
    }

    private Panel MakeCard(string title, string value, Color accent, Point loc)
    {
        var p = new Panel
        {
            Location = loc, Size = new Size(185, 85),
            BackColor = Color.FromArgb(26, 32, 53)
        };
        var top = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
        var lv = new Label { Text = value, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(12, 12) };
        var lt = new Label { Text = title, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(160, 174, 192), AutoSize = true, Location = new Point(12, 50) };
        p.Controls.AddRange(new Control[] { top, lv, lt });
        return p;
    }
}

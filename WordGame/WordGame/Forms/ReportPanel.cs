using System.Drawing.Printing;
using WordGame.Data;
using WordGame.Models;
using WordGame.Services;

namespace WordGame.Forms;

public class ReportPanel : Panel
{
    private readonly User _user;
    private readonly QuizService _quiz;

    public ReportPanel(User user, QuizService quiz)
    {
        _user = user;
        _quiz = quiz;
        BackColor = Color.Transparent;
        Build();
    }

    private void Build()
    {
        var lblTitle = new Label { Text = "📊 Analiz Raporu", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };

        var btnPrint = new Button { Text = "🖨️ Yazdır", Location = new Point(620, 5), Size = new Size(130, 36),
            BackColor = Color.FromArgb(66,153,225), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        btnPrint.FlatAppearance.BorderSize = 0;
        btnPrint.Click += PrintReport;

        // Stats
        var (learned, inProgress, notStarted, accuracy) = _quiz.GetStats();
        var sessions = DatabaseHelper.GetSessions(_user.UserID);
        int totalSessions = sessions.Count;
        int totalQ = sessions.Sum(s => s.TotalQuestions);
        int totalC = sessions.Sum(s => s.CorrectAnswers);

       
        var summaryCards = new[]
        {
            ("✅ Öğrenilen", learned.ToString(), Color.FromArgb(72,187,120)),
            ("🔄 Süreçte", inProgress.ToString(), Color.FromArgb(66,153,225)),
            ("📅 Oturum", totalSessions.ToString(), Color.FromArgb(159,122,234)),
            ("🎯 Doğruluk", $"%{accuracy:F1}", Color.FromArgb(237,137,54)),
        };

        int cx = 0;
        foreach (var (title, val, color) in summaryCards)
        {
            var card = MakeCard(title, val, color, new Point(cx, 50));
            Controls.Add(card);
            cx += 195;
        }

       
        var lblDetail = new Label { Text = "Kelime Detayları", Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 160) };

        var lv = new ListView { Location = new Point(0, 190), Size = new Size(780, 280),
            View = View.Details, BackColor = Color.FromArgb(26,32,53), ForeColor = Color.White,
            FullRowSelect = true, GridLines = false, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9) };
        lv.Columns.Add("Kelime", 150);
        lv.Columns.Add("Türkçe", 150);
        lv.Columns.Add("Doğru", 80);
        lv.Columns.Add("Yanlış", 80);
        lv.Columns.Add("Streak", 80);
        lv.Columns.Add("Aşama", 100);
        lv.Columns.Add("Durum", 140);

        var details = _quiz.GetProgressDetails();
        foreach (var (word, prog) in details)
        {
            int t = prog.TotalCorrect + prog.TotalWrong;
            double acc = t == 0 ? 0 : (double)prog.TotalCorrect / t * 100;
            string status = prog.IsLearned ? "✅ Öğrenildi"
                : prog.ReviewStage > 0 ? $"📅 Tekrar {prog.ReviewStage}/6"
                : $"🔥 Streak {prog.CorrectStreak}/6";

            var item = new ListViewItem(new[]
            {
                word.EngWordName, word.TurWordName,
                prog.TotalCorrect.ToString(), prog.TotalWrong.ToString(),
                prog.CorrectStreak.ToString(), prog.ReviewStage.ToString(), status
            });

            if (prog.IsLearned) item.ForeColor = Color.FromArgb(72,187,120);
            else if (prog.ReviewStage > 0) item.ForeColor = Color.FromArgb(66,153,225);
            lv.Items.Add(item);
        }

        
        var lblSess = new Label { Text = "Son Oturumlar", Font = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 490) };

        var lvS = new ListView { Location = new Point(0, 520), Size = new Size(780, 130),
            View = View.Details, BackColor = Color.FromArgb(26,32,53), ForeColor = Color.White,
            FullRowSelect = true, GridLines = false, BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9) };
        lvS.Columns.Add("Tarih", 180);
        lvS.Columns.Add("Toplam", 100);
        lvS.Columns.Add("Doğru", 100);
        lvS.Columns.Add("Başarı", 120);

        foreach (var s in sessions.Take(10))
        {
            double sp = s.TotalQuestions == 0 ? 0 : (double)s.CorrectAnswers / s.TotalQuestions * 100;
            lvS.Items.Add(new ListViewItem(new[]
            { s.SessionDate.ToString("dd.MM.yyyy HH:mm"), s.TotalQuestions.ToString(),
              s.CorrectAnswers.ToString(), $"%{sp:F0}" }));
        }

        Controls.AddRange(new Control[] { lblTitle, btnPrint, lblDetail, lv, lblSess, lvS });
    }

    private Panel MakeCard(string title, string value, Color accent, Point loc)
    {
        var p = new Panel { Location = loc, Size = new Size(185, 85), BackColor = Color.FromArgb(26,32,53) };
        var top = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
        var lv = new Label { Text = value, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(12, 12) };
        var lt = new Label { Text = title, Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(160,174,192), AutoSize = true, Location = new Point(12, 50) };
        p.Controls.AddRange(new Control[] { top, lv, lt });
        return p;
    }

    private void PrintReport(object? s, EventArgs e)
    {
        var (learned, inProgress, notStarted, accuracy) = _quiz.GetStats();
        var details = _quiz.GetProgressDetails();
        var sessions = DatabaseHelper.GetSessions(_user.UserID);

        var pd = new PrintDocument();
        pd.PrintPage += (_, pe) =>
        {
            var g = pe.Graphics!;
            var page = pe.PageBounds;
            int y = 40, lm = 60;

            // Header
            using var titleFont = new Font("Arial", 18, FontStyle.Bold);
            using var hFont = new Font("Arial", 12, FontStyle.Bold);
            using var nFont = new Font("Arial", 10);
            using var sFont = new Font("Arial", 9);

            g.DrawString("WordGame - Analiz Raporu", titleFont, Brushes.Black, lm, y); y += 35;
            g.DrawString($"Kullanıcı: {_user.UserName}   Tarih: {DateTime.Now:dd.MM.yyyy}", nFont, Brushes.Gray, lm, y); y += 30;
            g.DrawLine(Pens.LightGray, lm, y, page.Width - lm, y); y += 15;

            g.DrawString("Özet İstatistikler", hFont, Brushes.DarkBlue, lm, y); y += 22;
            g.DrawString($"• Öğrenilen kelimeler: {learned}", nFont, Brushes.Black, lm + 10, y); y += 20;
            g.DrawString($"• Süreçte olan kelimeler: {inProgress}", nFont, Brushes.Black, lm + 10, y); y += 20;
            g.DrawString($"• Genel doğruluk oranı: %{accuracy:F1}", nFont, Brushes.Black, lm + 10, y); y += 20;
            g.DrawString($"• Toplam quiz oturumu: {sessions.Count}", nFont, Brushes.Black, lm + 10, y); y += 30;

            g.DrawLine(Pens.LightGray, lm, y, page.Width - lm, y); y += 15;
            g.DrawString("Kelime İlerleme Tablosu", hFont, Brushes.DarkBlue, lm, y); y += 22;

            // Table header
            g.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 250)), lm, y, page.Width - lm * 2, 20);
            g.DrawString("Kelime", sFont, Brushes.Black, lm + 2, y + 3);
            g.DrawString("Türkçe", sFont, Brushes.Black, lm + 120, y + 3);
            g.DrawString("Doğru", sFont, Brushes.Black, lm + 240, y + 3);
            g.DrawString("Yanlış", sFont, Brushes.Black, lm + 300, y + 3);
            g.DrawString("Durum", sFont, Brushes.Black, lm + 360, y + 3);
            y += 22;

            foreach (var (word, prog) in details.Take(30))
            {
                if (y > page.Height - 80) break;
                string status = prog.IsLearned ? "Öğrenildi"
                    : prog.ReviewStage > 0 ? $"Tekrar {prog.ReviewStage}/6"
                    : $"Streak {prog.CorrectStreak}/6";
                g.DrawString(word.EngWordName, sFont, Brushes.Black, lm + 2, y);
                g.DrawString(word.TurWordName, sFont, Brushes.Black, lm + 120, y);
                g.DrawString(prog.TotalCorrect.ToString(), sFont, Brushes.Black, lm + 240, y);
                g.DrawString(prog.TotalWrong.ToString(), sFont, Brushes.Black, lm + 300, y);
                g.DrawString(status, sFont, prog.IsLearned ? Brushes.Green : Brushes.Black, lm + 360, y);
                y += 18;
            }

            g.DrawString($"WordGame © {DateTime.Now.Year}", sFont, Brushes.Gray, lm, page.Height - 50);
        };

        using var preview = new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 };
        preview.ShowDialog();
    }
}

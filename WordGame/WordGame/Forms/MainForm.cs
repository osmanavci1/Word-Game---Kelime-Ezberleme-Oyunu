using WordGame.Models;
using WordGame.Services;

namespace WordGame.Forms;

public class MainForm : Form
{
    private readonly User _user;
    private readonly QuizService _quiz;
    private Panel pnlSidebar = null!, pnlContent = null!;
    private Label lblWelcome = null!;

    public MainForm(User user)
    {
        _user = user;
        _quiz = new QuizService(user.UserID);
        InitializeComponent();
        ShowDashboard();
    }

    private void InitializeComponent()
    {
        Size = new Size(1100, 720);
        MinimumSize = new Size(900, 600);
        Text = $"WordGame - {_user.UserName}";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 35);

        // Sidebar
        pnlSidebar = new Panel
        {
            Width = 220,
            Dock = DockStyle.Left,
            BackColor = Color.FromArgb(26, 32, 53),
            Padding = new Padding(0, 20, 0, 20)
        };

        lblWelcome = new Label
        {
            Text = $"👤 {_user.UserName}",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = false,
            Width = 220,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 20)
        };

        var sep = new Panel { Location = new Point(20, 70), Size = new Size(180, 1), BackColor = Color.FromArgb(74, 85, 104) };

        var navItems = new[]
        {
            ("🏠  Ana Ekran",    (Action)ShowDashboard),
            ("📚  Kelimeler",    (Action)ShowWords),
            ("🎯  Quiz Başlat",  (Action)ShowQuiz),
            ("🟩  Wordle",       (Action)ShowWordle),
            ("📊  Raporlar",     (Action)ShowReport),
            ("⚙️   Ayarlar",      (Action)ShowSettings),
        };

        int y = 90;
        foreach (var (text, action) in navItems)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(200, 44),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(160, 174, 192),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            var localAction = action;
            btn.Click += (_, _) =>
            {
                localAction();
                foreach (Control c in pnlSidebar.Controls)
                    if (c is Button b) { b.ForeColor = Color.FromArgb(160, 174, 192); b.BackColor = Color.Transparent; }
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(45, 55, 72);
            };
            pnlSidebar.Controls.Add(btn);
            y += 48;
        }

        var btnLogout = new Button
        {
            Text = "🚪  Çıkış",
            Location = new Point(10, 620),
            Size = new Size(200, 40),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(245, 101, 101),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Click += (_, _) => { Close(); };

        pnlSidebar.Controls.Add(lblWelcome);
        pnlSidebar.Controls.Add(sep);
        pnlSidebar.Controls.Add(btnLogout);

        // Content
        pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(23, 25, 45), Padding = new Padding(30) };

        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
    }

    private void SetContent(Control ctrl)
    {
        pnlContent.Controls.Clear();
        ctrl.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(ctrl);
    }

    private void ShowDashboard()
    {
        var p = new DashboardPanel(_user, _quiz);
        SetContent(p);
    }

    private void ShowWords()
    {
        SetContent(new WordListPanel(_user));
    }

    private void ShowQuiz()
    {
        var words = _quiz.GetTodaysWords(_user.DailyNewWordCount);
        if (words.Count == 0)
        {
            MessageBox.Show("🎉 Bugün tekrar edilecek kelime yok!\nYarın tekrar deneyin.", 
                "Harika!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        SetContent(new QuizPanel(_user, _quiz, words));
    }

    private void ShowWordle()
    {
        SetContent(new WordlePanel(_user));
    }

    private void ShowReport()
    {
        SetContent(new ReportPanel(_user, _quiz));
    }

    private void ShowSettings()
    {
        SetContent(new SettingsPanel(_user));
    }
}

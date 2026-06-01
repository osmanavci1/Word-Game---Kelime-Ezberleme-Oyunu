using WordGame.Data;
using WordGame.Models;

namespace WordGame.Forms;

public class LoginForm : Form
{
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!, btnRegister = null!;
    private Label lblTitle = null!, lblStatus = null!;
    private Panel pnlMain = null!;

    public User? LoggedInUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Size = new Size(480, 520);
        MinimumSize = new Size(480, 520);
        MaximumSize = new Size(480, 520);
        Text = "WordGame - Giriş";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 35);
        FormBorderStyle = FormBorderStyle.FixedSingle;

        // Logo / Title panel
        pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40) };
        pnlMain.BackColor = Color.Transparent;

        lblTitle = new Label
        {
            Text = "🎓 WordGame",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(99, 179, 237),
            AutoSize = true,
            Location = new Point(100, 40)
        };

        var lblSub = new Label
        {
            Text = "6 Sefer Tekrar ile Kelime Öğren",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(160, 174, 192),
            AutoSize = true,
            Location = new Point(90, 95)
        };

        var lblUser = MakeLabel("Kullanıcı Adı", new Point(60, 155));
        txtUsername = MakeTextBox("", new Point(60, 178), 360, false);

        var lblPass = MakeLabel("Şifre", new Point(60, 225));
        txtPassword = MakeTextBox("", new Point(60, 248), 360, true);

        btnLogin = MakeButton("Giriş Yap", new Point(60, 310), Color.FromArgb(66, 153, 225));
        btnLogin.Click += BtnLogin_Click;

        btnRegister = MakeButton("Kayıt Ol", new Point(60, 365), Color.FromArgb(72, 187, 120));
        btnRegister.Click += BtnRegister_Click;

        lblStatus = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(245, 101, 101),
            AutoSize = true,
            Location = new Point(60, 415)
        };

        pnlMain.Controls.AddRange(new Control[]
        { lblTitle, lblSub, lblUser, txtUsername, lblPass, txtPassword,
          btnLogin, btnRegister, lblStatus });

        Controls.Add(pnlMain);

        AcceptButton = btnLogin;
    }

    private Label MakeLabel(string text, Point loc) => new Label
    {
        Text = text, Font = new Font("Segoe UI", 9, FontStyle.Bold),
        ForeColor = Color.FromArgb(160, 174, 192), AutoSize = true, Location = loc
    };

    private TextBox MakeTextBox(string placeholder, Point loc, int width, bool isPass)
    {
        var tb = new TextBox
        {
            Location = loc, Width = width, Height = 36,
            Font = new Font("Segoe UI", 11),
            BackColor = Color.FromArgb(45, 55, 72),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Text = placeholder
        };
        if (isPass) tb.PasswordChar = '●';
        return tb;
    }

    private Button MakeButton(string text, Point loc, Color color)
    {
        var btn = new Button
        {
            Text = text, Location = loc, Size = new Size(360, 42),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = color, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        lblStatus.Text = "";
        var user = DatabaseHelper.LoginUser(txtUsername.Text.Trim(), txtPassword.Text);
        if (user == null)
        {
            lblStatus.Text = "❌ Kullanıcı adı veya şifre hatalı!";
            return;
        }
        LoggedInUser = user;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        var form = new RegisterForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            lblStatus.ForeColor = Color.FromArgb(72, 187, 120);
            lblStatus.Text = "✅ Kayıt başarılı! Giriş yapabilirsiniz.";
        }
    }
}

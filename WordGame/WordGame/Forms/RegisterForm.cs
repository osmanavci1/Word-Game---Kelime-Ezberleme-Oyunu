using WordGame.Data;

namespace WordGame.Forms;

public class RegisterForm : Form
{
    private TextBox txtUser = null!, txtPass = null!, txtPass2 = null!, txtEmail = null!;
    private Label lblStatus = null!;

    public RegisterForm()
    {
        Size = new Size(440, 460);
        MaximumSize = Size; MinimumSize = Size;
        Text = "Kayıt Ol";
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(18, 18, 35);
        FormBorderStyle = FormBorderStyle.FixedSingle;

        var lbl = new Label { Text = "Yeni Hesap Oluştur", Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(99, 179, 237), AutoSize = true, Location = new Point(80, 30) };

        txtUser  = Field("Kullanıcı Adı", new Point(40, 90), false);
        txtEmail = Field("E-posta", new Point(40, 150), false);
        txtPass  = Field("Şifre", new Point(40, 210), true);
        txtPass2 = Field("Şifre Tekrar", new Point(40, 270), true);

        var btn = new Button { Text = "Kayıt Ol", Location = new Point(40, 330), Size = new Size(350, 42),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(72, 187, 120), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) =>
        {
            if (txtUser.Text.Trim().Length < 3) { ShowErr("Kullanıcı adı en az 3 karakter olmalı."); return; }
            if (txtPass.Text.Length < 6) { ShowErr("Şifre en az 6 karakter olmalı."); return; }
            if (txtPass.Text != txtPass2.Text) { ShowErr("Şifreler eşleşmiyor."); return; }
            if (DatabaseHelper.UserExists(txtUser.Text.Trim())) { ShowErr("Bu kullanıcı adı zaten alınmış."); return; }
            DatabaseHelper.RegisterUser(txtUser.Text.Trim(), txtPass.Text, txtEmail.Text.Trim());
            DialogResult = DialogResult.OK;
            Close();
        };

        lblStatus = new Label { Text = "", Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(245, 101, 101), AutoSize = true, Location = new Point(40, 385) };

        Controls.AddRange(new Control[] { lbl, txtUser, txtEmail, txtPass, txtPass2, btn, lblStatus });
        AcceptButton = btn;
    }

    private TextBox Field(string hint, Point loc, bool pass)
    {
        var lbl = new Label { Text = hint, Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(160,174,192), AutoSize = true, Location = new Point(loc.X, loc.Y - 16) };
        Controls.Add(lbl);
        var tb = new TextBox { Location = loc, Width = 350, Font = new Font("Segoe UI", 11),
            BackColor = Color.FromArgb(45,55,72), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        if (pass) tb.PasswordChar = '●';
        return tb;
    }

    private void ShowErr(string msg) { lblStatus.ForeColor = Color.FromArgb(245,101,101); lblStatus.Text = "❌ " + msg; }
}

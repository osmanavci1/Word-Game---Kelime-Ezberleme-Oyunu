using WordGame.Data;
using WordGame.Models;

namespace WordGame.Forms;

public class SettingsPanel : Panel
{
    private readonly User _user;
    private NumericUpDown numDailyWords = null!;

    public SettingsPanel(User user)
    {
        _user = user;
        BackColor = Color.Transparent;
        Build();
    }

    private void Build()
    {
        var lblTitle = new Label { Text = "⚙️ Ayarlar", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };

        var card = new Panel { Location = new Point(0, 50), Size = new Size(500, 320),
            BackColor = Color.FromArgb(26,32,53) };

        var lblSection = new Label { Text = "Öğrenme Ayarları", Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.FromArgb(99,179,237), AutoSize = true, Location = new Point(20, 20) };

        var sep = new Panel { Location = new Point(20, 50), Size = new Size(460, 1),
            BackColor = Color.FromArgb(74,85,104) };

        var lblDaily = new Label { Text = "Günlük Yeni Kelime Sayısı",
            Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.White,
            AutoSize = true, Location = new Point(20, 70) };

        var lblDailyDesc = new Label { Text = "Her gün quiz'e eklenecek yeni kelime sayısı (1-50 arası)",
            Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(20, 93) };

        numDailyWords = new NumericUpDown
        {
            Location = new Point(20, 118), Size = new Size(100, 30),
            Minimum = 1, Maximum = 50, Value = _user.DailyNewWordCount,
            Font = new Font("Segoe UI", 12),
            BackColor = Color.FromArgb(45,55,72), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var sep2 = new Panel { Location = new Point(20, 170), Size = new Size(460, 1),
            BackColor = Color.FromArgb(74,85,104) };

        
        var lblAccount = new Label { Text = "Hesap Bilgileri", Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.FromArgb(99,179,237), AutoSize = true, Location = new Point(20, 185) };

        var lblUserInfo = new Label
        {
            Text = $"👤 Kullanıcı Adı: {_user.UserName}\n📧 E-posta: {(_user.Email ?? "Belirtilmemiş")}",
            Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(20, 215)
        };

        var btnSave = new Button
        {
            Text = "💾 Kaydet",
            Location = new Point(20, 265), Size = new Size(460, 40),
            BackColor = Color.FromArgb(72,187,120), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += (_, _) =>
        {
            _user.DailyNewWordCount = (int)numDailyWords.Value;
            DatabaseHelper.UpdateUserSettings(_user.UserID, _user.DailyNewWordCount);
            MessageBox.Show("✅ Ayarlar kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        card.Controls.AddRange(new Control[] { lblSection, sep, lblDaily, lblDailyDesc, numDailyWords, sep2, lblAccount, lblUserInfo, btnSave });

        
        var infoBox = new Panel { Location = new Point(0, 390), Size = new Size(500, 100),
            BackColor = Color.FromArgb(26,32,53) };

        var lblInfo = new Label
        {
            Text = "ℹ️ 6 Sefer Tekrar Algoritması Hakkında",
            Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(99,179,237),
            AutoSize = true, Location = new Point(15, 15)
        };
        var lblInfoTxt = new Label
        {
            Text = "Bir kelimeyi öğrenmek için 6 kez üst üste doğru cevaplamanız gerekir.\n" +
                   "Ardından 1 gün → 1 hafta → 1 ay → 3 ay → 6 ay → 1 yıl aralıklarla tekrar gösterilir.",
            Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(160,174,192),
            AutoSize = true, Location = new Point(15, 38)
        };
        infoBox.Controls.AddRange(new Control[] { lblInfo, lblInfoTxt });

        Controls.AddRange(new Control[] { lblTitle, card, infoBox });
    }
}

using WordGame.Data;
using WordGame.Models;

namespace WordGame.Forms;

public class WordListPanel : Panel
{
    private readonly User _user;
    private ListView _listView = null!;
    private List<Word> _words = new();

    public WordListPanel(User user)
    {
        _user = user;
        BackColor = Color.Transparent;
        Build();
        LoadWords();
    }

    private void Build()
    {
        var lblTitle = new Label { Text = "📚 Kelime Yönetimi", Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };

        var toolbar = new FlowLayoutPanel { Location = new Point(0, 45), AutoSize = true, BackColor = Color.Transparent, FlowDirection = FlowDirection.LeftToRight };

        toolbar.Controls.Add(MakeBtn("➕ Kelime Ekle", Color.FromArgb(72, 187, 120), BtnAdd));
        toolbar.Controls.Add(MakeBtn("✏️ Düzenle", Color.FromArgb(66, 153, 225), BtnEdit));
        toolbar.Controls.Add(MakeBtn("🗑️ Sil", Color.FromArgb(245, 101, 101), BtnDelete));

        _listView = new ListView
        {
            Location = new Point(0, 90), Size = new Size(900, 480),
            View = View.Details, BackColor = Color.FromArgb(26, 32, 53),
            ForeColor = Color.White, FullRowSelect = true, GridLines = false,
            BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10),
            MultiSelect = false
        };
        _listView.Columns.Add("ID", 50);
        _listView.Columns.Add("İngilizce", 200);
        _listView.Columns.Add("Türkçe", 200);
        _listView.Columns.Add("Örnek Cümle", 350);
        _listView.Columns.Add("Resim", 100);
        _listView.DoubleClick += (_, _) => BtnEdit(null, null!);

        Controls.AddRange(new Control[] { lblTitle, toolbar, _listView });
    }

    private Button MakeBtn(string text, Color color, EventHandler click)
    {
        var btn = new Button { Text = text, Size = new Size(140, 36), BackColor = color,
            ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0) };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += click;
        return btn;
    }

    private void LoadWords()
    {
        _words = DatabaseHelper.GetAllWords();
        _listView.Items.Clear();
        foreach (var w in _words)
        {
            var sample = w.Samples.FirstOrDefault()?.Sample ?? "-";
            if (sample.Length > 60) sample = sample[..60] + "…";
            var pic = string.IsNullOrEmpty(w.Picture) ? "-" : "✅";
            _listView.Items.Add(new ListViewItem(new[] { w.WordID.ToString(), w.EngWordName, w.TurWordName, sample, pic }));
        }
    }

    private void BtnAdd(object? s, EventArgs e)
    {
        var form = new WordEditForm(null);
        if (form.ShowDialog() == DialogResult.OK) LoadWords();
    }

    private void BtnEdit(object? s, EventArgs e)
    {
        if (_listView.SelectedItems.Count == 0) { MessageBox.Show("Lütfen bir kelime seçin."); return; }
        int id = int.Parse(_listView.SelectedItems[0].SubItems[0].Text);
        var word = _words.FirstOrDefault(w => w.WordID == id);
        var form = new WordEditForm(word);
        if (form.ShowDialog() == DialogResult.OK) LoadWords();
    }

    private void BtnDelete(object? s, EventArgs e)
    {
        if (_listView.SelectedItems.Count == 0) { MessageBox.Show("Lütfen bir kelime seçin."); return; }
        if (MessageBox.Show("Bu kelimeyi silmek istediğinizden emin misiniz?", "Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        int id = int.Parse(_listView.SelectedItems[0].SubItems[0].Text);
        DatabaseHelper.DeleteWord(id);
        LoadWords();
    }
}

public class WordEditForm : Form
{
    private TextBox txtEng = null!, txtTur = null!, txtPic = null!, txtAudio = null!;
    private FlowLayoutPanel pnlSamples = null!;
    private readonly Word? _word;
    private PictureBox picPreview = null!;

    public WordEditForm(Word? word)
    {
        _word = word;
        Size = new Size(600, 600);
        MinimumSize = Size;
        Text = word == null ? "Kelime Ekle" : "Kelimeyi Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(23, 25, 45);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        AutoScroll = true;

        BuildUI();
        if (word != null) FillForm(word);
    }

    private void BuildUI()
    {
        int y = 20;
        Controls.Add(Field("İngilizce Kelime *", ref txtEng, y)); y += 70;
        Controls.Add(Field("Türkçe Karşılığı *", ref txtTur, y)); y += 70;

        var lblPic = new Label { Text = "Resim Yolu", Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(160,174,192), AutoSize = true, Location = new Point(20, y) }; y += 20;
        txtPic = new TextBox { Location = new Point(20, y), Width = 400, Font = new Font("Segoe UI", 10),
            BackColor = Color.FromArgb(45,55,72), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        var btnBrowse = new Button { Text = "📂", Location = new Point(428, y), Size = new Size(40, 28),
            BackColor = Color.FromArgb(66,153,225), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        btnBrowse.FlatAppearance.BorderSize = 0;
        btnBrowse.Click += (_, _) => {
            using var dlg = new OpenFileDialog { Filter = "Resim|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
            if (dlg.ShowDialog() == DialogResult.OK) { txtPic.Text = dlg.FileName; LoadPreview(dlg.FileName); }
        };

        picPreview = new PictureBox { Location = new Point(480, y-20), Size = new Size(90, 70),
            SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(45,55,72) };

        Controls.AddRange(new Control[] { lblPic, txtPic, btnBrowse, picPreview });
        y += 70;

        Controls.Add(Field("Ses Dosyası Yolu", ref txtAudio, y)); y += 70;

        var lblSamples = new Label { Text = "Örnek Cümleler", Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(160,174,192), AutoSize = true, Location = new Point(20, y) }; y += 22;

        pnlSamples = new FlowLayoutPanel { Location = new Point(20, y), Size = new Size(530, 120),
            AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            BackColor = Color.Transparent };

        var btnAddSample = new Button { Text = "+ Cümle Ekle", Location = new Point(20, y + 125), Size = new Size(140, 30),
            BackColor = Color.FromArgb(66,153,225), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        btnAddSample.FlatAppearance.BorderSize = 0;
        btnAddSample.Click += (_, _) => AddSampleRow("");

        var btnSave = new Button { Text = "💾 Kaydet", Location = new Point(20, y + 170), Size = new Size(530, 42),
            BackColor = Color.FromArgb(72,187,120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11, FontStyle.Bold), Cursor = Cursors.Hand };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += Save;

        Controls.AddRange(new Control[] { pnlSamples, btnAddSample, btnSave });
        AddSampleRow("");
    }

    private Control Field(string label, ref TextBox tb, int y)
    {
        var p = new Panel { Location = new Point(20, y), Size = new Size(550, 60), BackColor = Color.Transparent };
        var lbl = new Label { Text = label, Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(160,174,192), AutoSize = true, Location = new Point(0, 0) };
        tb = new TextBox { Location = new Point(0, 20), Width = 540, Font = new Font("Segoe UI", 10),
            BackColor = Color.FromArgb(45,55,72), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        p.Controls.AddRange(new Control[] { lbl, tb });
        return p;
    }

    private void AddSampleRow(string text)
    {
        var row = new Panel { Size = new Size(520, 32), BackColor = Color.Transparent, Margin = new Padding(0,0,0,4) };
        var tb = new TextBox { Width = 460, Font = new Font("Segoe UI", 9),
            BackColor = Color.FromArgb(45,55,72), ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, Text = text, Location = new Point(0,2) };
        var btnDel = new Button { Text = "✕", Size = new Size(30, 26), Location = new Point(468, 2),
            BackColor = Color.FromArgb(245,101,101), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnDel.FlatAppearance.BorderSize = 0;
        btnDel.Click += (_, _) => { pnlSamples.Controls.Remove(row); };
        row.Controls.AddRange(new Control[] { tb, btnDel });
        pnlSamples.Controls.Add(row);
    }

    private void FillForm(Word w)
    {
        txtEng.Text = w.EngWordName;
        txtTur.Text = w.TurWordName;
        txtPic.Text = w.Picture;
        txtAudio.Text = w.AudioPath;
        pnlSamples.Controls.Clear();
        foreach (var s in w.Samples) AddSampleRow(s.Sample);
        if (!string.IsNullOrEmpty(w.Picture)) LoadPreview(w.Picture);
    }

    private void LoadPreview(string path)
    {
        try { picPreview.Image = Image.FromFile(path); } catch { }
    }

    private void Save(object? s, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEng.Text) || string.IsNullOrWhiteSpace(txtTur.Text))
        { MessageBox.Show("İngilizce ve Türkçe kelime zorunludur.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        var w = _word ?? new Word();
        w.EngWordName = txtEng.Text.Trim();
        w.TurWordName = txtTur.Text.Trim();
        w.Picture = txtPic.Text.Trim();
        w.AudioPath = txtAudio.Text.Trim();
        w.Samples = pnlSamples.Controls.OfType<Panel>()
            .Select(p => p.Controls.OfType<TextBox>().FirstOrDefault()?.Text.Trim())
            .Where(t => !string.IsNullOrEmpty(t))
            .Select(t => new WordSample { Sample = t! }).ToList();

        if (_word == null) DatabaseHelper.AddWord(w);
        else DatabaseHelper.UpdateWord(w);

        DialogResult = DialogResult.OK;
        Close();
    }
}

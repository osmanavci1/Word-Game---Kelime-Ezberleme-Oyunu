using WordGame.Data;
using WordGame.Models;

namespace WordGame.Forms;

public class WordlePanel : Panel
{
    private readonly User _user;
    private string _targetWord = "";
    private int _currentRow = 0;
    private string _currentGuess = "";
    private const int MaxTries = 6;
    private const int WordLen = 5;
    private Label[,] _grid = null!;
    private Label[] _keyboard = null!;
    private Label lblMessage = null!;
    private bool _gameOver = false;
    private Dictionary<char, Color> _letterColors = new();

    public WordlePanel(User user)
    {
        _user = user;
        BackColor = Color.Transparent;
        Build();
        StartGame();
    }

    private void Build()
    {
        var lblTitle = new Label { Text = "🟩 Wordle - Öğrenilen Kelimeler",
            Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White,
            AutoSize = true, Location = new Point(0, 0) };

        lblMessage = new Label { Text = "", Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(237, 137, 54), AutoSize = true, Location = new Point(150, 38) };

       
        _grid = new Label[MaxTries, WordLen];
        for (int r = 0; r < MaxTries; r++)
        {
            for (int c = 0; c < WordLen; c++)
            {
                var lbl = new Label
                {
                    Size = new Size(54, 54),
                    Location = new Point(150 + c * 60, 70 + r * 60),
                    BackColor = Color.FromArgb(26, 32, 53),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    Text = "",
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle
                };
                _grid[r, c] = lbl;
                Controls.Add(lbl);
            }
        }

        
        var rows = new[] { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" };
        _keyboard = new Label[26];
        int ky = 445;
        foreach (var row in rows)
        {
            int kx = 150 + (10 - row.Length) * 20;
            foreach (char ch in row)
            {
                var key = new Label
                {
                    Text = ch.ToString(),
                    Size = new Size(36, 36),
                    Location = new Point(kx, ky),
                    BackColor = Color.FromArgb(45, 55, 72),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.None,
                    Cursor = Cursors.Hand,
                    Tag = ch
                };
                key.Click += (s, _) => { if (!_gameOver) TypeLetter((char)((Label)s!).Tag); };
                _keyboard[ch - 'A'] = key;
                Controls.Add(key);
                kx += 40;
            }
            ky += 44;
        }

        
        var btnBack = MakeCtrlBtn("⌫", new Point(150, 572), BtnBackspace);
        var btnEnter = MakeCtrlBtn("ENTER", new Point(448, 572), BtnEnter);
        var btnNew = MakeCtrlBtn("🔄 Yeni", new Point(610, 10), (_, _) => StartGame());

        Controls.AddRange(new Control[] { lblTitle, lblMessage, btnBack, btnEnter, btnNew });
        KeyDown += WordlePanel_KeyDown;
    }

    private Button MakeCtrlBtn(string text, Point loc, EventHandler click)
    {
        var btn = new Button { Text = text, Location = loc, Size = new Size(80, 36),
            BackColor = Color.FromArgb(99, 179, 237), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += click;
        return btn;
    }

    private void StartGame()
    {
        _gameOver = false;
        _currentRow = 0;
        _currentGuess = "";
        _letterColors.Clear();
        lblMessage.Text = "";

        // Reset grid
        for (int r = 0; r < MaxTries; r++)
            for (int c = 0; c < WordLen; c++)
            {
                _grid[r, c].Text = "";
                _grid[r, c].BackColor = Color.FromArgb(26, 32, 53);
            }

        
        if (_keyboard != null)
            foreach (var k in _keyboard)
                if (k != null) k.BackColor = Color.FromArgb(45, 55, 72);

        
        var all = DatabaseHelper.GetAllWords().Where(w => w.EngWordName.Length == WordLen).ToList();
        if (all.Count == 0)
        {
            lblMessage.Text = "5 harfli kelime bulunamadı!";
            return;
        }
        var rng = new Random();
        _targetWord = all[rng.Next(all.Count)].EngWordName.ToUpper();
    }

    private void TypeLetter(char ch)
    {
        if (_gameOver || _currentGuess.Length >= WordLen) return;
        _currentGuess += ch;
        _grid[_currentRow, _currentGuess.Length - 1].Text = ch.ToString();
    }

    private void BtnBackspace(object? s, EventArgs e)
    {
        if (_gameOver || _currentGuess.Length == 0) return;
        _grid[_currentRow, _currentGuess.Length - 1].Text = "";
        _currentGuess = _currentGuess[..^1];
    }

    private void BtnEnter(object? s, EventArgs e)
    {
        if (_gameOver || _currentGuess.Length != WordLen) { lblMessage.Text = "5 harf girin!"; return; }
        lblMessage.Text = "";
        EvaluateGuess();
    }

    private void WordlePanel_KeyDown(object? sender, KeyEventArgs e)
    {
        if (_gameOver) return;
        if (e.KeyCode == Keys.Back) BtnBackspace(null, EventArgs.Empty);
        else if (e.KeyCode == Keys.Enter) BtnEnter(null, EventArgs.Empty);
        else if (e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z)
            TypeLetter((char)('A' + e.KeyCode - Keys.A));
    }

    private void EvaluateGuess()
    {
        var target = _targetWord.ToCharArray();
        var guess = _currentGuess.ToCharArray();
        var result = new Color[WordLen];
        var used = new bool[WordLen];

       
        for (int i = 0; i < WordLen; i++)
        {
            if (guess[i] == target[i]) { result[i] = Color.FromArgb(72, 187, 120); used[i] = true; }
        }
        
        for (int i = 0; i < WordLen; i++)
        {
            if (result[i] != Color.Empty) continue;
            for (int j = 0; j < WordLen; j++)
            {
                if (!used[j] && guess[i] == target[j]) { result[i] = Color.FromArgb(237, 187, 54); used[j] = true; break; }
            }
            if (result[i] == Color.Empty) result[i] = Color.FromArgb(74, 85, 104);
        }

        for (int i = 0; i < WordLen; i++)
        {
            _grid[_currentRow, i].BackColor = result[i];
            char ch = guess[i];
            
            if (ch >= 'A' && ch <= 'Z')
            {
                var existing = _keyboard[ch - 'A'].BackColor;
                if (result[i] == Color.FromArgb(72,187,120) || existing != Color.FromArgb(72,187,120))
                    _keyboard[ch - 'A'].BackColor = result[i];
            }
        }

        bool won = result.All(c => c == Color.FromArgb(72, 187, 120));
        if (won)
        {
            lblMessage.ForeColor = Color.FromArgb(72,187,120);
            lblMessage.Text = $"🎉 Tebrikler! Kelime: {_targetWord}";
            _gameOver = true;
            return;
        }

        _currentRow++;
        _currentGuess = "";

        if (_currentRow >= MaxTries)
        {
            lblMessage.ForeColor = Color.FromArgb(245,101,101);
            lblMessage.Text = $"❌ Bitti! Kelime: {_targetWord}";
            _gameOver = true;
        }
    }

    protected override bool IsInputKey(Keys keyData) => true;

    protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (Visible) Focus(); }
}

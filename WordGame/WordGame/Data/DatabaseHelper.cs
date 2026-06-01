using Microsoft.Data.Sqlite;
using WordGame.Models;

namespace WordGame.Data;

public static class DatabaseHelper
{
    private static string _dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "WordGame", "wordgame.db");

    public static string ConnectionString => $"Data Source={_dbPath}";

    public static void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_dbPath)!);
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                UserName TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                Email TEXT,
                DailyNewWordCount INTEGER DEFAULT 10
            );

            CREATE TABLE IF NOT EXISTS Words (
                WordID INTEGER PRIMARY KEY AUTOINCREMENT,
                EngWordName TEXT NOT NULL,
                TurWordName TEXT NOT NULL,
                Picture TEXT,
                AudioPath TEXT
            );

            CREATE TABLE IF NOT EXISTS WordSamples (
                WordSamplesID INTEGER PRIMARY KEY AUTOINCREMENT,
                WordID INTEGER NOT NULL,
                Sample TEXT NOT NULL,
                FOREIGN KEY(WordID) REFERENCES Words(WordID)
            );

            CREATE TABLE IF NOT EXISTS UserWordProgress (
                ProgressID INTEGER PRIMARY KEY AUTOINCREMENT,
                UserID INTEGER NOT NULL,
                WordID INTEGER NOT NULL,
                CorrectStreak INTEGER DEFAULT 0,
                TotalCorrect INTEGER DEFAULT 0,
                TotalWrong INTEGER DEFAULT 0,
                LastSeen TEXT,
                NextReviewDate TEXT,
                IsLearned INTEGER DEFAULT 0,
                ReviewStage INTEGER DEFAULT 0,
                UNIQUE(UserID, WordID),
                FOREIGN KEY(UserID) REFERENCES Users(UserID),
                FOREIGN KEY(WordID) REFERENCES Words(WordID)
            );

            CREATE TABLE IF NOT EXISTS QuizSessions (
                SessionID INTEGER PRIMARY KEY AUTOINCREMENT,
                UserID INTEGER NOT NULL,
                SessionDate TEXT NOT NULL,
                TotalQuestions INTEGER DEFAULT 0,
                CorrectAnswers INTEGER DEFAULT 0
            );
        ";
        cmd.ExecuteNonQuery();

        // Demo kelimeler ekle
        SeedDemoWords(conn);
    }

    private static void SeedDemoWords(SqliteConnection conn)
    {
        var check = conn.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Words";
        var count = (long)check.ExecuteScalar()!;
        if (count > 0) return;

        var words = new[]
        {
            ("Apple","Elma","The apple is red.","An apple a day keeps the doctor away."),
            ("Book","Kitap","I love reading a good book.","She bought a new book yesterday."),
            ("House","Ev","They live in a big house.","The house has a beautiful garden."),
            ("Water","Su","Drink more water every day.","The water in the river is clean."),
            ("Friend","Arkadaş","He is my best friend.","A true friend is hard to find."),
            ("Computer","Bilgisayar","I work on a computer.","The computer is very fast."),
            ("School","Okul","Children go to school every day.","The school has a large playground."),
            ("Music","Müzik","She loves listening to music.","Music makes the world a better place."),
            ("Happy","Mutlu","She is always happy.","A happy life is a healthy life."),
            ("Run","Koşmak","He can run very fast.","I run every morning to stay fit."),
            ("Beautiful","Güzel","The sunset is beautiful.","She has a beautiful smile."),
            ("Dream","Rüya","I had a strange dream last night.","Follow your dream no matter what."),
            ("Knowledge","Bilgi","Knowledge is power.","She has great knowledge of history."),
            ("Journey","Yolculuk","Life is a journey.","The journey to success is not easy."),
            ("Brave","Cesur","Be brave and face your fears.","The brave soldier saved many lives."),
        };

        foreach (var (eng, tur, s1, s2) in words)
        {
            var ins = conn.CreateCommand();
            ins.CommandText = "INSERT INTO Words (EngWordName, TurWordName) VALUES (@e, @t); SELECT last_insert_rowid();";
            ins.Parameters.AddWithValue("@e", eng);
            ins.Parameters.AddWithValue("@t", tur);
            var wid = (long)ins.ExecuteScalar()!;

            var ins2 = conn.CreateCommand();
            ins2.CommandText = "INSERT INTO WordSamples (WordID, Sample) VALUES (@w, @s1), (@w, @s2)";
            ins2.Parameters.AddWithValue("@w", wid);
            ins2.Parameters.AddWithValue("@s1", s1);
            ins2.Parameters.AddWithValue("@s2", s2);
            ins2.ExecuteNonQuery();
        }
    }

    // ── USER ──────────────────────────────────────────────
    public static bool RegisterUser(string username, string password, string email)
    {
        try
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (UserName, Password, Email) VALUES (@u, @p, @e)";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch { return false; }
    }

    public static User? LoginUser(string username, string password)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE UserName = @u";
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var storedHash = r.GetString(2);
        if (!BCrypt.Net.BCrypt.Verify(password, storedHash)) return null;
        return new User
        {
            UserID = r.GetInt32(0),
            UserName = r.GetString(1),
            Password = storedHash,
            Email = r.IsDBNull(3) ? "" : r.GetString(3),
            DailyNewWordCount = r.IsDBNull(4) ? 10 : r.GetInt32(4)
        };
    }

    public static bool UserExists(string username)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE UserName = @u";
        cmd.Parameters.AddWithValue("@u", username);
        return (long)cmd.ExecuteScalar()! > 0;
    }

    public static void UpdateUserSettings(int userId, int dailyCount)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Users SET DailyNewWordCount=@d WHERE UserID=@u";
        cmd.Parameters.AddWithValue("@d", dailyCount);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    // ── WORDS ─────────────────────────────────────────────
    public static List<Word> GetAllWords()
    {
        var list = new List<Word>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Words ORDER BY EngWordName";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var w = new Word
            {
                WordID = r.GetInt32(0),
                EngWordName = r.GetString(1),
                TurWordName = r.GetString(2),
                Picture = r.IsDBNull(3) ? "" : r.GetString(3),
                AudioPath = r.IsDBNull(4) ? "" : r.GetString(4),
            };
            w.Samples = GetSamples(conn, w.WordID);
            list.Add(w);
        }
        return list;
    }

    public static Word? GetWordById(int id)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Words WHERE WordID=@id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var w = new Word
        {
            WordID = r.GetInt32(0),
            EngWordName = r.GetString(1),
            TurWordName = r.GetString(2),
            Picture = r.IsDBNull(3) ? "" : r.GetString(3),
            AudioPath = r.IsDBNull(4) ? "" : r.GetString(4),
        };
        w.Samples = GetSamples(conn, w.WordID);
        return w;
    }

    private static List<WordSample> GetSamples(SqliteConnection conn, int wordId)
    {
        var list = new List<WordSample>();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM WordSamples WHERE WordID=@id";
        cmd.Parameters.AddWithValue("@id", wordId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new WordSample { WordSamplesID = r.GetInt32(0), WordID = r.GetInt32(1), Sample = r.GetString(2) });
        return list;
    }

    public static int AddWord(Word w)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Words (EngWordName,TurWordName,Picture,AudioPath) VALUES (@e,@t,@p,@a); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@e", w.EngWordName);
        cmd.Parameters.AddWithValue("@t", w.TurWordName);
        cmd.Parameters.AddWithValue("@p", w.Picture ?? "");
        cmd.Parameters.AddWithValue("@a", w.AudioPath ?? "");
        var id = (int)(long)cmd.ExecuteScalar()!;
        foreach (var s in w.Samples)
        {
            var sc = conn.CreateCommand();
            sc.CommandText = "INSERT INTO WordSamples (WordID,Sample) VALUES (@w,@s)";
            sc.Parameters.AddWithValue("@w", id);
            sc.Parameters.AddWithValue("@s", s.Sample);
            sc.ExecuteNonQuery();
        }
        return id;
    }

    public static void UpdateWord(Word w)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Words SET EngWordName=@e,TurWordName=@t,Picture=@p,AudioPath=@a WHERE WordID=@id";
        cmd.Parameters.AddWithValue("@e", w.EngWordName);
        cmd.Parameters.AddWithValue("@t", w.TurWordName);
        cmd.Parameters.AddWithValue("@p", w.Picture ?? "");
        cmd.Parameters.AddWithValue("@a", w.AudioPath ?? "");
        cmd.Parameters.AddWithValue("@id", w.WordID);
        cmd.ExecuteNonQuery();

        var del = conn.CreateCommand();
        del.CommandText = "DELETE FROM WordSamples WHERE WordID=@id";
        del.Parameters.AddWithValue("@id", w.WordID);
        del.ExecuteNonQuery();

        foreach (var s in w.Samples)
        {
            var sc = conn.CreateCommand();
            sc.CommandText = "INSERT INTO WordSamples (WordID,Sample) VALUES (@w,@s)";
            sc.Parameters.AddWithValue("@w", w.WordID);
            sc.Parameters.AddWithValue("@s", s.Sample);
            sc.ExecuteNonQuery();
        }
    }

    public static void DeleteWord(int id)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var d1 = conn.CreateCommand(); d1.CommandText = "DELETE FROM WordSamples WHERE WordID=@id"; d1.Parameters.AddWithValue("@id", id); d1.ExecuteNonQuery();
        var d2 = conn.CreateCommand(); d2.CommandText = "DELETE FROM UserWordProgress WHERE WordID=@id"; d2.Parameters.AddWithValue("@id", id); d2.ExecuteNonQuery();
        var d3 = conn.CreateCommand(); d3.CommandText = "DELETE FROM Words WHERE WordID=@id"; d3.Parameters.AddWithValue("@id", id); d3.ExecuteNonQuery();
    }

    // ── PROGRESS ──────────────────────────────────────────
    public static UserWordProgress? GetProgress(int userId, int wordId)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return GetProgressInternal(conn, userId, wordId);
    }

    private static UserWordProgress? GetProgressInternal(SqliteConnection conn, int userId, int wordId)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM UserWordProgress WHERE UserID=@u AND WordID=@w";
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@w", wordId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return MapProgress(r);
    }

    private static UserWordProgress MapProgress(SqliteDataReader r) => new()
    {
        ProgressID = r.GetInt32(0),
        UserID = r.GetInt32(1),
        WordID = r.GetInt32(2),
        CorrectStreak = r.GetInt32(3),
        TotalCorrect = r.GetInt32(4),
        TotalWrong = r.GetInt32(5),
        LastSeen = r.IsDBNull(6) ? null : DateTime.Parse(r.GetString(6)),
        NextReviewDate = r.IsDBNull(7) ? null : DateTime.Parse(r.GetString(7)),
        IsLearned = r.GetInt32(8) == 1,
        ReviewStage = r.GetInt32(9)
    };

    public static List<UserWordProgress> GetAllProgress(int userId)
    {
        var list = new List<UserWordProgress>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM UserWordProgress WHERE UserID=@u";
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapProgress(r));
        return list;
    }

    public static void UpsertProgress(UserWordProgress p)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO UserWordProgress (UserID,WordID,CorrectStreak,TotalCorrect,TotalWrong,LastSeen,NextReviewDate,IsLearned,ReviewStage)
            VALUES (@u,@w,@cs,@tc,@tw,@ls,@nr,@il,@rs)
            ON CONFLICT(UserID,WordID) DO UPDATE SET
                CorrectStreak=@cs, TotalCorrect=@tc, TotalWrong=@tw,
                LastSeen=@ls, NextReviewDate=@nr, IsLearned=@il, ReviewStage=@rs";
        cmd.Parameters.AddWithValue("@u", p.UserID);
        cmd.Parameters.AddWithValue("@w", p.WordID);
        cmd.Parameters.AddWithValue("@cs", p.CorrectStreak);
        cmd.Parameters.AddWithValue("@tc", p.TotalCorrect);
        cmd.Parameters.AddWithValue("@tw", p.TotalWrong);
        cmd.Parameters.AddWithValue("@ls", p.LastSeen?.ToString("o") ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@nr", p.NextReviewDate?.ToString("o") ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@il", p.IsLearned ? 1 : 0);
        cmd.Parameters.AddWithValue("@rs", p.ReviewStage);
        cmd.ExecuteNonQuery();
    }

    // ── QUIZ SESSION ──────────────────────────────────────
    public static void SaveSession(int userId, int total, int correct)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO QuizSessions (UserID,SessionDate,TotalQuestions,CorrectAnswers) VALUES (@u,@d,@t,@c)";
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("o"));
        cmd.Parameters.AddWithValue("@t", total);
        cmd.Parameters.AddWithValue("@c", correct);
        cmd.ExecuteNonQuery();
    }

    public static List<QuizSession> GetSessions(int userId)
    {
        var list = new List<QuizSession>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM QuizSessions WHERE UserID=@u ORDER BY SessionDate DESC";
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new QuizSession
            {
                SessionID = r.GetInt32(0),
                UserID = r.GetInt32(1),
                SessionDate = DateTime.Parse(r.GetString(2)),
                TotalQuestions = r.GetInt32(3),
                CorrectAnswers = r.GetInt32(4)
            });
        return list;
    }

    public static int GetTotalWordCount() 
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Words";
        return (int)(long)cmd.ExecuteScalar()!;
    }
}

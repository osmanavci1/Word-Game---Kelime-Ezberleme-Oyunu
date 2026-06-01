using WordGame.Data;
using WordGame.Forms;

namespace WordGame;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.SystemAware);

        DatabaseHelper.Initialize();

        var login = new LoginForm();
        if (login.ShowDialog() == DialogResult.OK && login.LoggedInUser != null)
        {
            Application.Run(new MainForm(login.LoggedInUser));
        }
    }
}

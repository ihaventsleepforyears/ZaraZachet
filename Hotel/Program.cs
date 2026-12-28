using System;
using System.Windows.Forms;

namespace Hotel
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool canAddAccounts;
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                canAddAccounts = login.canAddAccounts;
            }

            Application.Run(new MainForm(canAddAccounts));
        }
    }
}

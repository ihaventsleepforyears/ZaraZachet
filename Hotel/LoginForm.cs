using System;
using System.Data.SqlClient;
using System.Data;

using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtLogin.MaxLength = 50;
            txtPassword.MaxLength = 128;
            btnLogin.Click += SignIn;
        }
        private async void SignIn(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim(), password = txtPassword.Text;
            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(this, "Введите логин и пароль.");
                return;
            }
            Enabled = false;
            try
            {
                string error = await Task.Run(() => CheckPassword(login, password));
                if (IsDisposed)
                    return;

                if (error == null)
                {
                    DialogResult = DialogResult.OK;
                    return;
                }

                MessageBox.Show(this, error);
                txtPassword.Clear();

            }
            catch (SqlException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "Не удалось проверить учётную запись в HotelDB.");
            }
            finally
            {
                if (!IsDisposed)
                {
                    Enabled = true;
                    txtPassword.Focus();
                }
            }
        }

        private static string CheckPassword(string login, string password)
        {
            const string invalid = "Неверный логин или пароль.";
            const string sql = @"
                SELECT AccountID, [Password], FailedAttempts,
                       DATEDIFF_BIG(millisecond, SYSUTCDATETIME(), LockedUntilUtc) AS TimeLeft
                FROM dbo.Accounts WITH (UPDLOCK)
                WHERE Login = @login AND IsActive = 1";

            using (var connection = new SqlConnection(Properties.Settings.Default.HotelDBConnectionString))
            {
                connection.Open();

                // Одновременные попытки входа в один аккаунт обрабатываем по очереди.
                using (var transaction = connection.BeginTransaction())
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                    int accountId;
                    int attempts;
                    bool valid;

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return invalid;

                        long timeLeft = reader["TimeLeft"] as long? ?? 0;
                        if (timeLeft > 0)
                        {
                            long seconds = Math.Min(180, (timeLeft + 999) / 1000);
                            return "Вход заблокирован. Осталось " + seconds + " сек.";
                        }

                        accountId = (int)reader["AccountID"];
                        attempts = (int)reader["FailedAttempts"];
                        valid = password == (string)reader["Password"];
                    }

                    attempts = valid ? 0 : attempts + 1;
                    command.CommandText = @"
                        UPDATE dbo.Accounts
                        SET FailedAttempts = CASE WHEN @attempts >= 3 THEN 0 ELSE @attempts END,
                            LockedUntilUtc = CASE WHEN @attempts >= 3
                                THEN DATEADD(minute, 3, SYSUTCDATETIME()) ELSE NULL END
                        WHERE AccountID = @id";
                    command.Parameters.Clear();
                    command.Parameters.Add("@attempts", SqlDbType.Int).Value = attempts;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = accountId;
                    command.ExecuteNonQuery();
                    transaction.Commit();

                    if (valid)
                        return null;

                    if (attempts >= 3)
                        return "Три неверные попытки. Вход заблокирован на 3 минуты.";

                    return invalid + (attempts == 1
                        ? " До блокировки осталось 2 попытки."
                        : " До блокировки осталась 1 попытка.");
                }
            }
        }
    }
}

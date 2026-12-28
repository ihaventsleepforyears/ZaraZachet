using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class LoginForm : Form
    {
        internal bool canAddAccounts { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            Shown += initializePuzzle;
            puzzleSlider.ValueChanged += puzzleSliderChanged;
            Disposed += disposePuzzle;
        }

        private void initializePuzzle(object sender, EventArgs e)
        {
            using (var stream = typeof(LoginForm).Assembly.GetManifestResourceStream("Hotel.Resources.grenus.jpg"))
            using (var image = new Bitmap(stream))
            {
                int w = image.Width / 2;
                int h = image.Height / 2;
                topLeft.Image = image.Clone(new Rectangle(0, 0, w, h), PixelFormat.Format24bppRgb);
                topRight.Image = image.Clone(new Rectangle(w, 0, w, h), PixelFormat.Format24bppRgb);
                bottomLeft.Image = image.Clone(new Rectangle(0, h, w, h), PixelFormat.Format24bppRgb);
                movingPiece.Image = image.Clone(new Rectangle(w, h, w, h), PixelFormat.Format24bppRgb);
            }

            int shift = new Random().Next(-30, 31);
            topLeft.Left += shift;
            topRight.Left += shift;
            bottomLeft.Left += shift;
            puzzleSliderChanged(sender, e);
        }

        private void puzzleSliderChanged(object sender, EventArgs e)
        {
            movingPiece.Left = (puzzlePanel.ClientSize.Width - movingPiece.Width) * puzzleSlider.Value / puzzleSlider.Maximum;
        }

        private void disposePuzzle(object sender, EventArgs e)
        {
            topLeft.Image?.Dispose();
            topRight.Image?.Dispose();
            bottomLeft.Image?.Dispose();
            movingPiece.Image?.Dispose();
        }


        private async void signIn(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(this, "Введите логин и пароль.");
                return;
            }

            bool puzzleSolved = Math.Abs(movingPiece.Left - topRight.Left) <= 4;
            Enabled = false;
            try
            {
                var result = await Task.Run(() =>
                {
                    string error = checkSignIn(login, password, puzzleSolved, out bool canAdd);
                    return new { error, canAdd };
                });
                if (IsDisposed)
                    return;

                if (result.error == null)
                {
                    canAddAccounts = result.canAdd;
                    DialogResult = DialogResult.OK;
                    return;
                }

                MessageBox.Show(this, result.error);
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

        private static string checkSignIn(string login, string password, bool puzzleSolved, out bool canAdd)
        {
            canAdd = false;
            const string invalid = "Не удалось войти: неверный логин, пароль или капча.";
            const string sql = @"
                SELECT AccountID, [Password], [Role], FailedAttempts,
                       DATEDIFF_BIG(millisecond, SYSUTCDATETIME(), LockedUntilUtc) AS TimeLeft
                FROM dbo.Accounts WITH (UPDLOCK)
                WHERE Login = @login AND IsActive = 1";

            using (var connection = new SqlConnection(Properties.Settings.Default.HotelDBConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                    int accountId;
                    int attempts;
                    bool valid;
                    string role;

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
                        valid = password == (string)reader["Password"] && puzzleSolved;
                        role = (string)reader["Role"];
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
                    {
                        canAdd = string.Equals(role, "admin", StringComparison.Ordinal);
                        return null;
                    }

                    if (attempts >= 3)
                        return "Три неверные попытки. Вход заблокирован на 3 минуты.";

                    return invalid + " Осталось попыток: " + (3 - attempts) + ".";
                }
            }
        }
    }
}

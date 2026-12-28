using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
#if EXAM_FEATURES
using System.Drawing.Imaging;
#endif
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
#if EXAM_FEATURES
            Shown += initializePuzzle;
            puzzleSlider.ValueChanged += puzzleSliderChanged;
            Disposed += disposePuzzle;
#else
            int bottomMargin = ClientSize.Height - btnLogin.Bottom;
            puzzlePanel.Visible = false;
            puzzleSlider.Visible = false;
            btnLogin.Top = puzzlePanel.Top;
            ClientSize = new Size(ClientSize.Width, btnLogin.Bottom + bottomMargin);
#endif
        }

#if EXAM_FEATURES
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

#endif

        private async void signIn(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show(this, "Введите логин и пароль.");
                return;
            }

#if EXAM_FEATURES
            bool puzzleSolved = Math.Abs(movingPiece.Left - topRight.Left) <= 4;
#else
            bool puzzleSolved = true;
#endif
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
#if EXAM_FEATURES
            const string roleColumn = "[Role], ";
            const string invalid = "Не удалось войти: неверный логин, пароль или капча.";
#else
            const string roleColumn = "";
            const string invalid = "Не удалось войти: неверный логин или пароль.";
#endif
            const string sql = @"
                SELECT AccountID, [Password], " + roleColumn + @"FailedAttempts,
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
#if EXAM_FEATURES
                    string role;
#endif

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
#if EXAM_FEATURES
                        role = (string)reader["Role"];
#endif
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
#if EXAM_FEATURES
                        canAdd = string.Equals(role, "admin", StringComparison.Ordinal);
#else
                        canAdd = true;
#endif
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

using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class LoginForm : Form
    {
        private Bitmap puzzleImage;
        private SliderPuzzle puzzle;

        public LoginForm()
        {
            InitializeComponent();
            Disposed += disposePuzzle;
        }

        private void initializePuzzle(object sender, EventArgs e)
        {
            using (var stream = typeof(LoginForm).Assembly.GetManifestResourceStream("Hotel.Resources.grenus.jpg"))
            using (var image = Image.FromStream(stream))
                puzzleImage = new Bitmap(image);

            puzzle = new SliderPuzzle(puzzleImage.Size);
            resetPuzzle();
        }

        private void disposePuzzle(object sender, EventArgs e)
        {
            if (puzzleImage != null)
                puzzleImage.Dispose();
        }

        private void resetPuzzle()
        {
            if (puzzle == null)
                return;

            puzzleSlider.Value = puzzle.reset(puzzlePreview.ClientSize, puzzleSlider.Value);
            puzzlePreview.Invalidate();
        }

        private void puzzleSliderChanged(object sender, EventArgs e)
        {
            puzzlePreview.Invalidate();
        }

        private void paintPuzzle(object sender, PaintEventArgs e)
        {
            if (puzzle == null)
                return;

            Size area = puzzlePreview.ClientSize;
            Rectangle bounds = puzzle.getImageBounds(area);
            if (bounds.IsEmpty)
                return;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

            e.Graphics.DrawImage(puzzleImage, puzzle.getTile(bounds, 0, 0), puzzle.getSourceTile(0, 0), GraphicsUnit.Pixel);
            e.Graphics.DrawImage(puzzleImage, puzzle.getTile(bounds, 1, 0), puzzle.getSourceTile(1, 0), GraphicsUnit.Pixel);
            e.Graphics.DrawImage(puzzleImage, puzzle.getTile(bounds, 0, 1), puzzle.getSourceTile(0, 1), GraphicsUnit.Pixel);

            Rectangle slot = puzzle.getTile(bounds, 1, 1);
            Rectangle movingTile = puzzle.getMovingTile(area, slot, puzzleSlider.Value);
            e.Graphics.DrawImage(puzzleImage, movingTile, puzzle.getSourceTile(1, 1), GraphicsUnit.Pixel);
        }

        private async void signIn(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            if (login.Length == 0 || password.Length == 0)
            {
                resetPuzzle();
                MessageBox.Show(this, "Введите логин и пароль.");
                return;
            }

            bool puzzleSolved = puzzle != null && puzzle.isSolved(puzzlePreview.ClientSize, puzzleSlider.Value);
            Enabled = false;
            try
            {
                string error = await Task.Run(() => checkSignIn(login, password, puzzleSolved));
                if (IsDisposed)
                    return;

                if (error == null)
                {
                    DialogResult = DialogResult.OK;
                    return;
                }

                resetPuzzle();
                MessageBox.Show(this, error);
                txtPassword.Clear();
            }
            catch (SqlException)
            {
                if (!IsDisposed)
                {
                    resetPuzzle();
                    MessageBox.Show(this, "Не удалось проверить учётную запись в HotelDB.");
                }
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

        private static string checkSignIn(string login, string password, bool puzzleSolved)
        {
            const string invalid = "Не удалось войти. Проверьте данные и соберите изображение.";
            const string sql = @"
                SELECT AccountID, [Password], FailedAttempts,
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

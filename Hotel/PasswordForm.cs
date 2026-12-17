using System;
using System.Data;
using System.Drawing;

using System.Windows.Forms;

namespace Hotel
{
    internal class PasswordForm : Form
    {
        private readonly TextBox _password = new TextBox();

        public PasswordForm()
        {
            Text = "Новый пароль";
            ClientSize = new Size(310, 95);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            _password.SetBounds(12, 12, 280, 24);
            _password.UseSystemPasswordChar = true;
            _password.MaxLength = 128;
            Controls.Add(_password);

            var apply = new Button
            {
                Text = "Применить",
                DialogResult = DialogResult.OK,
                Enabled = false
            };
            apply.SetBounds(192, 50, 100, 28);
            _password.TextChanged += (sender, e) => apply.Enabled = _password.TextLength > 0;
            Controls.Add(apply);
            AcceptButton = apply;
        }

        public void SetPassword(DataRowView account)
        {
            account["Password"] = _password.Text;
        }
    }
}

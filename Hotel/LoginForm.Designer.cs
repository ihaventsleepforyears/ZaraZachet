namespace Hotel
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.puzzleLabel = new System.Windows.Forms.Label();
            this.puzzlePanel = new System.Windows.Forms.Panel();
            this.topLeft = new System.Windows.Forms.PictureBox();
            this.topRight = new System.Windows.Forms.PictureBox();
            this.bottomLeft = new System.Windows.Forms.PictureBox();
            this.movingPiece = new System.Windows.Forms.PictureBox();
            this.puzzleSlider = new System.Windows.Forms.TrackBar();
            this.btnLogin = new System.Windows.Forms.Button();
            this.puzzlePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.topLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.topRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bottomLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.movingPiece)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.puzzleSlider)).BeginInit();
            this.SuspendLayout();
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(20, 20);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(38, 13);
            this.lblLogin.TabIndex = 0;
            this.lblLogin.Text = "Логин";
            this.txtLogin.Location = new System.Drawing.Point(20, 38);
            this.txtLogin.MaxLength = 50;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(340, 20);
            this.txtLogin.TabIndex = 1;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 72);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(45, 13);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Пароль";
            this.txtPassword.Location = new System.Drawing.Point(20, 90);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(340, 20);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            this.puzzleLabel.AutoSize = true;
            this.puzzleLabel.Location = new System.Drawing.Point(20, 126);
            this.puzzleLabel.Name = "puzzleLabel";
            this.puzzleLabel.Size = new System.Drawing.Size(183, 13);
            this.puzzleLabel.TabIndex = 4;
            this.puzzleLabel.Text = "Сдвиньте фрагмент влево на место";
            this.puzzlePanel.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.puzzlePanel.Location = new System.Drawing.Point(20, 146);
            this.puzzlePanel.Name = "puzzlePanel";
            this.puzzlePanel.Size = new System.Drawing.Size(340, 300);
            this.puzzlePanel.TabIndex = 5;
            this.topLeft.Location = new System.Drawing.Point(60, 30);
            this.topLeft.Name = "topLeft";
            this.topLeft.Size = new System.Drawing.Size(90, 120);
            this.topLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.topLeft.TabStop = false;
            this.topRight.Location = new System.Drawing.Point(150, 30);
            this.topRight.Name = "topRight";
            this.topRight.Size = new System.Drawing.Size(90, 120);
            this.topRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.topRight.TabStop = false;
            this.bottomLeft.Location = new System.Drawing.Point(60, 150);
            this.bottomLeft.Name = "bottomLeft";
            this.bottomLeft.Size = new System.Drawing.Size(90, 120);
            this.bottomLeft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bottomLeft.TabStop = false;
            this.movingPiece.Location = new System.Drawing.Point(250, 150);
            this.movingPiece.Name = "movingPiece";
            this.movingPiece.Size = new System.Drawing.Size(90, 120);
            this.movingPiece.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.movingPiece.TabStop = false;
            this.puzzlePanel.Controls.Add(this.movingPiece);
            this.puzzlePanel.Controls.Add(this.topLeft);
            this.puzzlePanel.Controls.Add(this.topRight);
            this.puzzlePanel.Controls.Add(this.bottomLeft);
            this.puzzleSlider.AccessibleName = "Положение фрагмента";
            this.puzzleSlider.AutoSize = false;
            this.puzzleSlider.LargeChange = 10;
            this.puzzleSlider.Location = new System.Drawing.Point(20, 454);
            this.puzzleSlider.Maximum = 250;
            this.puzzleSlider.Name = "puzzleSlider";
            this.puzzleSlider.Size = new System.Drawing.Size(340, 34);
            this.puzzleSlider.SmallChange = 1;
            this.puzzleSlider.TabIndex = 6;
            this.puzzleSlider.TickStyle = System.Windows.Forms.TickStyle.None;
            this.puzzleSlider.Value = 250;
            this.puzzleSlider.ValueChanged += new System.EventHandler(this.puzzleSliderChanged);
            this.btnLogin.Location = new System.Drawing.Point(20, 496);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(340, 32);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.signIn);
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 548);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.puzzleSlider);
            this.Controls.Add(this.puzzlePanel);
            this.Controls.Add(this.puzzleLabel);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Гостиница — Вход";
            this.Shown += new System.EventHandler(this.initializePuzzle);
            this.puzzlePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.topLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.topRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bottomLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.movingPiece)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.puzzleSlider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label puzzleLabel;
        private System.Windows.Forms.Panel puzzlePanel;
        private System.Windows.Forms.PictureBox topLeft;
        private System.Windows.Forms.PictureBox topRight;
        private System.Windows.Forms.PictureBox bottomLeft;
        private System.Windows.Forms.PictureBox movingPiece;
        private System.Windows.Forms.TrackBar puzzleSlider;
        private System.Windows.Forms.Button btnLogin;
    }
}


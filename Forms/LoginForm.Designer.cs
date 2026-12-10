namespace PKGKH_StudentRecords.Forms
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
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // Левая синяя панель (без надписей)
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(24, 62, 115);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Size = new System.Drawing.Size(220, 350);

            // Заголовок справа (стандартный шрифт)
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(255, 35);
            this.lblWelcome.Text = "Добро пожаловать!";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubTitle.Location = new System.Drawing.Point(255, 58);
            this.lblSubTitle.Text = "Осуществите вход в систему";

            // Поле Логин
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(255, 100);
            this.lblLogin.Text = "Логин:";

            this.txtLogin.Location = new System.Drawing.Point(258, 120);
            this.txtLogin.Size = new System.Drawing.Size(270, 23);

            // Поле Пароль
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(255, 160);
            this.lblPassword.Text = "Пароль:";

            this.txtPassword.Location = new System.Drawing.Point(258, 180);
            this.txtPassword.Size = new System.Drawing.Size(270, 23);
            this.txtPassword.UseSystemPasswordChar = true;

            // Галочка показать пароль
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(258, 215);
            this.chkShowPassword.Text = "Показать пароль";
            this.chkShowPassword.CheckedChanged += (s, e) =>
            {
                this.txtPassword.UseSystemPasswordChar = !this.chkShowPassword.Checked;
            };

            // Синяя кнопка входа (стандартный шрифт)
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(24, 62, 115);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(258, 260);
            this.btnLogin.Size = new System.Drawing.Size(270, 38);
            this.btnLogin.Text = "Войти в систему";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // Сама форма LoginForm
            this.AcceptButton = this.btnLogin;
            this.ClientSize = new System.Drawing.Size(570, 350);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}

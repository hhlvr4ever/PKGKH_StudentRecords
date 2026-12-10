using System;
using System.Windows.Forms;
using PKGKH_StudentRecords.DataAccess;
using PKGKH_StudentRecords.Models;

namespace PKGKH_StudentRecords.Forms
{
    /// <summary>
    /// Форма авторизации сотрудников в системе.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            this.Text = "Авторизация";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User currentUser = _userRepo.Authenticate(login, password);
                if (currentUser != null)
                {
                    _userRepo.LogAction(currentUser.Id, "Вход в систему");

                    // Открываем главную форму и передаём туда вошедшего пользователя
                    MainForm mainForm = new MainForm(currentUser);
                    this.Hide();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу БД:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

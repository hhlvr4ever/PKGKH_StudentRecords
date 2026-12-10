using MySql.Data.MySqlClient;
using PKGKH_StudentRecords.DataAccess;
using PKGKH_StudentRecords.Models;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PKGKH_StudentRecords.Forms
{
    /// <summary>
    /// Главная форма управления личными делами студентов с разграничением прав доступа.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly StudentRepository _repository = new StudentRepository();
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly User _currentUser;

        public MainForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;

            this.Text = $"Личные дела | [{_currentUser.RoleName}]";
            this.MinimumSize = new System.Drawing.Size(1050, 600);

            ApplyRolePermissions();

            ApplyModernTheme();


        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadGroups();
            LoadStudents();
            if (cmbSocialStatus.Items.Count > 0)
            {
                cmbSocialStatus.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Настраивает доступность кнопок и панелей согласно Матрице прав (п. 5.3 ТЗ).
        /// </summary>
        private void ApplyRolePermissions()
        {
            string role = _currentUser.RoleName;

            // Редактирование и добавление (Деканат, Отдел кадров, Админ — ДА; Профком — НЕТ)
            bool canEdit = (role == "Деканат" || role == "Отдел кадров" || role == "Админ");
            txtFullName.Enabled = canEdit;
            dtpBirthDate.Enabled = canEdit;
            txtPassport.Enabled = canEdit;
            txtPhone.Enabled = canEdit;
            txtSnils.Enabled = canEdit;
            cmbGroup.Enabled = canEdit;
            cmbStudyForm.Enabled = canEdit;
            btnAddStudent.Visible = canEdit;
            btnDeleteStudent.Visible = canEdit;

            // Архивирование (Только Отдел кадров и Админ)
            if (btnArchive != null)
                btnArchive.Visible = (role == "Отдел кадров" || role == "Админ");

            // Справки (Доступны всем 4 ролям)
            if (btnCertificate != null)
                btnCertificate.Visible = true;

            // Управление пользователями (Только Админ)
            if (btnManageUsers != null)
                btnManageUsers.Visible = (role == "Админ");

            // Журнал аудита (Только Отдел кадров и Админ)
            if (btnAuditLog != null)
                btnAuditLog.Visible = (role == "Отдел кадров" || role == "Админ");
        }

        private void LoadGroups()
        {
            try
            {
                cmbGroup.DataSource = _repository.GetGroups();
                cmbGroup.DisplayMember = "GroupNumber";
                cmbGroup.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД:\n{ex.Message}",
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents(string filter = "")
        {
            try
            {
                dgvStudents.DataSource = _repository.GetAllStudents(filter);

                if (dgvStudents.Columns["Id"] != null) dgvStudents.Columns["Id"].Visible = false;
                if (dgvStudents.Columns["GroupId"] != null) dgvStudents.Columns["GroupId"].Visible = false;

                dgvStudents.Columns["FullName"].HeaderText = "ФИО студента";
                dgvStudents.Columns["BirthDate"].HeaderText = "Дата рождения";
                dgvStudents.Columns["PassportData"].HeaderText = "Паспорт";
                dgvStudents.Columns["Phone"].HeaderText = "Телефон";
                dgvStudents.Columns["Snils"].HeaderText = "СНИЛС";
                dgvStudents.Columns["Inn"].HeaderText = "ИНН";
                dgvStudents.Columns["SocialStatus"].HeaderText = "Соц. статус";
                dgvStudents.Columns["GroupNumber"].HeaderText = "Группа";
                dgvStudents.Columns["StudyForm"].HeaderText = "Форма обучения";
                dgvStudents.Columns["Status"].HeaderText = "Статус";

                // По матрице прав: Профком НЕ видит Паспорт, СНИЛС, ИНН
                bool canViewSensitive = (_currentUser.RoleName != "Профком");
                dgvStudents.Columns["PassportData"].Visible = canViewSensitive;
                dgvStudents.Columns["Snils"].Visible = canViewSensitive;
                dgvStudents.Columns["Inn"].Visible = canViewSensitive;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить список студентов:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPassport.Text) ||
                string.IsNullOrWhiteSpace(txtSnils.Text))
            {
                MessageBox.Show("Заполните обязательные поля: ФИО, Паспорт и СНИЛС.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Student newStudent = new Student
                {
                    FullName = txtFullName.Text.Trim(),
                    BirthDate = dtpBirthDate.Value,
                    PassportData = txtPassport.Text.Trim(),
                    Phone = FormatPhoneNumber(txtPhone.Text),
                    Snils = txtSnils.Text.Trim(),
                    GroupId = (int)cmbGroup.SelectedValue,
                    StudyForm = cmbStudyForm.SelectedItem.ToString(),
                    SocialStatus = cmbSocialStatus.SelectedItem.ToString()
                };

                _repository.AddStudent(newStudent);
                _userRepo.LogAction(_currentUser.Id, $"Добавил личное дело: {newStudent.FullName}");

                MessageBox.Show("Личное дело студента успешно добавлено!",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFullName.Clear();
                txtPassport.Clear();
                txtPhone.Clear();
                txtSnils.Clear();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении студента:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку со студентом в таблице для удаления.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student selected = (Student)dgvStudents.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show($"Удалить личное дело студента:\n{selected.FullName}?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _repository.DeleteStudent(selected.Id);
                    _userRepo.LogAction(_currentUser.Id, $"Удалил личное дело: {selected.FullName}");
                    LoadStudents(txtSearch.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента в таблице.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student selected = (Student)dgvStudents.SelectedRows[0].DataBoundItem;

            if (selected.Status == "Архив")
            {
                if (MessageBox.Show($"Студент {selected.FullName} находится в архиве.\nВернуть его в статус «Учится»?",
                    "Восстановление из архива", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repository.RestoreStudent(selected.Id);
                    _userRepo.LogAction(_currentUser.Id, $"Восстановил из архива: {selected.FullName}");
                    LoadStudents(txtSearch.Text);
                }
            }
            else
            {
                if (MessageBox.Show($"Перевести студента {selected.FullName} в статус «Архив»?",
                    "Архивирование", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repository.ArchiveStudent(selected.Id);
                    _userRepo.LogAction(_currentUser.Id, $"Перевёл в архив: {selected.FullName}");
                    LoadStudents(txtSearch.Text);
                }
            }
        }


        private void btnCertificate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите студента из таблицы для формирования справки.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student selected = (Student)dgvStudents.SelectedRows[0].DataBoundItem;

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Документ Word (*.doc)|*.doc|Текстовый файл (*.txt)|*.txt",
                FileName = $"Справка_{selected.FullName.Replace(" ", "_")}"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string content =
                   

                    "                     СПРАВКА ОБ ОБУЧЕНИИ\n\n" +
                    $"Выдана студенту(ке): {selected.FullName}\n" +
                    $"Дата рождения: {selected.BirthDate:dd.MM.yyyy}\n" +
                    $"В том, что он(а) действительно обучается в учебной группе {selected.GroupNumber}\n" +
                    $"Форма обучения: {selected.StudyForm}\n" +
                    $"Текущий статус: {selected.Status}\n\n" +
                    $"Дата выдачи: {DateTime.Now:dd.MM.yyyy}\n" +
                    $"Справку сформировал: {_currentUser.FullName} ({_currentUser.RoleName})";

                File.WriteAllText(sfd.FileName, content, Encoding.Unicode);
                _userRepo.LogAction(_currentUser.Id, $"Сформировал справку для: {selected.FullName}");

                MessageBox.Show("Справка успешно сохранена!", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAuditLog_Click(object sender, EventArgs e)
        {
            Form auditForm = new Form
            {
                Text = "Журнал аудита действий пользователей",
                Size = new System.Drawing.Size(750, 450),
                StartPosition = FormStartPosition.CenterParent
            };
            DataGridView dgvLogs = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = _userRepo.GetAuditLogs()
            };
            auditForm.Controls.Add(dgvLogs);
            auditForm.ShowDialog();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            Form usersForm = new Form
            {
                Text = "Управление пользователями системы (Администратор)",
                Size = new System.Drawing.Size(750, 460),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            DataGridView dgvUsers = new DataGridView
            {
                Location = new System.Drawing.Point(12, 12),
                Size = new System.Drawing.Size(710, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Action refreshUsers = () =>
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var adapter = new MySqlDataAdapter(
                    "SELECT u.id AS 'ID', u.login AS 'Логин', u.full_name AS 'ФИО сотрудника', r.role_name AS 'Роль' " +
                    "FROM users u JOIN roles r ON u.role_id = r.id ORDER BY u.id", conn))
                {
                    var dt = new System.Data.DataTable();
                    adapter.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
            };

            refreshUsers();

            // Поля для добавления нового пользователя
            Label lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(12, 295), AutoSize = true };
            TextBox txtNewLogin = new TextBox { Location = new System.Drawing.Point(12, 315), Size = new System.Drawing.Size(130, 23) };

            Label lblPass = new Label { Text = "Пароль:", Location = new System.Drawing.Point(150, 295), AutoSize = true };
            TextBox txtNewPass = new TextBox { Location = new System.Drawing.Point(150, 315), Size = new System.Drawing.Size(120, 23) };

            Label lblName = new Label { Text = "ФИО сотрудника:", Location = new System.Drawing.Point(280, 295), AutoSize = true };
            TextBox txtNewName = new TextBox { Location = new System.Drawing.Point(280, 315), Size = new System.Drawing.Size(260, 23) };

            Label lblRole = new Label { Text = "Роль:", Location = new System.Drawing.Point(550, 295), AutoSize = true };
            ComboBox cmbNewRole = new ComboBox
            {
                Location = new System.Drawing.Point(550, 315),
                Size = new System.Drawing.Size(172, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            using (var conn = DatabaseHelper.GetConnection())
            using (var adapter = new MySqlDataAdapter("SELECT id, role_name FROM roles", conn))
            {
                var dtRoles = new System.Data.DataTable();
                adapter.Fill(dtRoles);
                cmbNewRole.DataSource = dtRoles;
                cmbNewRole.DisplayMember = "role_name";
                cmbNewRole.ValueMember = "id";
            }

            Button btnAddUser = new Button
            {
                Text = "Добавить сотрудника",
                Location = new System.Drawing.Point(12, 355),
                Size = new System.Drawing.Size(180, 35)
            };

            Button btnDelUser = new Button
            {
                Text = "Удалить выбранного",
                Location = new System.Drawing.Point(542, 355),
                Size = new System.Drawing.Size(180, 35)
            };

            btnAddUser.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtNewLogin.Text) ||
                    string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                    string.IsNullOrWhiteSpace(txtNewName.Text))
                {
                    MessageBox.Show("Заполните логин, пароль и ФИО сотрудника.", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    using (var cmd = new MySqlCommand(
                        "INSERT INTO users (login, password, full_name, role_id) VALUES (@l, @p, @n, @r)", conn))
                    {
                        cmd.Parameters.AddWithValue("@l", txtNewLogin.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtNewPass.Text.Trim());
                        cmd.Parameters.AddWithValue("@n", txtNewName.Text.Trim());
                        cmd.Parameters.AddWithValue("@r", cmbNewRole.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }

                    _userRepo.LogAction(_currentUser.Id, $"Создал пользователя: {txtNewLogin.Text.Trim()}");
                    txtNewLogin.Clear();
                    txtNewPass.Clear();
                    txtNewName.Clear();
                    refreshUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления (возможно, логин уже занят):\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnDelUser.Click += (s, args) =>
            {
                if (dgvUsers.SelectedRows.Count == 0) return;

                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
                string login = dgvUsers.SelectedRows[0].Cells["Логин"].Value.ToString();

                if (userId == _currentUser.Id)
                {
                    MessageBox.Show("Нельзя удалить собственную учётную запись.", "Запрет",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить пользователя «{login}»?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }
                    _userRepo.LogAction(_currentUser.Id, $"Удалил пользователя: {login}");
                    refreshUsers();
                }
            };

            usersForm.Controls.AddRange(new Control[]
            {
                dgvUsers, lblLogin, txtNewLogin, lblPass, txtNewPass,
                lblName, txtNewName, lblRole, cmbNewRole, btnAddUser, btnDelUser
            });

            usersForm.ShowDialog();
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            _userRepo.LogAction(_currentUser.Id, "Выход из учётной записи");
            Application.Restart();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text.Trim());
        }

        /// <summary>
        /// Приводит любой введённый номер телефона к единому формату +7 (XXX) XXX-XX-XX.
        /// </summary>
        private string FormatPhoneNumber(string rawPhone)
        {
            // Оставляем только цифры из введённой строки
            string digits = new string(System.Linq.Enumerable.ToArray(
                System.Linq.Enumerable.Where(rawPhone, char.IsDigit)));

            // Если ввели 11 цифр (начинается с 8 или 7), отбрасываем первую цифру
            if (digits.Length == 11 && (digits.StartsWith("8") || digits.StartsWith("7")))
            {
                digits = digits.Substring(1);
            }

            // Если осталось ровно 10 цифр — собираем по единому шаблону
            if (digits.Length == 10)
            {
                return $"+7 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)}-{digits.Substring(6, 2)}-{digits.Substring(8, 2)}";
            }

            return rawPhone.Trim();
        }

        /// <summary>
        /// Окрашивает кнопки в фирменный синий цвет, оставляя стандартный вид формы и таблицы.
        /// </summary>
        private void ApplyModernTheme()
        {
            System.Drawing.Color primaryBlue = System.Drawing.Color.FromArgb(24, 62, 115);

            StyleButton(btnAddStudent, primaryBlue);
            StyleButton(btnCertificate, primaryBlue);
            StyleButton(btnArchive, primaryBlue);
            StyleButton(btnAuditLog, primaryBlue);
            StyleButton(btnManageUsers, primaryBlue);
            StyleButton(btnDeleteStudent, primaryBlue);
            StyleButton(btnLogout, primaryBlue);
        }

        private void StyleButton(Button btn, System.Drawing.Color backColor)
        {
            if (btn == null) return;
            btn.BackColor = backColor;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
        }

    }
}
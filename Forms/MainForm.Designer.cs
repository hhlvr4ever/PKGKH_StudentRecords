namespace PKGKH_StudentRecords.Forms
{
    partial class MainForm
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
            this.grpNewStudent = new System.Windows.Forms.GroupBox();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.cmbSocialStatus = new System.Windows.Forms.ComboBox();
            this.lblSocialStatus = new System.Windows.Forms.Label();
            this.cmbStudyForm = new System.Windows.Forms.ComboBox();
            this.lblStudyForm = new System.Windows.Forms.Label();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.txtSnils = new System.Windows.Forms.TextBox();
            this.lblSnils = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.lblPassport = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.btnDeleteStudent = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnCertificate = new System.Windows.Forms.Button();
            this.btnAuditLog = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.grpNewStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // grpNewStudent
            this.grpNewStudent.Controls.Add(this.btnAddStudent);
            this.grpNewStudent.Controls.Add(this.cmbSocialStatus);
            this.grpNewStudent.Controls.Add(this.lblSocialStatus);
            this.grpNewStudent.Controls.Add(this.cmbStudyForm);
            this.grpNewStudent.Controls.Add(this.lblStudyForm);
            this.grpNewStudent.Controls.Add(this.cmbGroup);
            this.grpNewStudent.Controls.Add(this.lblGroup);
            this.grpNewStudent.Controls.Add(this.txtSnils);
            this.grpNewStudent.Controls.Add(this.lblSnils);
            this.grpNewStudent.Controls.Add(this.txtPhone);
            this.grpNewStudent.Controls.Add(this.lblPhone);
            this.grpNewStudent.Controls.Add(this.txtPassport);
            this.grpNewStudent.Controls.Add(this.lblPassport);
            this.grpNewStudent.Controls.Add(this.dtpBirthDate);
            this.grpNewStudent.Controls.Add(this.lblBirthDate);
            this.grpNewStudent.Controls.Add(this.txtFullName);
            this.grpNewStudent.Controls.Add(this.lblFullName);
            this.grpNewStudent.Location = new System.Drawing.Point(12, 12);
            this.grpNewStudent.Name = "grpNewStudent";
            this.grpNewStudent.Size = new System.Drawing.Size(270, 535);
            this.grpNewStudent.TabIndex = 0;
            this.grpNewStudent.TabStop = false;
            this.grpNewStudent.Text = "Новое личное дело";

            // lblFullName & txtFullName
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(15, 22);
            this.lblFullName.Text = "ФИО студента:";
            this.txtFullName.Location = new System.Drawing.Point(15, 40);
            this.txtFullName.Size = new System.Drawing.Size(235, 23);

            // lblBirthDate & dtpBirthDate
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(15, 72);
            this.lblBirthDate.Text = "Дата рождения:";
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Location = new System.Drawing.Point(15, 90);
            this.dtpBirthDate.Size = new System.Drawing.Size(235, 23);

            // lblPassport & txtPassport
            this.lblPassport.AutoSize = true;
            this.lblPassport.Location = new System.Drawing.Point(15, 122);
            this.lblPassport.Text = "Паспорт (серия и номер):";
            this.txtPassport.Location = new System.Drawing.Point(15, 140);
            this.txtPassport.Size = new System.Drawing.Size(235, 23);

            // lblPhone & txtPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 172);
            this.lblPhone.Text = "Телефон:";
            this.txtPhone.Location = new System.Drawing.Point(15, 190);
            this.txtPhone.Size = new System.Drawing.Size(235, 23);

            // lblSnils & txtSnils
            this.lblSnils.AutoSize = true;
            this.lblSnils.Location = new System.Drawing.Point(15, 222);
            this.lblSnils.Text = "СНИЛС:";
            this.txtSnils.Location = new System.Drawing.Point(15, 240);
            this.txtSnils.Size = new System.Drawing.Size(235, 23);

            // lblGroup & cmbGroup
            this.lblGroup.AutoSize = true;
            this.lblGroup.Location = new System.Drawing.Point(15, 272);
            this.lblGroup.Text = "Учебная группа:";
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup.Location = new System.Drawing.Point(15, 290);
            this.cmbGroup.Size = new System.Drawing.Size(235, 24);

            // lblStudyForm & cmbStudyForm
            this.lblStudyForm.AutoSize = true;
            this.lblStudyForm.Location = new System.Drawing.Point(15, 322);
            this.lblStudyForm.Text = "Форма обучения:";
            this.cmbStudyForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudyForm.Items.AddRange(new object[] { "Очная", "Заочная", "Очно-заочная" });
            this.cmbStudyForm.Location = new System.Drawing.Point(15, 340);
            this.cmbStudyForm.Size = new System.Drawing.Size(235, 24);

            // lblSocialStatus & cmbSocialStatus
            this.lblSocialStatus.AutoSize = true;
            this.lblSocialStatus.Location = new System.Drawing.Point(15, 372);
            this.lblSocialStatus.Text = "Социальный статус:";
            this.cmbSocialStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSocialStatus.Items.AddRange(new object[] {
                "Обычный",
                "Бюджетник",
                "Малообеспеченный",
                "Многодетная семья",
                "Сирота",
                "Инвалид"
            });
            this.cmbSocialStatus.Location = new System.Drawing.Point(15, 390);
            this.cmbSocialStatus.Size = new System.Drawing.Size(235, 24);

            // btnAddStudent
            this.btnAddStudent.Location = new System.Drawing.Point(15, 435);
            this.btnAddStudent.Size = new System.Drawing.Size(235, 35);
            this.btnAddStudent.Text = "Добавить студента";
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click);

            // lblSearch & txtSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(295, 18);
            this.lblSearch.Text = "Поиск (ФИО или группа):";
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(455, 15);
            this.txtSearch.Size = new System.Drawing.Size(460, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(925, 14);
            this.btnLogout.Size = new System.Drawing.Size(95, 25);
            this.btnLogout.Text = "Выход";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // dgvStudents
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(295, 48);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(725, 450);

            // Кнопки под таблицей
            this.btnCertificate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCertificate.Location = new System.Drawing.Point(295, 510);
            this.btnCertificate.Size = new System.Drawing.Size(130, 35);
            this.btnCertificate.Text = "Справка";
            this.btnCertificate.Click += new System.EventHandler(this.btnCertificate_Click);
            this.btnArchive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnArchive.Location = new System.Drawing.Point(435, 510);
            this.btnArchive.Size = new System.Drawing.Size(110, 35);
            this.btnArchive.Text = "В архив";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);
            this.btnAuditLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAuditLog.Location = new System.Drawing.Point(555, 510);
            this.btnAuditLog.Size = new System.Drawing.Size(130, 35);
            this.btnAuditLog.Text = "Журнал аудита";
            this.btnAuditLog.Click += new System.EventHandler(this.btnAuditLog_Click);
            this.btnManageUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnManageUsers.Location = new System.Drawing.Point(695, 510);
            this.btnManageUsers.Size = new System.Drawing.Size(120, 35);
            this.btnManageUsers.Text = "Пользователи";
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            this.btnDeleteStudent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteStudent.Location = new System.Drawing.Point(880, 510);
            this.btnDeleteStudent.Size = new System.Drawing.Size(140, 35);
            this.btnDeleteStudent.Text = "Удалить";
            this.btnDeleteStudent.Click += new System.EventHandler(this.btnDeleteStudent_Click);
            // MainForm
            this.ClientSize = new System.Drawing.Size(1034, 560);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnManageUsers);
            this.Controls.Add(this.btnAuditLog);
            this.Controls.Add(this.btnArchive);
            this.Controls.Add(this.btnCertificate);
            this.Controls.Add(this.btnDeleteStudent);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpNewStudent);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpNewStudent.ResumeLayout(false);
            this.grpNewStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.GroupBox grpNewStudent;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.ComboBox cmbSocialStatus;
        private System.Windows.Forms.Label lblSocialStatus;
        private System.Windows.Forms.ComboBox cmbStudyForm;
        private System.Windows.Forms.Label lblStudyForm;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label lblGroup;
        private System.Windows.Forms.TextBox txtSnils;
        private System.Windows.Forms.Label lblSnils;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.Label lblPassport;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Button btnDeleteStudent;
        private System.Windows.Forms.Button btnArchive;
        private System.Windows.Forms.Button btnCertificate;
        private System.Windows.Forms.Button btnAuditLog;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnLogout;
    }
}
using System;
using System.Data;
using MySql.Data.MySqlClient;
using PKGKH_StudentRecords.Models;

namespace PKGKH_StudentRecords.DataAccess
{
    /// <summary>
    /// Отвечает за авторизацию пользователей и ведение журнала аудита.
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Проверяет логин и пароль. Возвращает объект User или null, если данные неверны.
        /// </summary>
        public User Authenticate(string login, string password)
        {
            string sql = @"SELECT u.id, u.login, u.full_name, u.role_id, r.role_name 
                           FROM users u
                           JOIN roles r ON u.role_id = r.id
                           WHERE u.login = @login AND u.password = @password";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32("id"),
                            Login = reader.GetString("login"),
                            FullName = reader.GetString("full_name"),
                            RoleId = reader.GetInt32("role_id"),
                            RoleName = reader.GetString("role_name")
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Записывает действие пользователя в журнал аудита.
        /// </summary>
        public void LogAction(int userId, string actionText)
        {
            string sql = "INSERT INTO audit_logs (user_id, action_text) VALUES (@userId, @action)";
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@action", actionText);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Возвращает таблицу журнала аудита для просмотра Отделом кадров и Админом.
        /// </summary>
        public DataTable GetAuditLogs()
        {
            DataTable table = new DataTable();
            string sql = @"SELECT a.action_time AS 'Дата и время', 
                                  u.full_name AS 'Сотрудник', 
                                  r.role_name AS 'Роль', 
                                  a.action_text AS 'Действие'
                           FROM audit_logs a
                           JOIN users u ON a.user_id = u.id
                           JOIN roles r ON u.role_id = r.id
                           ORDER BY a.action_time DESC";

            using (var conn = DatabaseHelper.GetConnection())
            using (var adapter = new MySqlDataAdapter(sql, conn))
            {
                adapter.Fill(table);
            }
            return table;
        }
    }
}

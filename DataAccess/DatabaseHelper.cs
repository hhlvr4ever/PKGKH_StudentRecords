using MySql.Data.MySqlClient;

namespace PKGKH_StudentRecords.DataAccess
{
    /// <summary>
    /// Управляет подключением к базе данных MySQL на сервере OpenServer.
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            "Server=127.0.0.1;Database=pkgkh_students;Uid=root;Pwd=;";

        /// <summary>
        /// Открывает и возвращает соединение с базой данных.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
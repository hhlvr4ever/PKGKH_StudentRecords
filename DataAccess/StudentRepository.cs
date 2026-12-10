using System.Collections.Generic;
using MySql.Data.MySqlClient;
using PKGKH_StudentRecords.Models;

namespace PKGKH_StudentRecords.DataAccess
{
    /// <summary>
    /// Обеспечивает выполнение операций чтения, добавления, архивации и удаления студентов в БД.
    /// </summary>
    public class StudentRepository
    {
        /// <summary>
        /// Возвращает список студентов с учётом поискового запроса.
        /// </summary>
        public List<Student> GetAllStudents(string searchQuery = "")
        {
            List<Student> students = new List<Student>();
            string sql = @"SELECT s.id, s.full_name, s.birth_date, s.passport_data, 
                                  s.phone, s.snils, s.inn, s.social_status,
                                  s.group_id, g.group_number, s.study_form, s.status 
                           FROM students s
                           JOIN study_groups g ON s.group_id = g.id
                           WHERE s.full_name LIKE @search OR g.group_number LIKE @search
                           ORDER BY s.id DESC";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@search", $"%{searchQuery}%");
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = reader.GetInt32("id"),
                            FullName = reader.GetString("full_name"),
                            BirthDate = reader.GetDateTime("birth_date"),
                            PassportData = reader.GetString("passport_data"),
                            Phone = reader.GetString("phone"),
                            Snils = reader.GetString("snils"),
                            Inn = reader.IsDBNull(reader.GetOrdinal("inn")) ? "Не указан" : reader.GetString("inn"),
                            SocialStatus = reader.IsDBNull(reader.GetOrdinal("social_status")) ? "Обычный" : reader.GetString("social_status"),
                            GroupId = reader.GetInt32("group_id"),
                            GroupNumber = reader.GetString("group_number"),
                            StudyForm = reader.GetString("study_form"),
                            Status = reader.GetString("status")
                        });
                    }
                }
            }
            return students;
        }

        /// <summary>
        /// Возвращает список учебных групп из справочника.
        /// </summary>
        public List<StudyGroup> GetGroups()
        {
            List<StudyGroup> groups = new List<StudyGroup>();
            string sql = "SELECT id, group_number FROM study_groups ORDER BY group_number";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    groups.Add(new StudyGroup
                    {
                        Id = reader.GetInt32("id"),
                        GroupNumber = reader.GetString("group_number")
                    });
                }
            }
            return groups;
        }

        /// <summary>
        /// Добавляет нового студента в базу данных.
        /// </summary>
        public void AddStudent(Student student)
        {
            string sql = @"INSERT INTO students 
                           (full_name, birth_date, passport_data, phone, snils, inn, social_status, group_id, study_form, status) 
                           VALUES 
                           (@fullName, @birthDate, @passport, @phone, @snils, @inn, @socialStatus, @groupId, @studyForm, 'Учится')";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fullName", student.FullName);
                cmd.Parameters.AddWithValue("@birthDate", student.BirthDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@passport", student.PassportData);
                cmd.Parameters.AddWithValue("@phone", student.Phone);
                cmd.Parameters.AddWithValue("@snils", student.Snils);
                cmd.Parameters.AddWithValue("@inn", string.IsNullOrEmpty(student.Inn) ? "Не указан" : student.Inn);
                cmd.Parameters.AddWithValue("@socialStatus", string.IsNullOrEmpty(student.SocialStatus) ? "Обычный" : student.SocialStatus);
                cmd.Parameters.AddWithValue("@groupId", student.GroupId);
                cmd.Parameters.AddWithValue("@studyForm", student.StudyForm);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Переводит личное дело студента в статус «Архив».
        /// </summary>
        public void ArchiveStudent(int studentId)
        {
            string sql = "UPDATE students SET status = 'Архив' WHERE id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", studentId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Возвращает личное дело студента из архива в статус «Учится».
        /// </summary>
        public void RestoreStudent(int studentId)
        {
            string sql = "UPDATE students SET status = 'Учится' WHERE id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", studentId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Удаляет запись о студенте из базы данных по идентификатору.
        /// </summary>
        public void DeleteStudent(int studentId)
        {
            string sql = "DELETE FROM students WHERE id = @id";

            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", studentId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

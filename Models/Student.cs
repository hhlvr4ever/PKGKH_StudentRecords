using System;

namespace PKGKH_StudentRecords.Models
{
    /// <summary>
    /// Представляет сущность личного дела студента.
    /// </summary>
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string PassportData { get; set; }
        public string Phone { get; set; }
        public string Snils { get; set; }
        public int GroupId { get; set; }
        public string GroupNumber { get; set; }
        public string StudyForm { get; set; }
        public string Status { get; set; }
        public string Inn { get; set; }
        public string SocialStatus { get; set; }

    }
}

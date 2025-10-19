using System;
using System.Collections.Generic;
using Online_Registeration.Shared.Enums;

namespace Online_Registeration.Shared.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty; // For demo; store hashed in production
        public string College { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string CurrentSemester { get; set; } = string.Empty;
        public StudentStatus Status { get; set; } = StudentStatus.Active;
        public int CurrentCredits { get; set; }
        public int MaxCredits { get; set; } = 18;
        public int TotalAchievementHours { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Enrollment> Enrollments { get; set; } = new();
    }
}

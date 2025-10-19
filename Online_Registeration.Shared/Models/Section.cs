using System.Collections.Generic;

namespace Online_Registeration.Shared.Models
{
    public class Section
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string SectionNumber { get; set; } = string.Empty; // e.g., "001", "002"
        public string Instructor { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty; // e.g. "Monday 10:00-11:30"
        public string Day { get; set; } = string.Empty; // e.g., "Monday"
        public string TimeSlot { get; set; } = string.Empty; // e.g., "10:00-11:30"
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; } = 0;
        public string SectionType { get; set; } = "Lecture"; // "Lecture" or "Lab"
        public string Group { get; set; } = string.Empty; // e.g., "A", "B", "C"

        public Course? Course { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}

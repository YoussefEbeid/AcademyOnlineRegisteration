using System;
using Online_Registeration.Shared.Enums;

namespace Online_Registeration.Shared.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SectionId { get; set; }
        public DateTime EnrolledAtUtc { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        public Student? Student { get; set; }
        public Section? Section { get; set; }
    }
}

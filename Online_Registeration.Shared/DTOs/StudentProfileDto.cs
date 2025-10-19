namespace Online_Registeration.Shared.DTOs
{
    public class StudentProfileDto
    {
        public int Id { get; set; }
        public string RegistrationNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int CurrentCredits { get; set; }
    }
}


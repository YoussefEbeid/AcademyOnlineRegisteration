using System.Collections.Generic;

namespace Online_Registeration.Shared.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int Credits { get; set; }
        public string Prerequisites { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Semester { get; set; } = 1;

        public List<Section> Sections { get; set; } = new();
    }
}

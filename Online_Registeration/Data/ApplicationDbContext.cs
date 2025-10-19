using Microsoft.EntityFrameworkCore;
using Online_Registeration.Shared.Models;
using Online_Registeration.Shared.Enums;

namespace Online_Registeration.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Helper method to calculate Total Achievement Hours
            int CalculateTotalAchievementHours(string registrationNumber)
            {
                if (string.IsNullOrEmpty(registrationNumber) || registrationNumber.Length < 2)
                    return 0;

                var firstTwoDigits = registrationNumber.Substring(0, 2);
                
                if (int.TryParse(firstTwoDigits, out int yearPrefix))
                {
                    int startingYear = 2000 + yearPrefix;
                    int currentYear = 2025;
                    int yearsInCollege = currentYear - startingYear;
                    
                    // Calculate completed semesters (excluding current semester)
                    int completedSemesters = yearsInCollege * 2;
                    
                    // Cap based on college type (Engineering = 10 semesters, others = 8 semesters)
                    string college = GetCollegeByRegistration(registrationNumber);
                    int maxSemesters = college == "Faculty of Engineering" ? 10 : 8;
                    
                    if (completedSemesters > maxSemesters)
                        completedSemesters = maxSemesters;
                    
                    // Calculate hours: 16 credits per semester (average of 15-18)
                    int hoursPerSemester = 16;
                    return completedSemesters * hoursPerSemester;
                }
                
                return 0;
            }

            // Helper method to determine college by registration number
            string GetCollegeByRegistration(string registrationNumber)
            {
                var firstTwoDigits = registrationNumber.Substring(0, 2);
                
                // Based on the registration patterns in the database
                switch (firstTwoDigits)
                {
                    case "21": case "22": case "23": case "24": case "25":
                        return registrationNumber.EndsWith("137") || registrationNumber.EndsWith("139") || registrationNumber.EndsWith("142") 
                            ? "Faculty of Engineering" : "College of Computing & Information Technology";
                    case "88":
                        return registrationNumber.EndsWith("133") ? "Faculty of Engineering" : "College of Computing & Information Technology";
                    case "99":
                        return registrationNumber.EndsWith("135") ? "College of Computing & Information Technology" : "College of Business Administration";
                    case "20":
                        return registrationNumber.EndsWith("123") || registrationNumber.EndsWith("124") || registrationNumber.EndsWith("125") || registrationNumber.EndsWith("126") || registrationNumber.EndsWith("127")
                            ? "Faculty of Engineering" 
                            : (registrationNumber.EndsWith("128") || registrationNumber.EndsWith("129") || registrationNumber.EndsWith("130")
                                ? "College of Computing & Information Technology" 
                                : "College of Business Administration");
                    default:
                        return "Faculty of Engineering";
                }
            }

            // Helper method to assign semester based on course code
            int GetCourseSemester(string courseCode)
            {
                // Extract the number from course code (e.g., ChE101 -> 101)
                var numberPart = courseCode.Substring(2); // Remove department prefix (e.g., "ChE")
                
                if (int.TryParse(numberPart, out int courseNumber))
                {
                    // Assign semesters based on course number ranges
                    if (courseNumber >= 101 && courseNumber <= 107)
                        return 1; // First year courses
                    else if (courseNumber >= 108 && courseNumber <= 115)
                        return 2; // First year courses (second semester)
                    else if (courseNumber >= 201 && courseNumber <= 207)
                        return 3; // Second year courses
                    else if (courseNumber >= 208 && courseNumber <= 215)
                        return 4; // Second year courses (second semester)
                    else if (courseNumber >= 301 && courseNumber <= 307)
                        return 5; // Third year courses
                    else if (courseNumber >= 308 && courseNumber <= 315)
                        return 6; // Third year courses (second semester)
                    else if (courseNumber >= 401 && courseNumber <= 407)
                        return 7; // Fourth year courses
                    else if (courseNumber >= 408 && courseNumber <= 415)
                        return 8; // Fourth year courses (second semester)
                    else if (courseNumber >= 501 && courseNumber <= 507)
                        return 9; // Fifth year courses (for Engineering)
                    else if (courseNumber >= 508 && courseNumber <= 515)
                        return 10; // Fifth year courses (second semester)
                }
                
                return 1; // Default to semester 1
            }

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.RegistrationNumber)
                .IsUnique();

            modelBuilder.Entity<Section>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Sections)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed demo data with proper college structure and calculated semesters
            modelBuilder.Entity<Student>().HasData(
                // Faculty of Engineering (5 years) - Mixed starting years
                new Student { 
                    Id = 1, 
                    RegistrationNumber = "2500123", 
                    FullName = "Demo Student", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Mechanical Engineering",
                    CurrentSemester = "Semester 1 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 3,
                    MaxCredits = 18,
                    TotalAchievementHours = CalculateTotalAchievementHours("2500123")
                },
                new Student { 
                    Id = 2, 
                    RegistrationNumber = "2100124", 
                    FullName = "Ahmed Mohamed Al-Attar", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Electrical Engineering",
                    CurrentSemester = "Semester 9 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 0,
                    MaxCredits = 18,
                    TotalAchievementHours = CalculateTotalAchievementHours("2100124")
                },
                new Student { 
                    Id = 3, 
                    RegistrationNumber = "2200125", 
                    FullName = "Sara Hassan Mohamed", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Civil Engineering",
                    CurrentSemester = "Semester 7 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 6,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 4, 
                    RegistrationNumber = "2300126", 
                    FullName = "Omar Ali Ibrahim", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Chemical Engineering",
                    CurrentSemester = "Semester 5 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 12,
                    MaxCredits = 18,
                    TotalAchievementHours = CalculateTotalAchievementHours("2300126")
                },
                new Student { 
                    Id = 5, 
                    RegistrationNumber = "2400127", 
                    FullName = "Fatima Ahmed Salem", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Marine Engineering",
                    CurrentSemester = "Semester 3 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 9,
                    MaxCredits = 18
                },
                
                // College of Computing & Information Technology (4 years) - Mixed starting years
                new Student { 
                    Id = 6, 
                    RegistrationNumber = "2100128", 
                    FullName = "Youssef Mahmoud Hassan", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Computer Science",
                    CurrentSemester = "Semester 9 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 3,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 7, 
                    RegistrationNumber = "2200129", 
                    FullName = "Mariam Khaled Ali", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Information Systems",
                    CurrentSemester = "Semester 7 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 15,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 8, 
                    RegistrationNumber = "2500130", 
                    FullName = "Hassan Mohamed Farouk", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Software Engineering",
                    CurrentSemester = "Semester 1 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 6,
                    MaxCredits = 18
                },
                
                // College of Business Administration (4 years) - Mixed starting years
                new Student { 
                    Id = 9, 
                    RegistrationNumber = "2300131", 
                    FullName = "Nour El-Din Ahmed", 
                    Pin = "1234", 
                    College = "College of Business Administration",
                    Department = "Business Administration",
                    CurrentSemester = "Semester 5 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 9,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 10, 
                    RegistrationNumber = "2100132", 
                    FullName = "Layla Mahmoud Said", 
                    Pin = "1234", 
                    College = "College of Business Administration",
                    Department = "International Business",
                    CurrentSemester = "Semester 9 - Fall 2025",
                    Status = StudentStatus.Active, 
                    CurrentCredits = 12,
                    MaxCredits = 18
                },
                
                // Suspended Students
                new Student { 
                    Id = 11, 
                    RegistrationNumber = "2200133", 
                    FullName = "Mohamed Ali Hassan", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Mechanical Engineering",
                    CurrentSemester = "Semester 7 - Fall 2025",
                    Status = StudentStatus.Suspended, 
                    CurrentCredits = 6,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 12, 
                    RegistrationNumber = "2300134", 
                    FullName = "Aisha Khalil Omar", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Computer Science",
                    CurrentSemester = "Semester 5 - Fall 2025",
                    Status = StudentStatus.Suspended, 
                    CurrentCredits = 9,
                    MaxCredits = 18
                },
                
                // Withdrawn Students - Started 2019
                new Student { 
                    Id = 13, 
                    RegistrationNumber = "2100135", 
                    FullName = "Khalid Youssef Mohamed", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Software Engineering",
                    CurrentSemester = "Semester 9 - Fall 2025",
                    Status = StudentStatus.Withdrawn, 
                    CurrentCredits = 3,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 14, 
                    RegistrationNumber = "2400136", 
                    FullName = "Hala Ahmed Salem", 
                    Pin = "1234", 
                    College = "College of Business Administration",
                    Department = "Business Administration",
                    CurrentSemester = "Semester 3 - Fall 2025",
                    Status = StudentStatus.Withdrawn, 
                    CurrentCredits = 6,
                    MaxCredits = 18
                },
                
                // Graduated Students - Mixed starting years
                new Student { 
                    Id = 15, 
                    RegistrationNumber = "1900137", 
                    FullName = "Mahmoud Hassan Ali", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Mechanical Engineering",
                    CurrentSemester = "Graduated - Spring 2025",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 16, 
                    RegistrationNumber = "2000138", 
                    FullName = "Fatima Mohamed Ibrahim", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Computer Science",
                    CurrentSemester = "Graduated - Spring 2025",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 17, 
                    RegistrationNumber = "1900139", 
                    FullName = "Youssef Khalil Said", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Electrical Engineering",
                    CurrentSemester = "Graduated - Spring 2024",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 18, 
                    RegistrationNumber = "2100140", 
                    FullName = "Mariam Ahmed Farouk", 
                    Pin = "1234", 
                    College = "College of Business Administration",
                    Department = "International Business",
                    CurrentSemester = "Graduated - Spring 2024",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 19, 
                    RegistrationNumber = "2200141", 
                    FullName = "Hassan Omar Mohamed", 
                    Pin = "1234", 
                    College = "College of Computing & Information Technology",
                    Department = "Information Systems",
                    CurrentSemester = "Graduated - Fall 2023",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                },
                new Student { 
                    Id = 20, 
                    RegistrationNumber = "1900142", 
                    FullName = "Nour El-Din Mahmoud", 
                    Pin = "1234", 
                    College = "Faculty of Engineering",
                    Department = "Civil Engineering",
                    CurrentSemester = "Graduated - Fall 2023",
                    Status = StudentStatus.Graduated, 
                    CurrentCredits = 0,
                    MaxCredits = 18
                }
            );

            modelBuilder.Entity<Course>().HasData(
                // Faculty of Engineering - Mechanical Engineering Courses
                new Course { Id = 1, Code = "ME101", Title = "Engineering Mechanics", Credits = 3, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Fundamentals of statics and dynamics" },
                new Course { Id = 2, Code = "ME102", Title = "Engineering Drawing", Credits = 2, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Technical drawing and CAD basics" },
                new Course { Id = 3, Code = "ME201", Title = "Thermodynamics", Credits = 3, Prerequisites = "ME101", Department = "Mechanical Engineering", Description = "Heat and energy transfer principles" },
                new Course { Id = 4, Code = "ME202", Title = "Fluid Mechanics", Credits = 3, Prerequisites = "ME101", Department = "Mechanical Engineering", Description = "Fluid behavior and properties" },
                new Course { Id = 5, Code = "ME301", Title = "Machine Design", Credits = 3, Prerequisites = "ME201,ME202", Department = "Mechanical Engineering", Description = "Design of mechanical components" },
                new Course { Id = 6, Code = "ME302", Title = "Manufacturing Processes", Credits = 3, Prerequisites = "ME201", Department = "Mechanical Engineering", Description = "Production and manufacturing techniques" },

                // Faculty of Engineering - Electrical Engineering Courses
                new Course { Id = 7, Code = "EE101", Title = "Circuit Analysis", Credits = 3, Prerequisites = "None", Department = "Electrical Engineering", Description = "Basic electrical circuits" },
                new Course { Id = 8, Code = "EE102", Title = "Digital Logic Design", Credits = 3, Prerequisites = "None", Department = "Electrical Engineering", Description = "Boolean algebra and digital circuits" },
                new Course { Id = 9, Code = "EE201", Title = "Electronics", Credits = 3, Prerequisites = "EE101", Department = "Electrical Engineering", Description = "Semiconductor devices and circuits" },
                new Course { Id = 10, Code = "EE202", Title = "Signals and Systems", Credits = 3, Prerequisites = "EE101", Department = "Electrical Engineering", Description = "Signal processing fundamentals" },
                new Course { Id = 11, Code = "EE301", Title = "Power Systems", Credits = 3, Prerequisites = "EE201", Department = "Electrical Engineering", Description = "Electrical power generation and distribution" },
                new Course { Id = 12, Code = "EE302", Title = "Control Systems", Credits = 3, Prerequisites = "EE202", Department = "Electrical Engineering", Description = "Automatic control theory" },

                // Faculty of Engineering - Civil Engineering Courses
                new Course { Id = 13, Code = "CE101", Title = "Engineering Materials", Credits = 3, Prerequisites = "None", Department = "Civil Engineering", Description = "Properties of construction materials" },
                new Course { Id = 14, Code = "CE102", Title = "Surveying", Credits = 3, Prerequisites = "None", Department = "Civil Engineering", Description = "Land measurement techniques" },
                new Course { Id = 15, Code = "CE201", Title = "Structural Analysis", Credits = 3, Prerequisites = "CE101", Department = "Civil Engineering", Description = "Analysis of structures under loads" },
                new Course { Id = 16, Code = "CE202", Title = "Concrete Design", Credits = 3, Prerequisites = "CE201", Department = "Civil Engineering", Description = "Reinforced concrete structures" },
                new Course { Id = 17, Code = "CE301", Title = "Highway Engineering", Credits = 3, Prerequisites = "CE102", Department = "Civil Engineering", Description = "Road design and construction" },
                new Course { Id = 18, Code = "CE302", Title = "Water Resources", Credits = 3, Prerequisites = "CE101", Department = "Civil Engineering", Description = "Water management and hydraulics" },

                // Faculty of Engineering - Chemical Engineering Courses
                new Course { Id = 19, Code = "ChE101", Title = "Chemical Process Calculations", Credits = 3, Prerequisites = "None", Department = "Chemical Engineering", Description = "Material and energy balances", Semester = GetCourseSemester("ChE101") },
                new Course { Id = 20, Code = "ChE102", Title = "Organic Chemistry", Credits = 3, Prerequisites = "None", Department = "Chemical Engineering", Description = "Organic compounds and reactions", Semester = GetCourseSemester("ChE102") },
                new Course { Id = 21, Code = "ChE201", Title = "Heat Transfer", Credits = 3, Prerequisites = "ChE101", Department = "Chemical Engineering", Description = "Heat transfer mechanisms", Semester = GetCourseSemester("ChE201") },
                new Course { Id = 22, Code = "ChE202", Title = "Mass Transfer", Credits = 3, Prerequisites = "ChE101", Department = "Chemical Engineering", Description = "Mass transfer operations", Semester = GetCourseSemester("ChE202") },
                new Course { Id = 23, Code = "ChE301", Title = "Chemical Reactor Design", Credits = 3, Prerequisites = "ChE201,ChE202", Department = "Chemical Engineering", Description = "Design of chemical reactors", Semester = GetCourseSemester("ChE301") },
                new Course { Id = 24, Code = "ChE302", Title = "Process Control", Credits = 3, Prerequisites = "ChE201", Department = "Chemical Engineering", Description = "Control of chemical processes", Semester = GetCourseSemester("ChE302") },

                // Faculty of Engineering - Marine Engineering Courses
                new Course { Id = 25, Code = "MarE101", Title = "Marine Engineering Fundamentals", Credits = 3, Prerequisites = "None", Department = "Marine Engineering", Description = "Introduction to marine systems" },
                new Course { Id = 26, Code = "MarE102", Title = "Ship Construction", Credits = 3, Prerequisites = "None", Department = "Marine Engineering", Description = "Ship building and structure" },
                new Course { Id = 27, Code = "MarE201", Title = "Marine Propulsion", Credits = 3, Prerequisites = "MarE101", Department = "Marine Engineering", Description = "Ship propulsion systems" },
                new Course { Id = 28, Code = "MarE202", Title = "Marine Electrical Systems", Credits = 3, Prerequisites = "MarE101", Department = "Marine Engineering", Description = "Electrical systems on ships" },
                new Course { Id = 29, Code = "MarE301", Title = "Ship Maintenance", Credits = 3, Prerequisites = "MarE201", Department = "Marine Engineering", Description = "Maintenance of marine equipment" },
                new Course { Id = 30, Code = "MarE302", Title = "Marine Safety", Credits = 3, Prerequisites = "MarE201", Department = "Marine Engineering", Description = "Safety systems and procedures" },

                // College of Computing & Information Technology - Computer Science Courses
                new Course { Id = 31, Code = "CS101", Title = "Introduction to Programming", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Basic programming concepts" },
                new Course { Id = 32, Code = "CS102", Title = "Programming Lab", Credits = 1, Prerequisites = "CS101", Department = "Computer Science", Description = "Hands-on programming practice" },
                new Course { Id = 33, Code = "CS103", Title = "Computer Fundamentals", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Computer hardware and software basics" },
                new Course { Id = 34, Code = "CS104", Title = "Discrete Mathematics", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Mathematical foundations for CS" },
                new Course { Id = 35, Code = "CS201", Title = "Data Structures", Credits = 3, Prerequisites = "CS101", Department = "Computer Science", Description = "Data organization and algorithms" },
                new Course { Id = 36, Code = "CS202", Title = "Database Systems", Credits = 3, Prerequisites = "CS101", Department = "Computer Science", Description = "Database design and management" },
                new Course { Id = 37, Code = "CS301", Title = "Operating Systems", Credits = 3, Prerequisites = "CS201", Department = "Computer Science", Description = "System software and processes" },
                new Course { Id = 38, Code = "CS302", Title = "Computer Networks", Credits = 3, Prerequisites = "CS201", Department = "Computer Science", Description = "Network protocols and communication" },

                // College of Computing & Information Technology - Information Systems Courses
                new Course { Id = 39, Code = "IS101", Title = "Business Information Systems", Credits = 3, Prerequisites = "None", Department = "Information Systems", Description = "Introduction to business systems" },
                new Course { Id = 40, Code = "IS102", Title = "Database Management", Credits = 3, Prerequisites = "IS101", Department = "Information Systems", Description = "Database design for business" },
                new Course { Id = 41, Code = "IS201", Title = "Systems Analysis and Design", Credits = 3, Prerequisites = "IS102", Department = "Information Systems", Description = "System development methodology" },
                new Course { Id = 42, Code = "IS202", Title = "E-Commerce", Credits = 3, Prerequisites = "IS101", Department = "Information Systems", Description = "Electronic commerce systems" },
                new Course { Id = 43, Code = "IS301", Title = "IT Project Management", Credits = 3, Prerequisites = "IS201", Department = "Information Systems", Description = "Managing IT projects" },
                new Course { Id = 44, Code = "IS302", Title = "Information Security", Credits = 3, Prerequisites = "IS201", Department = "Information Systems", Description = "Security in information systems" },

                // College of Computing & Information Technology - Software Engineering Courses
                new Course { Id = 45, Code = "SE101", Title = "Software Engineering Fundamentals", Credits = 3, Prerequisites = "None", Department = "Software Engineering", Description = "Introduction to software development" },
                new Course { Id = 46, Code = "SE102", Title = "Object-Oriented Programming", Credits = 3, Prerequisites = "SE101", Department = "Software Engineering", Description = "OOP principles and practices" },
                new Course { Id = 47, Code = "SE201", Title = "Software Design Patterns", Credits = 3, Prerequisites = "SE102", Department = "Software Engineering", Description = "Design patterns and architectures" },
                new Course { Id = 48, Code = "SE202", Title = "Software Testing", Credits = 3, Prerequisites = "SE101", Department = "Software Engineering", Description = "Testing methodologies and tools" },
                new Course { Id = 49, Code = "SE301", Title = "Software Project Management", Credits = 3, Prerequisites = "SE201", Department = "Software Engineering", Description = "Managing software projects" },
                new Course { Id = 50, Code = "SE302", Title = "Software Quality Assurance", Credits = 3, Prerequisites = "SE202", Department = "Software Engineering", Description = "Quality standards and metrics" },

                // College of Business Administration - Business Administration Courses
                new Course { Id = 51, Code = "BA101", Title = "Principles of Management", Credits = 3, Prerequisites = "None", Department = "Business Administration", Description = "Fundamental management concepts" },
                new Course { Id = 52, Code = "BA102", Title = "Business Mathematics", Credits = 3, Prerequisites = "None", Department = "Business Administration", Description = "Mathematical applications in business" },
                new Course { Id = 53, Code = "BA201", Title = "Marketing Management", Credits = 3, Prerequisites = "BA101", Department = "Business Administration", Description = "Marketing strategies and principles" },
                new Course { Id = 54, Code = "BA202", Title = "Financial Management", Credits = 3, Prerequisites = "BA102", Department = "Business Administration", Description = "Corporate finance and investment" },
                new Course { Id = 55, Code = "BA301", Title = "Strategic Management", Credits = 3, Prerequisites = "BA201,BA202", Department = "Business Administration", Description = "Strategic planning and analysis" },
                new Course { Id = 56, Code = "BA302", Title = "Operations Management", Credits = 3, Prerequisites = "BA201", Department = "Business Administration", Description = "Production and operations" },

                // College of Business Administration - International Business Courses
                new Course { Id = 57, Code = "IB101", Title = "International Business Environment", Credits = 3, Prerequisites = "None", Department = "International Business", Description = "Global business context" },
                new Course { Id = 58, Code = "IB102", Title = "Cross-Cultural Management", Credits = 3, Prerequisites = "IB101", Department = "International Business", Description = "Managing across cultures" },
                new Course { Id = 59, Code = "IB201", Title = "Global Marketing", Credits = 3, Prerequisites = "IB101", Department = "International Business", Description = "International marketing strategies" },
                new Course { Id = 60, Code = "IB202", Title = "International Finance", Credits = 3, Prerequisites = "IB101", Department = "International Business", Description = "Global financial markets" },
                new Course { Id = 61, Code = "IB301", Title = "International Trade", Credits = 3, Prerequisites = "IB201,IB202", Department = "International Business", Description = "Trade policies and practices" },
                new Course { Id = 62, Code = "IB302", Title = "Global Supply Chain", Credits = 3, Prerequisites = "IB201", Department = "International Business", Description = "International logistics and supply" },

                // Additional courses for more registration options
                // Faculty of Engineering - Mechanical Engineering (Additional)
                new Course { Id = 63, Code = "ME401", Title = "Advanced Thermodynamics", Credits = 3, Prerequisites = "ME301", Department = "Mechanical Engineering", Description = "Advanced heat transfer concepts" },
                new Course { Id = 64, Code = "ME402", Title = "Robotics and Automation", Credits = 3, Prerequisites = "ME201", Department = "Mechanical Engineering", Description = "Industrial robotics systems" },
                new Course { Id = 65, Code = "ME403", Title = "Engineering Economics", Credits = 2, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Economic analysis in engineering" },

                // Faculty of Engineering - Electrical Engineering (Additional)
                new Course { Id = 66, Code = "EE401", Title = "Power Electronics", Credits = 3, Prerequisites = "EE301", Department = "Electrical Engineering", Description = "Electronic power conversion" },
                new Course { Id = 67, Code = "EE402", Title = "Renewable Energy Systems", Credits = 3, Prerequisites = "EE201", Department = "Electrical Engineering", Description = "Solar and wind energy systems" },
                new Course { Id = 68, Code = "EE403", Title = "Digital Signal Processing", Credits = 3, Prerequisites = "EE202", Department = "Electrical Engineering", Description = "Advanced signal processing" },

                // Faculty of Engineering - Civil Engineering (Additional)
                new Course { Id = 69, Code = "CE401", Title = "Geotechnical Engineering", Credits = 3, Prerequisites = "CE201", Department = "Civil Engineering", Description = "Soil mechanics and foundations" },
                new Course { Id = 70, Code = "CE402", Title = "Environmental Engineering", Credits = 3, Prerequisites = "CE101", Department = "Civil Engineering", Description = "Water and waste treatment" },
                new Course { Id = 71, Code = "CE403", Title = "Transportation Engineering", Credits = 3, Prerequisites = "CE102", Department = "Civil Engineering", Description = "Traffic and transportation systems" },

                // Faculty of Engineering - Chemical Engineering (Additional)
                new Course { Id = 72, Code = "ChE401", Title = "Petroleum Engineering", Credits = 3, Prerequisites = "ChE301", Department = "Chemical Engineering", Description = "Oil and gas processing", Semester = GetCourseSemester("ChE401") },
                new Course { Id = 73, Code = "ChE402", Title = "Environmental Chemistry", Credits = 3, Prerequisites = "ChE201", Department = "Chemical Engineering", Description = "Environmental impact of chemicals", Semester = GetCourseSemester("ChE402") },
                new Course { Id = 74, Code = "ChE403", Title = "Biotechnology", Credits = 3, Prerequisites = "ChE202", Department = "Chemical Engineering", Description = "Biological process engineering", Semester = GetCourseSemester("ChE403") },

                // Faculty of Engineering - Marine Engineering (Additional)
                new Course { Id = 75, Code = "MarE401", Title = "Offshore Engineering", Credits = 3, Prerequisites = "MarE301", Department = "Marine Engineering", Description = "Offshore structures and systems" },
                new Course { Id = 76, Code = "MarE402", Title = "Port Engineering", Credits = 3, Prerequisites = "MarE201", Department = "Marine Engineering", Description = "Port design and operations" },
                new Course { Id = 77, Code = "MarE403", Title = "Marine Environmental Science", Credits = 3, Prerequisites = "MarE101", Department = "Marine Engineering", Description = "Environmental aspects of marine engineering" },

                // College of Computing & Information Technology - Computer Science (Additional)
                new Course { Id = 78, Code = "CS401", Title = "Artificial Intelligence", Credits = 3, Prerequisites = "CS301", Department = "Computer Science", Description = "AI algorithms and applications" },
                new Course { Id = 79, Code = "CS402", Title = "Machine Learning", Credits = 3, Prerequisites = "CS201", Department = "Computer Science", Description = "ML algorithms and data analysis" },
                new Course { Id = 80, Code = "CS403", Title = "Cybersecurity", Credits = 3, Prerequisites = "CS302", Department = "Computer Science", Description = "Information security principles" },
                new Course { Id = 81, Code = "CS404", Title = "Web Development", Credits = 3, Prerequisites = "CS101", Department = "Computer Science", Description = "Modern web technologies" },
                new Course { Id = 82, Code = "CS405", Title = "Mobile App Development", Credits = 3, Prerequisites = "CS201", Department = "Computer Science", Description = "iOS and Android development" },

                // College of Computing & Information Technology - Information Systems (Additional)
                new Course { Id = 83, Code = "IS401", Title = "Enterprise Resource Planning", Credits = 3, Prerequisites = "IS301", Department = "Information Systems", Description = "ERP systems implementation" },
                new Course { Id = 84, Code = "IS402", Title = "Business Intelligence", Credits = 3, Prerequisites = "IS201", Department = "Information Systems", Description = "Data analytics for business" },
                new Course { Id = 85, Code = "IS403", Title = "Cloud Computing", Credits = 3, Prerequisites = "IS102", Department = "Information Systems", Description = "Cloud platforms and services" },
                new Course { Id = 86, Code = "IS404", Title = "Digital Marketing", Credits = 3, Prerequisites = "IS101", Department = "Information Systems", Description = "Online marketing strategies" },

                // College of Computing & Information Technology - Software Engineering (Additional)
                new Course { Id = 87, Code = "SE401", Title = "Software Architecture", Credits = 3, Prerequisites = "SE301", Department = "Software Engineering", Description = "Large-scale system design" },
                new Course { Id = 88, Code = "SE402", Title = "DevOps and Deployment", Credits = 3, Prerequisites = "SE201", Department = "Software Engineering", Description = "Continuous integration and deployment" },
                new Course { Id = 89, Code = "SE403", Title = "Agile Development", Credits = 3, Prerequisites = "SE101", Department = "Software Engineering", Description = "Agile methodologies and practices" },
                new Course { Id = 90, Code = "SE404", Title = "Mobile Software Development", Credits = 3, Prerequisites = "SE102", Department = "Software Engineering", Description = "Cross-platform mobile development" },

                // College of Business Administration - Business Administration (Additional)
                new Course { Id = 91, Code = "BA401", Title = "Entrepreneurship", Credits = 3, Prerequisites = "BA301", Department = "Business Administration", Description = "Starting and managing new ventures" },
                new Course { Id = 92, Code = "BA402", Title = "International Management", Credits = 3, Prerequisites = "BA201", Department = "Business Administration", Description = "Managing global organizations" },
                new Course { Id = 93, Code = "BA403", Title = "Business Analytics", Credits = 3, Prerequisites = "BA202", Department = "Business Administration", Description = "Data-driven business decisions" },
                new Course { Id = 94, Code = "BA404", Title = "Leadership and Team Management", Credits = 3, Prerequisites = "BA101", Department = "Business Administration", Description = "Effective leadership practices" },

                // College of Business Administration - International Business (Additional)
                new Course { Id = 95, Code = "IB401", Title = "Global Strategy", Credits = 3, Prerequisites = "IB301", Department = "International Business", Description = "Strategic planning for global markets" },
                new Course { Id = 96, Code = "IB402", Title = "International Law", Credits = 3, Prerequisites = "IB101", Department = "International Business", Description = "Legal aspects of international business" },
                new Course { Id = 97, Code = "IB403", Title = "Global Economics", Credits = 3, Prerequisites = "IB202", Department = "International Business", Description = "Economic principles in global context" },
                new Course { Id = 98, Code = "IB404", Title = "International Negotiations", Credits = 3, Prerequisites = "IB102", Department = "International Business", Description = "Cross-cultural negotiation skills" },

                // Additional Basic Courses (No Prerequisites) - Faculty of Engineering
                new Course { Id = 99, Code = "ME104", Title = "Engineering Mathematics", Credits = 3, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Mathematical foundations for engineering" },
                new Course { Id = 100, Code = "ME105", Title = "Engineering Physics", Credits = 3, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Physics principles for engineers" },
                new Course { Id = 101, Code = "ME106", Title = "Engineering Chemistry", Credits = 3, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Chemical principles for engineers" },
                new Course { Id = 102, Code = "ME107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 103, Code = "ME108", Title = "Engineering Ethics", Credits = 2, Prerequisites = "None", Department = "Mechanical Engineering", Description = "Professional ethics in engineering" },

                new Course { Id = 104, Code = "EE104", Title = "Engineering Mathematics", Credits = 3, Prerequisites = "None", Department = "Electrical Engineering", Description = "Mathematical foundations for electrical engineering" },
                new Course { Id = 105, Code = "EE105", Title = "Engineering Physics", Credits = 3, Prerequisites = "None", Department = "Electrical Engineering", Description = "Physics principles for electrical engineers" },
                new Course { Id = 106, Code = "EE106", Title = "Engineering Chemistry", Credits = 3, Prerequisites = "None", Department = "Electrical Engineering", Description = "Chemical principles for electrical engineers" },
                new Course { Id = 107, Code = "EE107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Electrical Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 108, Code = "EE108", Title = "Engineering Ethics", Credits = 2, Prerequisites = "None", Department = "Electrical Engineering", Description = "Professional ethics in electrical engineering" },

                new Course { Id = 109, Code = "CE104", Title = "Engineering Mathematics", Credits = 3, Prerequisites = "None", Department = "Civil Engineering", Description = "Mathematical foundations for civil engineering" },
                new Course { Id = 110, Code = "CE105", Title = "Engineering Physics", Credits = 3, Prerequisites = "None", Department = "Civil Engineering", Description = "Physics principles for civil engineers" },
                new Course { Id = 111, Code = "CE106", Title = "Engineering Chemistry", Credits = 3, Prerequisites = "None", Department = "Civil Engineering", Description = "Chemical principles for civil engineers" },
                new Course { Id = 112, Code = "CE107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Civil Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 113, Code = "CE108", Title = "Engineering Ethics", Credits = 2, Prerequisites = "None", Department = "Civil Engineering", Description = "Professional ethics in civil engineering" },

                new Course { Id = 114, Code = "ChE104", Title = "Engineering Mathematics", Credits = 3, Prerequisites = "None", Department = "Chemical Engineering", Description = "Mathematical foundations for chemical engineering" },
                new Course { Id = 115, Code = "ChE105", Title = "Engineering Physics", Credits = 3, Prerequisites = "None", Department = "Chemical Engineering", Description = "Physics principles for chemical engineers" },
                new Course { Id = 116, Code = "ChE106", Title = "Engineering Chemistry", Credits = 3, Prerequisites = "None", Department = "Chemical Engineering", Description = "Chemical principles for chemical engineers" },
                new Course { Id = 117, Code = "ChE107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Chemical Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 118, Code = "ChE108", Title = "Engineering Ethics", Credits = 2, Prerequisites = "None", Department = "Chemical Engineering", Description = "Professional ethics in chemical engineering" },

                new Course { Id = 119, Code = "MarE104", Title = "Marine Mathematics", Credits = 3, Prerequisites = "None", Department = "Marine Engineering", Description = "Mathematical foundations for marine engineering" },
                new Course { Id = 120, Code = "MarE105", Title = "Marine Physics", Credits = 3, Prerequisites = "None", Department = "Marine Engineering", Description = "Physics principles for marine engineers" },
                new Course { Id = 121, Code = "MarE106", Title = "Marine Chemistry", Credits = 3, Prerequisites = "None", Department = "Marine Engineering", Description = "Chemical principles for marine engineers" },
                new Course { Id = 122, Code = "MarE107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Marine Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 123, Code = "MarE108", Title = "Marine Ethics", Credits = 2, Prerequisites = "None", Department = "Marine Engineering", Description = "Professional ethics in marine engineering" },

                // Additional Basic Courses (No Prerequisites) - College of Computing & Information Technology
                new Course { Id = 124, Code = "CS105", Title = "Computer Mathematics", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Mathematical foundations for computer science" },
                new Course { Id = 125, Code = "CS106", Title = "Computer Physics", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Physics principles for computer scientists" },
                new Course { Id = 126, Code = "CS107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Computer Science", Description = "Written and oral technical communication" },
                new Course { Id = 127, Code = "CS108", Title = "Professional Ethics", Credits = 2, Prerequisites = "None", Department = "Computer Science", Description = "Professional ethics in computing" },
                new Course { Id = 128, Code = "CS109", Title = "Introduction to Algorithms", Credits = 3, Prerequisites = "None", Department = "Computer Science", Description = "Basic algorithmic thinking" },

                new Course { Id = 129, Code = "IS105", Title = "Business Mathematics", Credits = 3, Prerequisites = "None", Department = "Information Systems", Description = "Mathematical foundations for business systems" },
                new Course { Id = 130, Code = "IS106", Title = "Business Communication", Credits = 2, Prerequisites = "None", Department = "Information Systems", Description = "Communication skills for business" },
                new Course { Id = 131, Code = "IS107", Title = "Professional Ethics", Credits = 2, Prerequisites = "None", Department = "Information Systems", Description = "Professional ethics in business systems" },
                new Course { Id = 132, Code = "IS108", Title = "Introduction to Business", Credits = 3, Prerequisites = "None", Department = "Information Systems", Description = "Basic business concepts" },

                new Course { Id = 133, Code = "SE105", Title = "Software Mathematics", Credits = 3, Prerequisites = "None", Department = "Software Engineering", Description = "Mathematical foundations for software engineering" },
                new Course { Id = 134, Code = "SE106", Title = "Software Physics", Credits = 3, Prerequisites = "None", Department = "Software Engineering", Description = "Physics principles for software engineers" },
                new Course { Id = 135, Code = "SE107", Title = "Technical Communication", Credits = 2, Prerequisites = "None", Department = "Software Engineering", Description = "Written and oral technical communication" },
                new Course { Id = 136, Code = "SE108", Title = "Professional Ethics", Credits = 2, Prerequisites = "None", Department = "Software Engineering", Description = "Professional ethics in software engineering" },
                new Course { Id = 137, Code = "SE109", Title = "Introduction to Software", Credits = 3, Prerequisites = "None", Department = "Software Engineering", Description = "Basic software concepts" },

                // Additional Basic Courses (No Prerequisites) - College of Business Administration
                new Course { Id = 138, Code = "BA105", Title = "Business Mathematics", Credits = 3, Prerequisites = "None", Department = "Business Administration", Description = "Mathematical foundations for business" },
                new Course { Id = 139, Code = "BA106", Title = "Business Communication", Credits = 2, Prerequisites = "None", Department = "Business Administration", Description = "Communication skills for business professionals" },
                new Course { Id = 140, Code = "BA107", Title = "Business Ethics", Credits = 2, Prerequisites = "None", Department = "Business Administration", Description = "Professional ethics in business" },
                new Course { Id = 141, Code = "BA108", Title = "Introduction to Economics", Credits = 3, Prerequisites = "None", Department = "Business Administration", Description = "Basic economic principles" },
                new Course { Id = 142, Code = "BA109", Title = "Introduction to Accounting", Credits = 3, Prerequisites = "None", Department = "Business Administration", Description = "Basic accounting principles" },

                new Course { Id = 143, Code = "IB105", Title = "International Mathematics", Credits = 3, Prerequisites = "None", Department = "International Business", Description = "Mathematical foundations for international business" },
                new Course { Id = 144, Code = "IB106", Title = "International Communication", Credits = 2, Prerequisites = "None", Department = "International Business", Description = "Communication skills for international business" },
                new Course { Id = 145, Code = "IB107", Title = "International Ethics", Credits = 2, Prerequisites = "None", Department = "International Business", Description = "Professional ethics in international business" },
                new Course { Id = 146, Code = "IB108", Title = "Introduction to International Trade", Credits = 3, Prerequisites = "None", Department = "International Business", Description = "Basic international trade concepts" },
                new Course { Id = 147, Code = "IB109", Title = "Cultural Studies", Credits = 3, Prerequisites = "None", Department = "International Business", Description = "Understanding different cultures in business" }
            );

            modelBuilder.Entity<Section>().HasData(
                // Faculty of Engineering - Mechanical Engineering Sections
                new Section { Id = 1, CourseId = 1, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 101", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 2, CourseId = 2, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 201", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 3, CourseId = 3, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 102", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 4, CourseId = 4, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 202", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 5, CourseId = 5, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 103", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 6, CourseId = 6, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 203", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 7, CourseId = 63, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 104", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 8, CourseId = 64, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 204", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 9, CourseId = 65, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 105", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Faculty of Engineering - Electrical Engineering Sections
                new Section { Id = 10, CourseId = 7, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 106", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 11, CourseId = 8, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 205", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 12, CourseId = 9, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 107", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 13, CourseId = 10, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 206", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 14, CourseId = 11, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 108", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 15, CourseId = 12, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 207", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 16, CourseId = 66, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 109", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 17, CourseId = 67, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 208", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 18, CourseId = 68, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 110", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Faculty of Engineering - Civil Engineering Sections
                new Section { Id = 19, CourseId = 13, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 111", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 20, CourseId = 14, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 209", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 21, CourseId = 15, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 112", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 22, CourseId = 16, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 210", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 23, CourseId = 17, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 113", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 24, CourseId = 18, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 211", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 25, CourseId = 69, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 114", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 26, CourseId = 70, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 212", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 27, CourseId = 71, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 115", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Faculty of Engineering - Chemical Engineering Sections
                new Section { Id = 28, CourseId = 19, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 116", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 29, CourseId = 20, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 213", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 30, CourseId = 21, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 117", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 31, CourseId = 22, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 214", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 32, CourseId = 23, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 118", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 33, CourseId = 24, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 215", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 34, CourseId = 72, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 119", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 35, CourseId = 73, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 216", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 36, CourseId = 74, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 120", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Faculty of Engineering - Marine Engineering Sections
                new Section { Id = 37, CourseId = 25, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 121", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 38, CourseId = 26, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 217", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 39, CourseId = 27, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 122", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 40, CourseId = 28, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 218", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 41, CourseId = 29, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 123", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 42, CourseId = 30, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 219", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 43, CourseId = 75, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 124", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 44, CourseId = 76, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 220", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 45, CourseId = 77, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 125", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // College of Computing & Information Technology - Computer Science Sections
                new Section { Id = 46, CourseId = 31, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 126", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 47, CourseId = 32, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 221", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 48, CourseId = 33, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 127", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 49, CourseId = 34, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 222", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 50, CourseId = 35, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 128", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 51, CourseId = 36, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 223", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 52, CourseId = 37, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 129", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 53, CourseId = 38, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 224", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 54, CourseId = 78, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 130", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 55, CourseId = 79, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Lab 225", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 56, CourseId = 80, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 131", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 57, CourseId = 81, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Lab 226", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 58, CourseId = 82, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 132", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // College of Computing & Information Technology - Information Systems Sections
                new Section { Id = 59, CourseId = 39, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 133", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 60, CourseId = 40, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 227", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 61, CourseId = 41, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 134", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 62, CourseId = 42, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 228", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 63, CourseId = 43, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 135", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 64, CourseId = 44, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Lab 229", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 65, CourseId = 83, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 136", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 66, CourseId = 84, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Lab 230", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 67, CourseId = 85, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 137", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 68, CourseId = 86, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Lab 231", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },

                // College of Computing & Information Technology - Software Engineering Sections
                new Section { Id = 69, CourseId = 45, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 138", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 70, CourseId = 46, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Lab 232", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 71, CourseId = 47, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 139", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 72, CourseId = 48, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Lab 233", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 73, CourseId = 49, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 140", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 74, CourseId = 50, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 234", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 75, CourseId = 87, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 141", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 76, CourseId = 88, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 235", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 77, CourseId = 89, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 142", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 78, CourseId = 90, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 236", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },

                // College of Business Administration - Business Administration Sections
                new Section { Id = 79, CourseId = 51, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 143", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 80, CourseId = 52, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 237", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 81, CourseId = 53, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 144", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 82, CourseId = 54, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Lab 238", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 83, CourseId = 55, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 145", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 84, CourseId = 56, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Lab 239", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 85, CourseId = 91, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 146", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 86, CourseId = 92, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Lab 240", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 87, CourseId = 93, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 147", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 88, CourseId = 94, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Lab 241", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },

                // College of Business Administration - International Business Sections
                new Section { Id = 89, CourseId = 57, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 148", Schedule = "Thursday 10:00-11:30", Day = "Thursday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 90, CourseId = 58, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Lab 242", Schedule = "Sunday 14:00-16:00", Day = "Sunday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 91, CourseId = 59, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 149", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 92, CourseId = 60, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 243", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 93, CourseId = 61, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 150", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 94, CourseId = 62, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 244", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 95, CourseId = 95, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 151", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 96, CourseId = 96, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 245", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 97, CourseId = 97, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 152", Schedule = "Tuesday 10:00-11:30", Day = "Tuesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 98, CourseId = 98, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 246", Schedule = "Wednesday 14:00-16:00", Day = "Wednesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },

                // Additional Basic Courses Sections (No Prerequisites) - Faculty of Engineering
                // Mechanical Engineering Basic Courses
                new Section { Id = 99, CourseId = 99, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 153", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 100, CourseId = 100, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 247", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 101, CourseId = 101, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 154", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 102, CourseId = 102, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 248", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 103, CourseId = 103, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 155", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Electrical Engineering Basic Courses
                new Section { Id = 104, CourseId = 104, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 156", Schedule = "Monday 14:00-16:00", Day = "Monday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 105, CourseId = 105, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Lab 249", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 106, CourseId = 106, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 157", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 107, CourseId = 107, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Lab 250", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 108, CourseId = 108, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 158", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Civil Engineering Basic Courses
                new Section { Id = 109, CourseId = 109, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 159", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 110, CourseId = 110, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Lab 251", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 111, CourseId = 111, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 160", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 112, CourseId = 112, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Lab 252", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 113, CourseId = 113, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 161", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Chemical Engineering Basic Courses
                new Section { Id = 114, CourseId = 114, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 162", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 115, CourseId = 115, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Lab 253", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 116, CourseId = 116, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 163", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 117, CourseId = 117, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Lab 254", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 118, CourseId = 118, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 164", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Marine Engineering Basic Courses
                new Section { Id = 119, CourseId = 119, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 165", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 120, CourseId = 120, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Lab 255", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 121, CourseId = 121, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Hall 166", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 122, CourseId = 122, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Lab 256", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 123, CourseId = 123, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Hall 167", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Computer Science Basic Courses
                new Section { Id = 124, CourseId = 124, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 168", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 125, CourseId = 125, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Lab 257", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 126, CourseId = 126, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 169", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 127, CourseId = 127, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 258", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 128, CourseId = 128, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 170", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Information Systems Basic Courses
                new Section { Id = 129, CourseId = 129, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 171", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 130, CourseId = 130, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Lab 259", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 131, CourseId = 131, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 172", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 132, CourseId = 132, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Lab 260", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },

                // Software Engineering Basic Courses
                new Section { Id = 133, CourseId = 133, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 173", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 134, CourseId = 134, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Lab 261", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 135, CourseId = 135, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Hall 174", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 136, CourseId = 136, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Lab 262", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 137, CourseId = 137, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Hall 175", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // Business Administration Basic Courses
                new Section { Id = 138, CourseId = 138, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 176", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 139, CourseId = 139, SectionNumber = "001", Instructor = "Dr. Youssef Mahmoud", Room = "Lab 263", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 140, CourseId = 140, SectionNumber = "001", Instructor = "Dr. Layla Ibrahim", Room = "Hall 177", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 141, CourseId = 141, SectionNumber = "001", Instructor = "Dr. Hassan Mohamed", Room = "Lab 264", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 142, CourseId = 142, SectionNumber = "001", Instructor = "Dr. Nour Ahmed", Room = "Hall 178", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },

                // International Business Basic Courses
                new Section { Id = 143, CourseId = 143, SectionNumber = "001", Instructor = "Dr. Khalid Salem", Room = "Hall 179", Schedule = "Monday 10:00-11:30", Day = "Monday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 144, CourseId = 144, SectionNumber = "001", Instructor = "Dr. Ahmed Hassan", Room = "Lab 265", Schedule = "Tuesday 14:00-16:00", Day = "Tuesday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 145, CourseId = 145, SectionNumber = "001", Instructor = "Dr. Fatima Ali", Room = "Hall 180", Schedule = "Wednesday 10:00-11:30", Day = "Wednesday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" },
                new Section { Id = 146, CourseId = 146, SectionNumber = "001", Instructor = "Dr. Omar Khalil", Room = "Lab 266", Schedule = "Thursday 14:00-16:00", Day = "Thursday", TimeSlot = "14:00-16:00", Capacity = 25, SectionType = "Lab", Group = "A" },
                new Section { Id = 147, CourseId = 147, SectionNumber = "001", Instructor = "Dr. Mariam Said", Room = "Hall 181", Schedule = "Sunday 10:00-11:30", Day = "Sunday", TimeSlot = "10:00-11:30", Capacity = 25, SectionType = "Lecture", Group = "A" }
            );
        }
    }
}


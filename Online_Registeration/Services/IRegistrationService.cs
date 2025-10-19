using Online_Registeration.Shared.Models;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Services
{
    public interface IRegistrationService
    {
        Task<Student?> GetStudentByRegistrationNumberAsync(string registrationNumber);
        Task<Student> CreateStudentAsync(Student student);
        Task<List<Course>> GetAllCoursesAsync();
        Task<List<Section>> GetSectionsByCourseIdAsync(int courseId);
        Task<Enrollment> EnrollStudentAsync(int studentId, int sectionId);
        Task<bool> DropEnrollmentAsync(int enrollmentId);
        Task<List<Enrollment>> GetStudentEnrollmentsAsync(int studentId);
        Task<bool> UpdateSectionCapacityAsync(int sectionId, int change);
        Task<List<Section>> GetAvailableSectionsAsync();
        Task<bool> CheckScheduleConflictAsync(int studentId, string day, string timeSlot);
        Task<bool> CheckCreditLimitAsync(int studentId, int additionalCredits);
    }
}

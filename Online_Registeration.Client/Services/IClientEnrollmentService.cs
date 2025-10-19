using Online_Registeration.Client.Services; // Ensure this is correct

namespace Online_Registeration.Client.Services
{
    // Mock DTOs for contract definition
    public class EnrollmentResultDto { public bool IsSuccess { get; set; } public string Message { get; set; } public int NewCredits { get; set; } }

    public interface IClientEnrollmentService
    {
        // هذه هي الدالة التي سيستخدمها Registration.razor
        Task<EnrollmentResultDto> RegisterAsync(int studentId, int sectionId);

        // يمكن إضافة المزيد من الدوال لاحقاً
        // Task<List<EnrollmentViewModel>> GetCurrentEnrollmentsAsync(int studentId);
    }
}

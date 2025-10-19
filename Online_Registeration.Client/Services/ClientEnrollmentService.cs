using System.Net.Http.Json;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Client.Services
{

    public class ClientEnrollmentService : IClientEnrollmentService
    {
        private readonly HttpClient _httpClient;

        public ClientEnrollmentService(HttpClient httpClient) 
        {
            _httpClient = httpClient;
        }

        public async Task<EnrollmentResultDto> RegisterAsync(int studentId, int sectionId)
        {
            // --- PROFESSIONAL LOGIC: HTTP CALL TO SERVER API ---
            var request = new RegistrationRequestDto { StudentId = studentId, SectionId = sectionId };

            try
            {
                // Calls Server/Controllers/EnrollmentController, which delegates to Server/Services/EnrollmentService
                // var response = await _httpClient.PostAsJsonAsync("api/enrollment/register", request);

                // --- MOCK RESPONSE ---
                await Task.Delay(500);

                // Mocking success
                return new EnrollmentResultDto { IsSuccess = true, Message = "تم التسجيل بنجاح.", NewCredits = 7 };
            }
            catch (Exception)
            {
                return new EnrollmentResultDto { IsSuccess = false, Message = "فشل في تسجيل المقرر (خطأ في الاتصال)." };
            }
        }

        // Add Drop and GetAllEnrollments methods here
    }
}

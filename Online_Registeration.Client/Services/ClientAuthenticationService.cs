using System.Net.Http.Json;
using Online_Registeration.Shared.DTOs;

namespace Online_Registeration.Client.Services
{
    // Using shared DTOs

    public class ClientAuthenticationService : IClientAuthenticationService
    {
        private readonly HttpClient _httpClient;

        public ClientAuthenticationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResponseDto> LoginAsync(string regNo, string pin)
        {
            // --- PROFESSIONAL LOGIC: HTTP CALL TO SERVER API ---
            var loginModel = new LoginModel { RegistrationNumber = regNo, PIN = pin };

            try
            {
                // This call should be adjusted based on your actual API endpoint URL
                // var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginModel);

                // --- MOCK RESPONSE FOR FRONTEND TESTING ---
                await Task.Delay(500);
                
                // Specific student IDs for testing - Updated with actual database registration numbers
                var validStudents = new Dictionary<string, string>
                {
                    // Active Students (Faculty of Engineering - 5 years)
                    { "2500123", "1234" }, // Demo Student - Semester 1
                    { "2100124", "1234" }, // Ahmed Mohamed Al-Attar - Semester 9
                    { "2200125", "1234" }, // Sara Hassan Mohamed - Semester 7
                    { "2300126", "1234" }, // Omar Ali Ibrahim - Semester 5
                    { "2400127", "1234" }, // Fatima Ahmed Salem - Semester 3
                    
                    // Active Students (College of Computing & Information Technology - 4 years)
                    { "2100128", "1234" }, // Youssef Mahmoud Hassan - Semester 9
                    { "2200129", "1234" }, // Mariam Khaled Ali - Semester 7
                    { "2500130", "1234" }, // Hassan Mohamed Farouk - Semester 1
                    
                    // Active Students (College of Business Administration - 4 years)
                    { "2300131", "1234" }, // Nour El-Din Ahmed - Semester 5
                    { "2100132", "1234" }, // Layla Mahmoud Said - Semester 9
                    
                    // Suspended Students
                    { "2200133", "1234" }, // Mohamed Ali Hassan - Semester 7
                    { "2300134", "1234" }, // Aisha Khalil Omar - Semester 5
                    
                    // Withdrawn Students
                    { "2100135", "1234" }, // Khalid Youssef Mohamed - Semester 9
                    { "2400136", "1234" }, // Hala Ahmed Salem - Semester 3
                    
                    // Graduated Students
                    { "1900137", "1234" }, // Mahmoud Hassan Ali - Graduated Spring 2025
                    { "2000138", "1234" }, // Fatima Mohamed Ibrahim - Graduated Spring 2025
                    { "1900139", "1234" }, // Youssef Khalil Said - Graduated Spring 2024
                    { "2100140", "1234" }, // Mariam Ahmed Farouk - Graduated Spring 2024
                    { "2200141", "1234" }, // Hassan Omar Mohamed - Graduated Fall 2023
                    { "1900142", "1234" }  // Nour El-Din Mahmoud - Graduated Fall 2023
                };
                
                if (validStudents.ContainsKey(regNo) && validStudents[regNo] == pin)
                {
                    return new AuthResponseDto { IsSuccess = true, Token = "MOCK_TOKEN_123" };
                }
                else
                {
                    return new AuthResponseDto { IsSuccess = false, Message = "Incorrect data. Please verify your registration number and password." };
                }
            }
            catch (Exception)
            {
                // Handle network or serialization errors
                return new AuthResponseDto { IsSuccess = false, Message = "حدث خطأ غير متوقع في الاتصال بالخادم." };
            }
        }

        // Add Logout and GetCurrentUser methods here
    }
}

using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;

// تأكد من أن هذا الـ using مطابق تمامًا للـ namespace في ملفات الخدمات
using Online_Registeration.Client.Services;

namespace Online_Registeration.Client // تأكد أن هذا هو الـ Namespace الصحيح للمشروع
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            // 1. تسجيل الخدمات (التي كانت تسبب الخطأ)
            // ربط الواجهة IClientAuthenticationService بالـ Class الفعلي ClientAuthenticationService
            builder.Services.AddScoped<IClientAuthenticationService, ClientAuthenticationService>();
            builder.Services.AddScoped<IClientEnrollmentService, ClientEnrollmentService>();


            // 2. تسجيل HttpClient
            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
            });

            await builder.Build().RunAsync();
        }
    }
}

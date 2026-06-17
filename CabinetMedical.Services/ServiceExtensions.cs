using CabinetMedical.Services.Implementations;
using CabinetMedical.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CabinetMedical.Services
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddCabinetServices(this IServiceCollection services)
        {
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IRdvService, RdvService>();
            services.AddScoped<IConsultationService, ConsultationService>();
            services.AddScoped<IOrdonnanceService, OrdonnanceService>();
            services.AddScoped<ICertificatService, CertificatService>();
            services.AddScoped<IApciService, ApciService>();
            services.AddScoped<IAssuranceService, AssuranceService>();
            return services;
        }
    }
}
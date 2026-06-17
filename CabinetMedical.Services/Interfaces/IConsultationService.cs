using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IConsultationService
    {
        Task<IEnumerable<Consultation>> GetAllAsync();
        Task<Consultation?> GetByIdAsync(int id);
        Task<IEnumerable<Consultation>> SearchAsync(string query);
        Task<Consultation> CreateAsync(Consultation consultation);
        Task<bool> UpdateAsync(Consultation consultation);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
    }
}

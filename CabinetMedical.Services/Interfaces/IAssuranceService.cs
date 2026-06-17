using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IAssuranceService
    {
        Task<IEnumerable<Assurance>> GetAllAsync();
        Task<Assurance?> GetByIdAsync(int id);
        Task<IEnumerable<Assurance>> SearchAsync(string query);
        Task<Assurance> CreateAsync(Assurance assurance);
        Task<bool> UpdateAsync(Assurance assurance);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
    }
}
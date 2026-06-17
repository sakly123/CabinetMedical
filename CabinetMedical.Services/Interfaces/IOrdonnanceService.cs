using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IOrdonnanceService
    {
        Task<IEnumerable<Ordonnance>> GetAllAsync();
        Task<Ordonnance?> GetByIdAsync(int id);
        Task<IEnumerable<Ordonnance>> SearchAsync(string query);
        Task<Ordonnance> CreateAsync(Ordonnance ordonnance);
        Task<bool> UpdateAsync(Ordonnance ordonnance);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
    }
}

using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IApciService
    {
        Task<IEnumerable<APCI>> GetAllAsync();
        Task<APCI?> GetByIdAsync(int id);
        Task<IEnumerable<APCI>> SearchAsync(string query);
        Task<APCI> CreateAsync(APCI apci);
        Task<bool> UpdateAsync(APCI apci);
        Task<bool> DeleteAsync(int id);
    }
}
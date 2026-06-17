using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IRdvService
    {
        Task<IEnumerable<RDV>> GetAllAsync();
        Task<RDV?> GetByIdAsync(int id);
        Task<IEnumerable<RDV>> GetByPatientAsync(int numPat);
        Task<IEnumerable<RDV>> GetByDateAsync(DateTime date);
        Task<IEnumerable<RDV>> SearchAsync(string query);
        Task<RDV> CreateAsync(RDV rdv);
        Task<bool> UpdateAsync(RDV rdv);
        Task<bool> DeleteAsync(int id);
        Task<int> CountTodayAsync();
        Task<int> CountAsync();
    }
}
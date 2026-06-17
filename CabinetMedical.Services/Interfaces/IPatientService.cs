using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient?> GetByIdAsync(int id);
        Task<IEnumerable<Patient>> SearchAsync(string query);
        Task<Patient> CreateAsync(Patient patient);
        Task<bool> UpdateAsync(Patient patient);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
        Task<int> CountBySexeAsync(string sexe);
    }
}
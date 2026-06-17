using CabinetMedical.Core.Models;

namespace CabinetMedical.Services.Interfaces
{
    public interface ICertificatService
    {
        Task<IEnumerable<Certificat>> GetAllAsync();
        Task<Certificat?> GetByIdAsync(int id);
        Task<IEnumerable<Certificat>> SearchAsync(string query);
        Task<Certificat> CreateAsync(Certificat certificat);
        Task<bool> UpdateAsync(Certificat certificat);
        Task<bool> DeleteAsync(int id);
        Task<int> CountAsync();
    }
}
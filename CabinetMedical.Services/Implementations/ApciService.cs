using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Services.Implementations
{
    public class ApciService : IApciService
    {
        private readonly AppDbContext _context;

        public ApciService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<APCI>> GetAllAsync()
            => await _context.APCIs
                .OrderBy(a => a.NomDoct)
                .ToListAsync();

        public async Task<APCI?> GetByIdAsync(int id)
            => await _context.APCIs
                // ✅ CORRIGÉ : .Patients → supprimé (pas de collection)
                .FirstOrDefaultAsync(a => a.NumApci == id);

        public async Task<IEnumerable<APCI>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.APCIs
                .Where(a => a.NomDoct.ToLower().Contains(q) ||
                            a.SpcDoct.ToLower().Contains(q))
                .ToListAsync();
        }

        public async Task<APCI> CreateAsync(APCI apci)
        {
            _context.APCIs.Add(apci);
            await _context.SaveChangesAsync();
            return apci;
        }

        public async Task<bool> UpdateAsync(APCI apci)
        {
            var existing = await _context.APCIs.FindAsync(apci.NumApci);
            if (existing is null) return false;

            existing.NomDoct = apci.NomDoct;
            existing.SpcDoct = apci.SpcDoct;
            existing.TelCab = apci.TelCab;
            existing.DescpApci = apci.DescpApci;
            existing.CodApci = apci.CodApci;
            existing.NumMat = apci.NumMat;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var apci = await _context.APCIs.FindAsync(id);
            if (apci is null) return false;

            _context.APCIs.Remove(apci);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
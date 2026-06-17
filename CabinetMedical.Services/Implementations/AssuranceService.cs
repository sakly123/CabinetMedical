using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Services.Implementations
{
    public class AssuranceService : IAssuranceService
    {
        private readonly AppDbContext _context;

        public AssuranceService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Assurance>> GetAllAsync()
            => await _context.Assurances
                .Include(a => a.Patient)
                .OrderBy(a => a.TypeCans)
                .ToListAsync();

        public async Task<Assurance?> GetByIdAsync(int id)
            => await _context.Assurances
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.NumMatPat == id);

        public async Task<IEnumerable<Assurance>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.Assurances
                .Include(a => a.Patient)
                .Where(a => a.TypeCans.ToLower().Contains(q) ||
                            a.Patient!.NomPat.ToLower().Contains(q))
                .ToListAsync();
        }

        public async Task<Assurance> CreateAsync(Assurance assurance)
        {
            _context.Assurances.Add(assurance);
            await _context.SaveChangesAsync();
            return assurance;
        }

        public async Task<bool> UpdateAsync(Assurance assurance)
        {
            var existing = await _context.Assurances.FindAsync(assurance.NumMatPat);
            if (existing is null) return false;
            existing.TypeCans = assurance.TypeCans;
            existing.DateValCans = assurance.DateValCans;
            existing.NumPat = assurance.NumPat;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ass = await _context.Assurances.FindAsync(id);
            if (ass is null) return false;
            _context.Assurances.Remove(ass);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountAsync()
            => await _context.Assurances.CountAsync();
    }
}
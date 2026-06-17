using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Services.Implementations
{
    public class OrdonnanceService : IOrdonnanceService
    {
        private readonly AppDbContext _context;

        public OrdonnanceService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Ordonnance>> GetAllAsync()
            => await _context.Ordonnances
                .Include(o => o.Consultation).ThenInclude(c => c!.Patient)
                .OrderByDescending(o => o.DateOrdnn)
                .ToListAsync();

        public async Task<Ordonnance?> GetByIdAsync(int id)
            => await _context.Ordonnances
                .Include(o => o.Consultation).ThenInclude(c => c!.Patient)
                .FirstOrDefaultAsync(o => o.NumOrdnn == id);

        public async Task<IEnumerable<Ordonnance>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.Ordonnances
                .Include(o => o.Consultation).ThenInclude(c => c!.Patient)
                .Where(o => o.NomMedc.ToLower().Contains(q) ||
                            o.Consultation!.Patient!.NomPat.ToLower().Contains(q))
                .ToListAsync();
        }

        public async Task<Ordonnance> CreateAsync(Ordonnance ordonnance)
        {
            _context.Ordonnances.Add(ordonnance);
            await _context.SaveChangesAsync();
            return ordonnance;
        }

        public async Task<bool> UpdateAsync(Ordonnance ordonnance)
        {
            var existing = await _context.Ordonnances.FindAsync(ordonnance.NumOrdnn);
            if (existing is null) return false;
            existing.DateOrdnn = ordonnance.DateOrdnn;
            existing.NomMedc = ordonnance.NomMedc;
            existing.FormMedc = ordonnance.FormMedc;
            existing.NumCons = ordonnance.NumCons;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ord = await _context.Ordonnances.FindAsync(id);
            if (ord is null) return false;
            _context.Ordonnances.Remove(ord);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountAsync()
            => await _context.Ordonnances.CountAsync();
    }
}
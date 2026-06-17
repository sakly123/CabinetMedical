using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CabinetMedical.Services.Implementations
{
    public class RdvService : IRdvService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RdvService> _logger;

        public RdvService(AppDbContext context, ILogger<RdvService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<RDV>> GetAllAsync()
            => await _context.RDVs
                .Include(r => r.Patient)
                .OrderByDescending(r => r.DateRdv)
                .ThenBy(r => r.HeurRdv)
                .ToListAsync();

        public async Task<RDV?> GetByIdAsync(int id)
            => await _context.RDVs
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.NumRdv == id);

        public async Task<IEnumerable<RDV>> GetByPatientAsync(int numPat)
            => await _context.RDVs
                .Include(r => r.Patient)
                .Where(r => r.NumPat == numPat)
                .OrderByDescending(r => r.DateRdv)
                .ToListAsync();

        public async Task<IEnumerable<RDV>> GetByDateAsync(DateTime date)
        {
            var all = await _context.RDVs.Include(r => r.Patient).ToListAsync();
            return all.Where(r => r.DateRdv.Date == date.Date).OrderBy(r => r.HeurRdv);
        }

        public async Task<IEnumerable<RDV>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.RDVs
                .Include(r => r.Patient)
                .Where(r => r.Patient!.NomPat.ToLower().Contains(q) ||
                            r.Patient!.PrenPat.ToLower().Contains(q) ||
                            r.ValRdv.ToLower().Contains(q))
                .OrderByDescending(r => r.DateRdv)
                .ToListAsync();
        }

        public async Task<RDV> CreateAsync(RDV rdv)
        {
            _context.RDVs.Add(rdv);
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ RDV créé : {Id}", rdv.NumRdv);
            return rdv;
        }

        public async Task<bool> UpdateAsync(RDV rdv)
        {
            var existing = await _context.RDVs.FindAsync(rdv.NumRdv);
            if (existing is null) return false;
            existing.DateRdv = rdv.DateRdv;
            existing.HeurRdv = rdv.HeurRdv;
            existing.ValRdv = rdv.ValRdv;
            existing.NumPat = rdv.NumPat;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var rdv = await _context.RDVs.FindAsync(id);
            if (rdv is null) return false;
            _context.RDVs.Remove(rdv);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountTodayAsync()
        {
            var all = await _context.RDVs.ToListAsync();
            return all.Count(r => r.DateRdv.Date == DateTime.Today);
        }

        public async Task<int> CountAsync()
            => await _context.RDVs.CountAsync();
    }
}
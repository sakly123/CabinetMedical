using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CabinetMedical.Services.Implementations
{
    public class ConsultationService : IConsultationService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ConsultationService> _logger;

        public ConsultationService(AppDbContext context, ILogger<ConsultationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Consultation>> GetAllAsync()
            => await _context.Consultations
                .Include(c => c.Patient)
                .Include(c => c.Ordonnance)
                .OrderByDescending(c => c.DateCons)
                .ToListAsync();

        public async Task<Consultation?> GetByIdAsync(int id)
            => await _context.Consultations
                .Include(c => c.Patient)
                .Include(c => c.Ordonnance)
                .FirstOrDefaultAsync(c => c.NumCons == id);

        public async Task<IEnumerable<Consultation>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.Consultations
                .Include(c => c.Patient)
                .Where(c => c.Patient!.NomPat.ToLower().Contains(q) ||
                            c.Patient!.PrenPat.ToLower().Contains(q) ||
                            c.DaigCons.ToLower().Contains(q))
                .OrderByDescending(c => c.DateCons)
                .ToListAsync();
        }

        public async Task<Consultation> CreateAsync(Consultation consultation)
        {
            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Consultation créée : {Id}", consultation.NumCons);
            return consultation;
        }

        public async Task<bool> UpdateAsync(Consultation consultation)
        {
            var existing = await _context.Consultations.FindAsync(consultation.NumCons);
            if (existing is null) return false;
            existing.DateCons = consultation.DateCons;
            existing.DaigCons = consultation.DaigCons;
            existing.NumPat = consultation.NumPat;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cons = await _context.Consultations.FindAsync(id);
            if (cons is null) return false;
            _context.Consultations.Remove(cons);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountAsync()
            => await _context.Consultations.CountAsync();
    }
}
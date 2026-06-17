using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CabinetMedical.Services.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PatientService> _logger;

        public PatientService(AppDbContext context, ILogger<PatientService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
            => await _context.Patients.OrderBy(p => p.NomPat).ToListAsync();

        public async Task<Patient?> GetByIdAsync(int id)
            => await _context.Patients
                .Include(p => p.RDVs)
                .Include(p => p.Consultation)
                .Include(p => p.Assurance)
                .Include(p => p.Certificat)
                .FirstOrDefaultAsync(p => p.NumPat == id);

        public async Task<IEnumerable<Patient>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.Patients
                .Where(p => p.NomPat.ToLower().Contains(q) ||
                            p.PrenPat.ToLower().Contains(q) ||
                            p.NumTel.Contains(q))
                .OrderBy(p => p.NomPat)
                .ToListAsync();
        }

        public async Task<Patient> CreateAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            _logger.LogInformation("✅ Patient créé : {Id} - {Nom}", patient.NumPat, patient.NomPat);
            return patient;
        }

        public async Task<bool> UpdateAsync(Patient patient)
        {
            var existing = await _context.Patients.FindAsync(patient.NumPat);
            if (existing is null) return false;
            existing.NomPat = patient.NomPat;
            existing.PrenPat = patient.PrenPat;
            existing.DateNaissancePat = patient.DateNaissancePat;
            existing.SexPat = patient.SexPat;
            existing.NumTel = patient.NumTel;
            existing.AddrPat = patient.AddrPat;
            existing.CodeApci = patient.CodeApci;
            await _context.SaveChangesAsync();
            _logger.LogInformation(" Patient modifié : {Id}", patient.NumPat);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient is null) return false;
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            _logger.LogInformation(" Patient supprimé : {Id}", id);
            return true;
        }

        public async Task<int> CountAsync()
            => await _context.Patients.CountAsync();

        public async Task<int> CountBySexeAsync(string sexe)
            => await _context.Patients.CountAsync(p => p.SexPat == sexe);
    }
}

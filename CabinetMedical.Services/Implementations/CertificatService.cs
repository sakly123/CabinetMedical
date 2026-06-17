using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Services.Implementations
{
    public class CertificatService : ICertificatService
    {
        private readonly AppDbContext _context;

        public CertificatService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Certificat>> GetAllAsync()
            => await _context.Certificats
                .Include(c => c.Patient)
                .OrderByDescending(c => c.DateCart)
                .ToListAsync();

        public async Task<Certificat?> GetByIdAsync(int id)
            => await _context.Certificats
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(c => c.NumCart == id);

        public async Task<IEnumerable<Certificat>> SearchAsync(string query)
        {
            var q = query.ToLower();
            return await _context.Certificats
                .Include(c => c.Patient)
                .Where(c => c.Patient!.NomPat.ToLower().Contains(q) ||
                            c.ComCart.ToLower().Contains(q))
                .ToListAsync();
        }

        public async Task<Certificat> CreateAsync(Certificat certificat)
        {
            _context.Certificats.Add(certificat);
            await _context.SaveChangesAsync();
            return certificat;
        }

        public async Task<bool> UpdateAsync(Certificat certificat)
        {
            var existing = await _context.Certificats.FindAsync(certificat.NumCart);
            if (existing is null) return false;
            existing.DateCart = certificat.DateCart;
            existing.ComCart = certificat.ComCart;
            existing.NomJour = certificat.NomJour;
            existing.NumPat = certificat.NumPat;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cert = await _context.Certificats.FindAsync(id);
            if (cert is null) return false;
            _context.Certificats.Remove(cert);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountAsync()
            => await _context.Certificats.CountAsync();
    }
}
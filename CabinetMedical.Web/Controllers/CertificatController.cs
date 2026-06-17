using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace CabinetMedical.Web.Controllers
{
    [Authorize(Roles = "Admin")] // ❌ Secrétaire n'a pas accès
    public class CertificatController : Controller
    {
        private readonly AppDbContext _context;
        public CertificatController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search)
        {
            var certs = _context.Certificats
                .Include(c => c.Patient)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                certs = certs.Where(c =>
                    c.Patient!.NomPat.Contains(search) ||
                    c.ComCart.Contains(search));

            ViewBag.Search = search;
            return View(await certs.OrderByDescending(c => c.DateCart).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var cert = await _context.Certificats
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(c => c.NumCart == id);
            if (cert == null) return NotFound();
            return View(cert);
        }

        public async Task<IActionResult> Create(int? numPat)
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", numPat);
            return View(new Certificat { DateCart = DateTime.Today, NumPat = numPat ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Certificat certificat)
        {
            if (ModelState.IsValid)
            {
                _context.Certificats.Add(certificat);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Certificat créé !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", certificat.NumPat);
            return View(certificat);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cert = await _context.Certificats.FindAsync(id);
            if (cert == null) return NotFound();
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", cert.NumPat);
            return View(cert);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Certificat certificat)
        {
            if (ModelState.IsValid)
            {
                _context.Certificats.Update(certificat);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Certificat modifié !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", certificat.NumPat);
            return View(certificat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cert = await _context.Certificats.FindAsync(id);
            if (cert == null) return NotFound();
            _context.Certificats.Remove(cert);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Certificat supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
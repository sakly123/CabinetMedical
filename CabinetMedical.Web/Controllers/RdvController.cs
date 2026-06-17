using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Web.Controllers
{
    [Authorize] // Admin + Secrétaire
    public class RdvController : Controller
    {
        private readonly AppDbContext _context;
        public RdvController(AppDbContext context) => _context = context;

        // ✅ Admin + Secrétaire : voir + rechercher les RDV
        public async Task<IActionResult> Index(string search, DateTime? date)
        {
            var rdvs = _context.RDVs
                .Include(r => r.Patient)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                rdvs = rdvs.Where(r =>
                    r.Patient!.NomPat.Contains(search) ||
                    r.Patient!.PrenPat.Contains(search) ||
                    r.ValRdv.Contains(search));

            if (date.HasValue)
                rdvs = rdvs.Where(r => r.DateRdv.Date == date.Value.Date);

            ViewBag.Search = search;
            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            return View(await rdvs.OrderBy(r => r.DateRdv).ThenBy(r => r.HeurRdv).ToListAsync());
        }

        // ✅ Admin + Secrétaire : voir détails
        public async Task<IActionResult> Details(int id)
        {
            var rdv = await _context.RDVs
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.NumRdv == id);
            if (rdv == null) return NotFound();
            return View(rdv);
        }

        // ✅ Admin seulement : créer un RDV
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RDV rdv)
        {
            if (ModelState.IsValid)
            {
                _context.RDVs.Add(rdv);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Rendez-vous ajouté avec succès !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat");
            return View(rdv);
        }

        // ✅ Admin seulement : modifier un RDV
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var rdv = await _context.RDVs.FindAsync(id);
            if (rdv == null) return NotFound();
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", rdv.NumPat);
            return View(rdv);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RDV rdv)
        {
            if (ModelState.IsValid)
            {
                _context.RDVs.Update(rdv);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Rendez-vous modifié !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", rdv.NumPat);
            return View(rdv);
        }

        // ✅ Admin seulement : supprimer un RDV
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var rdv = await _context.RDVs.FindAsync(id);
            if (rdv == null) return NotFound();
            _context.RDVs.Remove(rdv);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rendez-vous supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}

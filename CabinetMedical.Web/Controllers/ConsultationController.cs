using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace CabinetMedical.Web.Controllers
{
    [Authorize(Roles = "Admin")] //  Secrétaire n'a pas accès
    public class ConsultationController : Controller
    {
        private readonly AppDbContext _context;
        public ConsultationController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search)
        {
            var cons = _context.Consultations
                .Include(c => c.Patient)
                .Include(c => c.Ordonnance)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                cons = cons.Where(c =>
                    c.Patient!.NomPat.Contains(search) ||
                    c.Patient!.PrenPat.Contains(search) ||
                    c.DaigCons.Contains(search));

            ViewBag.Search = search;
            return View(await cons.OrderByDescending(c => c.DateCons).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var cons = await _context.Consultations
                .Include(c => c.Patient)
                .Include(c => c.Ordonnance)
                .FirstOrDefaultAsync(c => c.NumCons == id);
            if (cons == null) return NotFound();
            return View(cons);
        }

        public async Task<IActionResult> Create(int? numPat)
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", numPat);
            return View(new Consultation { DateCons = DateTime.Today, NumPat = numPat ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Consultation consultation)
        {
            if (ModelState.IsValid)
            {
                _context.Consultations.Add(consultation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Consultation ajoutée !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", consultation.NumPat);
            return View(consultation);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cons = await _context.Consultations.FindAsync(id);
            if (cons == null) return NotFound();
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", cons.NumPat);
            return View(cons);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Consultation consultation)
        {
            if (ModelState.IsValid)
            {
                _context.Consultations.Update(consultation);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Consultation modifiée !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", consultation.NumPat);
            return View(consultation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var cons = await _context.Consultations.FindAsync(id);
            if (cons == null) return NotFound();
            _context.Consultations.Remove(cons);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Consultation supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}

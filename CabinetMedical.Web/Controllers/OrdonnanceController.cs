using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace CabinetMedical.Web.Controllers
{
    [Authorize(Roles = "Admin")] // ❌ Secrétaire n'a pas accès
    public class OrdonnanceController : Controller
    {
        private readonly AppDbContext _context;
        public OrdonnanceController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search)
        {
            var ordonnances = _context.Ordonnances
                .Include(o => o.Consultation)
                    .ThenInclude(c => c!.Patient)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                ordonnances = ordonnances.Where(o =>
                    o.NomMedc.Contains(search) ||
                    o.Consultation!.Patient!.NomPat.Contains(search));

            ViewBag.Search = search;
            return View(await ordonnances.OrderByDescending(o => o.DateOrdnn).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var ord = await _context.Ordonnances
                .Include(o => o.Consultation)
                    .ThenInclude(c => c!.Patient)
                .FirstOrDefaultAsync(o => o.NumOrdnn == id);
            if (ord == null) return NotFound();
            return View(ord);
        }

        public async Task<IActionResult> Create(int? numCons)
        {
            ViewBag.Consultations = new SelectList(
                await _context.Consultations
                    .Include(c => c.Patient)
                    .Select(c => new { c.NumCons, Label = c.Patient!.NomPat + " – " + c.DateCons.ToString("dd/MM/yyyy") })
                    .ToListAsync(),
                "NumCons", "Label", numCons);
            return View(new Ordonnance { DateOrdnn = DateTime.Today, NumCons = numCons ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ordonnance ordonnance)
        {
            if (ModelState.IsValid)
            {
                _context.Ordonnances.Add(ordonnance);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ordonnance créée !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Consultations = new SelectList(
                await _context.Consultations.ToListAsync(), "NumCons", "NumCons");
            return View(ordonnance);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ord = await _context.Ordonnances.FindAsync(id);
            if (ord == null) return NotFound();
            ViewBag.Consultations = new SelectList(
                await _context.Consultations
                    .Include(c => c.Patient)
                    .Select(c => new { c.NumCons, Label = c.Patient!.NomPat + " – " + c.DateCons.ToString("dd/MM/yyyy") })
                    .ToListAsync(),
                "NumCons", "Label", ord.NumCons);
            return View(ord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Ordonnance ordonnance)
        {
            if (ModelState.IsValid)
            {
                _context.Ordonnances.Update(ordonnance);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ordonnance modifiée !";
                return RedirectToAction(nameof(Index));
            }
            return View(ordonnance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ord = await _context.Ordonnances.FindAsync(id);
            if (ord == null) return NotFound();
            _context.Ordonnances.Remove(ord);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ordonnance supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}
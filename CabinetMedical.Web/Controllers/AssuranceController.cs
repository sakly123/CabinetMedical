using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace CabinetMedical.Web.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class AssuranceController : Controller
    {
        private readonly AppDbContext _context;
        public AssuranceController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search)
        {
            var assurances = _context.Assurances
                .Include(a => a.Patient)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                assurances = assurances.Where(a =>
                    a.TypeCans.Contains(search) ||
                    a.Patient!.NomPat.Contains(search));

            ViewBag.Search = search;
            return View(await assurances.OrderBy(a => a.TypeCans).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var ass = await _context.Assurances
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.NumMatPat == id);
            if (ass == null) return NotFound();
            return View(ass);
        }

        public async Task<IActionResult> Create(int? numPat)
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", numPat);
            return View(new Assurance { DateValCans = DateTime.Today, NumPat = numPat ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Assurance assurance)
        {
            if (ModelState.IsValid)
            {
                _context.Assurances.Add(assurance);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Assurance ajoutée !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", assurance.NumPat);
            return View(assurance);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ass = await _context.Assurances.FindAsync(id);
            if (ass == null) return NotFound();
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", ass.NumPat);
            return View(ass);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Assurance assurance)
        {
            if (ModelState.IsValid)
            {
                _context.Assurances.Update(assurance);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Assurance modifiée !";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.NomPat).ToListAsync(),
                "NumPat", "NomPat", assurance.NumPat);
            return View(assurance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ass = await _context.Assurances.FindAsync(id);
            if (ass == null) return NotFound();
            _context.Assurances.Remove(ass);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Assurance supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}



using CabinetMedical.Core.Models;
using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CabinetMedical.Web.Controllers
{
    [Authorize(Roles = "Admin")] // Secrétaire n'a pas accès
    public class ApciController : Controller
    {
        private readonly AppDbContext _context;
        public ApciController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index(string search)
        {
            var apcis = _context.APCIs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                apcis = apcis.Where(a =>
                    a.NomDoct.Contains(search) ||
                    a.SpcDoct.Contains(search) ||
                    a.DescpApci.Contains(search));

            ViewBag.Search = search;
            return View(await apcis.OrderBy(a => a.NomDoct).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var apci = await _context.APCIs
                .Include(a => a.Patients)
                .FirstOrDefaultAsync(a => a.NumApci == id);
            if (apci == null) return NotFound();
            return View(apci);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(APCI apci)
        {
            if (ModelState.IsValid)
            {
                _context.APCIs.Add(apci);
                await _context.SaveChangesAsync();
                TempData["Success"] = "APCI ajoutée !";
                return RedirectToAction(nameof(Index));
            }
            return View(apci);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var apci = await _context.APCIs.FindAsync(id);
            if (apci == null) return NotFound();
            return View(apci);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(APCI apci)
        {
            if (ModelState.IsValid)
            {
                _context.APCIs.Update(apci);
                await _context.SaveChangesAsync();
                TempData["Success"] = "APCI modifiée !";
                return RedirectToAction(nameof(Index));
            }
            return View(apci);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var apci = await _context.APCIs.FindAsync(id);
            if (apci == null) return NotFound();
            _context.APCIs.Remove(apci);
            await _context.SaveChangesAsync();
            TempData["Success"] = "APCI supprimée.";
            return RedirectToAction(nameof(Index));
        }
    }
}

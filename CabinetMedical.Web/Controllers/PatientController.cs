using CabinetMedical.Infrastructure.Data;
using CabinetMedical.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CabinetMedical.Web.Controllers
{
    [Authorize] // Admin + Secrétaire
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;
        public PatientController(AppDbContext context) => _context = context;

        // Admin + Secrétaire : voir + rechercher
        public async Task<IActionResult> Index(string search)
        {
            var patients = _context.Patients.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                patients = patients.Where(p =>
                    p.NomPat.Contains(search) ||
                    p.PrenPat.Contains(search));
            ViewBag.Search = search;
            return View(await patients.ToListAsync());
        }

        // Admin + Secrétaire : voir détails
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.RDVs)
                .Include(p => p.Consultation)
                .Include(p => p.Assurance)
                .FirstOrDefaultAsync(p => p.NumPat == id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        // Admin seulement : créer un patient
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Patient ajouté avec succès !";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // Admin seulement : modifier un patient
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Update(patient);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Patient modifié avec succès !";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        //  Admin seulement : supprimer un patient
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Patient supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}
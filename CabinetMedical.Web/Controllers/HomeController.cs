using CabinetMedical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedical.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalPatients = _context.Patients.Count();
            ViewBag.TotalRDV = _context.RDVs.Count();
            ViewBag.TotalConsultations = _context.Consultations.Count();
            ViewBag.TotalOrdonnances = _context.Ordonnances.Count();
            return View();
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenTorresLisseth.Models;

namespace ExamenTorresLisseth.Controllers
{
    [Authorize]
    public class CitiesController : Controller
    {
        private readonly WorldContext _context;

        public CitiesController(WorldContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cities = await _context.Cities
                .Where(c => c.Estado == "Activo")  
                .Include(c => c.Country)
                .OrderBy(c => c.ID)              
                .ToListAsync();
            return View(cities);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var city = await _context.Cities
                .Include(c => c.Country)
                .FirstOrDefaultAsync(m => m.ID == id && m.Estado == "Activo"); 

            if (city == null)
            {
                return NotFound();
            }

            return View(city);
        }

        public IActionResult Create()
        {
            ViewBag.Countries = _context.Countries.OrderBy(c => c.Name).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,CountryCode,District,Population")] City city)
        {
            if (ModelState.IsValid)
            {
                city.Estado = "Activo";
                _context.Add(city);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Ciudad {city.Name} creada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Countries = _context.Countries.OrderBy(c => c.Name).ToList();
            return View(city);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var city = await _context.Cities.FindAsync(id);
            if (city == null)
            {
                return NotFound();
            }
            ViewBag.Countries = _context.Countries.OrderBy(c => c.Name).ToList();
            return View(city);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name,CountryCode,District,Population,Estado")] City city)
        {
            if (id != city.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(city);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Ciudad {city.Name} actualizada exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CityExists(city.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Countries = _context.Countries.OrderBy(c => c.Name).ToList();
            return View(city);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var city = await _context.Cities
                .Include(c => c.Country)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (city == null)
            {
                return NotFound();
            }

            return View(city);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city != null)
            {
                city.Estado = "Inactivo"; 
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Ciudad {city.Name} desactivada correctamente";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CityExists(int id)
        {
            return _context.Cities.Any(e => e.ID == id);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenTorresLisseth.Models;
using Microsoft.AspNetCore.Authorization;

namespace ExamenTorresLisseth.Controllers
{
    [Authorize]
    public class CountriesController : Controller
    {
        private readonly WorldContext _context;

        public CountriesController(WorldContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var countries = await _context.Countries
                .Where(c => c.Estado == "Activo")
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(countries);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(m => m.Code == id && m.Estado == "Activo");

            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,Continent,Region,SurfaceArea,IndepYear,Population,LifeExpectancy,GNP,GNPOld,LocalName,GovernmentForm,HeadOfState,Capital,Code2,Estado")] Country country)
        {
            if (ModelState.IsValid)
            {
                country.Estado = "Activo";
                _context.Add(country);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"País {country.Name} creado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(c => c.Code == id && c.Estado == "Activo");

            if (country == null)
            {
                return NotFound();
            }
            return View(country);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? id, [Bind("Code,Name,Continent,Region,SurfaceArea,IndepYear,Population,LifeExpectancy,GNP,GNPOld,LocalName,GovernmentForm,HeadOfState,Capital,Code2,Estado")] Country country)
        {
            if (id != country.Code)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(country);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"País {country.Name} actualizado exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CountryExists(country.Code))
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
            return View(country);
        }
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var country = await _context.Countries
                .FirstOrDefaultAsync(m => m.Code == id && m.Estado == "Activo");

            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string? id)
        {
            var country = await _context.Countries.FindAsync(id);
            if (country != null)
            {
                country.Estado = "Inactivo";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"País {country.Name} eliminado correctamente";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CountryExists(string? id)
        {
            return _context.Countries.Any(e => e.Code == id);
        }
    }
}
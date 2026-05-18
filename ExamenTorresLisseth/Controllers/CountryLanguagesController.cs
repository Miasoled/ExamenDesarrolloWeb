using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenTorresLisseth.Models;

namespace ExamenTorresLisseth.Controllers
{
    [Authorize]
    public class CountryLanguagesController : Controller
    {
        private readonly WorldContext _context;

        public CountryLanguagesController(WorldContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var languages = await _context.CountryLanguages
                .Where(l => l.Estado == "Activo")
                .Include(l => l.Country)
                .OrderBy(l => l.CountryCode)
                .ThenBy(l => l.Language)
                .ToListAsync();
            return View(languages);
        }

        public async Task<IActionResult> Details(string countryCode, string language)
        {
            if (countryCode == null || language == null)
            {
                return NotFound();
            }

            var countryLanguage = await _context.CountryLanguages
                .Include(l => l.Country)
                .FirstOrDefaultAsync(m => m.CountryCode == countryCode && m.Language == language && m.Estado == "Activo");

            if (countryLanguage == null)
            {
                return NotFound();
            }

            return View(countryLanguage);
        }

        public IActionResult Create()
        {
            ViewBag.Countries = _context.Countries
                .Where(c => c.Estado == "Activo")
                .OrderBy(c => c.Name)
                .ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CountryCode,Language,IsOfficial,Percentage")] CountryLanguage countryLanguage)
        {
            if (ModelState.IsValid)
            {
                var existing = await _context.CountryLanguages
                    .FirstOrDefaultAsync(l => l.CountryCode == countryLanguage.CountryCode && l.Language == countryLanguage.Language);

                if (existing != null)
                {
                    if (existing.Estado == "Inactivo")
                    {
                        existing.Estado = "Activo";
                        existing.IsOfficial = countryLanguage.IsOfficial;
                        existing.Percentage = countryLanguage.Percentage;
                        await _context.SaveChangesAsync();
                        TempData["Success"] = $"Idioma {countryLanguage.Language} reactivado exitosamente";
                    }
                    else
                    {
                        TempData["Error"] = $"El idioma {countryLanguage.Language} ya existe para este país";
                        ViewBag.Countries = _context.Countries.Where(c => c.Estado == "Activo").OrderBy(c => c.Name).ToList();
                        return View(countryLanguage);
                    }
                }
                else
                {
                    countryLanguage.Estado = "Activo";
                    _context.Add(countryLanguage);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Idioma {countryLanguage.Language} agregado exitosamente";
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Countries = _context.Countries.Where(c => c.Estado == "Activo").OrderBy(c => c.Name).ToList();
            return View(countryLanguage);
        }

        public async Task<IActionResult> Edit(string countryCode, string language)
        {
            if (countryCode == null || language == null)
            {
                return NotFound();
            }

            var countryLanguage = await _context.CountryLanguages
                .FirstOrDefaultAsync(l => l.CountryCode == countryCode && l.Language == language && l.Estado == "Activo");

            if (countryLanguage == null)
            {
                return NotFound();
            }

            ViewBag.Countries = _context.Countries
                .Where(c => c.Estado == "Activo")
                .OrderBy(c => c.Name)
                .ToList();
            return View(countryLanguage);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string countryCode, string language, [Bind("CountryCode,Language,IsOfficial,Percentage,Estado")] CountryLanguage countryLanguage)
        {
            if (countryCode != countryLanguage.CountryCode || language != countryLanguage.Language)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(countryLanguage);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Idioma {countryLanguage.Language} actualizado exitosamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CountryLanguageExists(countryLanguage.CountryCode, countryLanguage.Language))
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
            ViewBag.Countries = _context.Countries.Where(c => c.Estado == "Activo").OrderBy(c => c.Name).ToList();
            return View(countryLanguage);
        }

        public async Task<IActionResult> Delete(string countryCode, string language)
        {
            if (countryCode == null || language == null)
            {
                return NotFound();
            }

            var countryLanguage = await _context.CountryLanguages
                .Include(l => l.Country)
                .FirstOrDefaultAsync(m => m.CountryCode == countryCode && m.Language == language && m.Estado == "Activo");

            if (countryLanguage == null)
            {
                return NotFound();
            }

            return View(countryLanguage);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string countryCode, string language)
        {
            var countryLanguage = await _context.CountryLanguages
                .FirstOrDefaultAsync(l => l.CountryCode == countryCode && l.Language == language);

            if (countryLanguage != null)
            {
                countryLanguage.Estado = "Inactivo";
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Idioma {countryLanguage.Language} desactivado correctamente";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CountryLanguageExists(string countryCode, string language)
        {
            return _context.CountryLanguages.Any(e => e.CountryCode == countryCode && e.Language == language);
        }
    }
}
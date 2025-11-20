using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WOW.Data;
using WOW.Models;

namespace WOW.Controllers
{
    public class HeroesController : Controller
    {
        private readonly WowDbContext _context;

        public HeroesController(WowDbContext context)
        {
            _context = context;
        }

        // GET: Heroes
        public async Task<IActionResult> Index()
        {
            var heroes = await _context.Heroes.ToListAsync();
            ViewBag.TotalHeroes = heroes.Count;
            return View(heroes);
        }

        // GET: Heroes/Detalle/HR001
        public async Task<IActionResult> Detalle(string id)
        {
            if (id == null)
                return NotFound();

            var heroe = await _context.Heroes.FirstOrDefaultAsync(h => h.CodigoHeroe == id);
            if (heroe == null)
                return NotFound();

            // 🔹 Agregamos una lista de otros héroes destacados (excepto el actual)
            var otros = await _context.Heroes
                .Where(h => h.CodigoHeroe != id)
                .OrderByDescending(h => h.NivelPoder)
                .Take(3)
                .ToListAsync();

            ViewBag.OtrosHeroes = otros;

            return View(heroe);
        }


        // GET: Heroes/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // POST: Heroes/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Heroe heroe)
        {
            if (ModelState.IsValid)
            {
                bool existe = await _context.Heroes.AnyAsync(h => h.CodigoHeroe == heroe.CodigoHeroe);
                if (existe)
                {
                    ModelState.AddModelError("CodigoHeroe", "⚠️ Ya existe un héroe con este código en los registros de Azeroth.");
                    return View(heroe);
                }

                _context.Heroes.Add(heroe);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = $"⚔️ Héroe {heroe.Nombre} ha sido invocado exitosamente en Azeroth.";
                return RedirectToAction(nameof(Index));
            }

            return View(heroe);
        }

        // GET: Heroes/Editar/HR001
        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
                return NotFound();

            var heroe = await _context.Heroes.FindAsync(id);
            if (heroe == null)
                return NotFound();

            return View(heroe);
        }

        // POST: Heroes/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string id, Heroe heroe)
        {
            if (id != heroe.CodigoHeroe)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(heroe);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = $"🛡️ Héroe {heroe.Nombre} actualizado correctamente en los archivos de Azeroth.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Heroes.Any(e => e.CodigoHeroe == heroe.CodigoHeroe))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(heroe);
        }

        // GET: Heroes/Eliminar/HR001
        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
                return NotFound();

            var heroe = await _context.Heroes.FirstOrDefaultAsync(h => h.CodigoHeroe == id);
            if (heroe == null)
                return NotFound();

            return View(heroe);
        }

        // POST: Heroes/EliminarConfirmado
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(string id)
        {
            var heroe = await _context.Heroes.FindAsync(id);
            if (heroe != null)
            {
                _context.Heroes.Remove(heroe);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"💀 Héroe {heroe.Nombre} ha sido eliminado de los registros del Santuario.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Heroes/Buscar
        public IActionResult Buscar()
        {
            return View();
        }

        // POST: Heroes/Buscar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buscar(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                ViewBag.Mensaje = "Por favor, introduce un nombre, raza, clase o código para buscar.";
                return View();
            }

            var resultados = await _context.Heroes
                .Where(h =>
                    h.Nombre.Contains(termino) ||
                    h.Raza.Contains(termino) ||
                    h.Clase.Contains(termino) ||
                    h.CodigoHeroe.Contains(termino))
                .ToListAsync();

            ViewBag.TerminoBusqueda = termino;
            ViewBag.CantidadResultados = resultados.Count;

            return View("ResultadosBusqueda", resultados);
        }
    }
}

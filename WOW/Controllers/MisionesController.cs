// Controllers/MisionesController.cs - Integración con Héroes
using Microsoft.AspNetCore.Mvc;
using WOW.Models;

namespace WOW.Controllers
{
    public class MisionesController : Controller
    {
        private static List<Heroe> _heroes = new List<Heroe>
        {
            new Heroe { CodigoHeroe = "HR001", Nombre = "Tharion", Raza = "Elfo de la Noche", Clase = "Druida", FechaNacimiento = new DateTime(512, 3, 12) },
            new Heroe { CodigoHeroe = "HR002", Nombre = "Brakka", Raza = "Orco", Clase = "Guerrero", FechaNacimiento = new DateTime(478, 9, 5) }
        };

        private static List<Mision> _misiones = new List<Mision>
        {
            new Mision
            {
                CodigoMision = "MS001",
                Titulo = "Defender Ventormenta",
                Descripcion = "Defiende las murallas ante el ataque de la Horda.",
                Dificultad = DificultadMision.Épica,
                Estado = EstadoMision.EnCurso,
                Recompensa = "Espada de la Luz",
                CodigoHeroe = "HR001",
                FechaAsignacion = DateTime.Today.AddDays(-2),
                FechaLimite = DateTime.Today.AddDays(3)
            }
        };

        public IActionResult Index()
        {
            ViewBag.TotalMisiones = _misiones.Count;
            ViewBag.Heroes = _heroes;
            return View(_misiones);
        }

        public IActionResult Crear()
        {
            ViewBag.Heroes = _heroes;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Mision mision)
        {
            if (ModelState.IsValid)
            {
                if (_misiones.Any(m => m.CodigoMision == mision.CodigoMision))
                {
                    ModelState.AddModelError("CodigoMision", "Ya existe una misión con ese código.");
                    ViewBag.Heroes = _heroes;
                    return View(mision);
                }

                _misiones.Add(mision);
                TempData["Mensaje"] = $"Misión '{mision.Titulo}' registrada con éxito.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Heroes = _heroes;
            return View(mision);
        }

        public IActionResult Detalle(string codigoMision)
        {
            var mision = _misiones.FirstOrDefault(m => m.CodigoMision == codigoMision);
            if (mision == null) return NotFound();

            var heroe = _heroes.FirstOrDefault(h => h.CodigoHeroe == mision.CodigoHeroe);
            ViewBag.NombreHeroe = heroe?.Nombre ?? "Sin asignar";

            return View(mision);
        }

        public IActionResult Buscar() => View();

        [HttpPost]
        public IActionResult Buscar(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                ViewBag.Mensaje = "Ingrese un término de búsqueda.";
                return View();
            }

            var resultados = _misiones.Where(m =>
                m.Titulo.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                m.CodigoHeroe?.Contains(termino, StringComparison.OrdinalIgnoreCase) == true).ToList();

            ViewBag.TerminoBusqueda = termino;
            ViewBag.CantidadResultados = resultados.Count;
            ViewBag.Heroes = _heroes;
            return View("ResultadosBusqueda", resultados);
        }

        // Método auxiliar para filtrar misiones por héroe (usado en HéroesController)
        public static List<Mision> MisionesDeHeroe(string codigoHeroe)
        {
            return _misiones.Where(m => m.CodigoHeroe == codigoHeroe).ToList();
        }
    }
}

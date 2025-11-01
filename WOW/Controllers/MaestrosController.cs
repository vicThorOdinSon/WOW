// Controllers/MaestrosController.cs - Módulo de Maestros / Médicos adaptado
using Microsoft.AspNetCore.Mvc;
using WOW.Models;

namespace WOW.Controllers
{
    public class MaestrosController : Controller
    {
        // 🔮 Lista temporal de maestros (simula una base de datos)
        private static List<Maestro> _maestros = new List<Maestro>
        {
            new Maestro
            {
                CodigoMaestro = "MA001",
                Nombre = "Elandra",
                Linaje = "Luz de la Aurora",
                Correo = "elandra@templodeblancosol.com",
                CanalComunicacion = "+56 600 111 222",
                Especialidad = "Sanación y Restauración",
                NumeroSelloMagico = "LX-2341",
                Horarios = "Lunes a Viernes: 08:00 - 17:00",
                AniosExperiencia = 120
            },
            new Maestro
            {
                CodigoMaestro = "MA002",
                Nombre = "Thalgrim",
                Linaje = "Forja de Hierro",
                Correo = "thalgrim@martillofuego.com",
                CanalComunicacion = "+56 600 333 999",
                Especialidad = "Forja y Runas",
                NumeroSelloMagico = "RF-7785",
                Horarios = "Martes a Sábado: 10:00 - 19:00",
                AniosExperiencia = 180
            }
        };

        // 🏰 GET: Maestros
        public IActionResult Index()
        {
            ViewBag.TotalMaestros = _maestros.Count;
            return View(_maestros);
        }

        // ✨ GET: Maestros/Crear
        public IActionResult Crear()
        {
            return View();
        }

        // ✨ POST: Maestros/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Maestro maestro)
        {
            if (ModelState.IsValid)
            {
                if (_maestros.Any(m => m.NumeroSelloMagico == maestro.NumeroSelloMagico))
                {
                    ModelState.AddModelError("NumeroSelloMagico", "Ya existe un maestro con este sello mágico.");
                    return View(maestro);
                }

                _maestros.Add(maestro);
                TempData["Mensaje"] = $"El maestro {maestro.TituloCompleto} ha sido registrado en los Anales de Azeroth.";
                return RedirectToAction(nameof(Index));
            }

            return View(maestro);
        }

        // 📜 GET: Maestros/Detalle/MA001
        public IActionResult Detalle(string codigoMaestro)
        {
            var maestro = _maestros.FirstOrDefault(m => m.CodigoMaestro == codigoMaestro);
            if (maestro == null) return NotFound();

            return View(maestro);
        }

        // 🔎 GET: Maestros/Buscar
        public IActionResult Buscar()
        {
            return View();
        }

        // 🔎 POST: Maestros/Buscar
        [HttpPost]
        public IActionResult Buscar(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                ViewBag.Mensaje = "Ingresa el nombre, especialidad o sello mágico para buscar.";
                return View();
            }

            var resultados = _maestros
                .Where(m => m.Nombre.ToLower().Contains(termino.ToLower()) ||
                            m.Especialidad.ToLower().Contains(termino.ToLower()) ||
                            m.NumeroSelloMagico.ToLower().Contains(termino.ToLower()))
                .OrderBy(m => m.Especialidad)
                .ToList();

            ViewBag.TerminoBusqueda = termino;
            ViewBag.CantidadResultados = resultados.Count;

            return View("ResultadosBusqueda", resultados);
        }
    }
}

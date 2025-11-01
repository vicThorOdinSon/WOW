// Controllers/HomeController.cs - Versión extendida WOW
using Microsoft.AspNetCore.Mvc;
using WOW.Models;
using System.Diagnostics;

namespace WOW.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // 🌍 Portal principal
        public IActionResult Index()
        {
            _logger.LogInformation("Aventurero ingresó al portal principal de WOW");

            ViewBag.NombreReino = "Reinos de Azeroth";
            ViewBag.HeroesActivos = 256;
            ViewBag.MisionesDisponibles = 42;
            ViewBag.BatallasEnCurso = 7;

            return View();
        }

        // 📜 Historia
        public IActionResult Historia()
        {
            ViewBag.TituloSeccion = "Crónicas de Azeroth";
            ViewBag.Descripcion = "Descubre los orígenes de las guerras, alianzas y tragedias que forjaron este mundo.";
            return View();
        }

        // ⚔️ Clases
        public IActionResult Clases()
        {
            _logger.LogInformation("Aventurero consultó las clases disponibles");

            var clases = new List<string>
            {
                "Guerrero", "Mago", "Pícaro", "Sacerdote", "Cazador",
                "Druida", "Paladín", "Chamán", "Brujo", "Caballero de la Muerte"
            };

            ViewBag.ClasesDisponibles = clases;
            return View();
        }

        // 🧠 Especialidades (inspirado en las profesiones y roles)
        public IActionResult Especialidades()
        {
            _logger.LogInformation("Consulta de especialidades mágicas");

            var especialidades = new List<string>
            {
                "Alquimia – Maestría en pociones y elixires",
                "Herrería – Forja de armas y armaduras legendarias",
                "Encantamiento – Infusión de poder arcano en objetos",
                "Ingeniería – Creación de artefactos gnomos y goblins",
                "Herboristería – Recolección de plantas mágicas",
                "Sastrería – Creación de túnicas y armaduras de tela"
            };

            ViewBag.EspecialidadesDisponibles = especialidades;
            return View();
        }

        // 🕰️ Horarios (adaptado como “ciclos de Azeroth”)
        public IActionResult Horarios(string ciclo)
        {
            ViewBag.CicloSeleccionado = ciclo ?? "Luz del Amanecer";
            ViewBag.HorarioAtencion = "De la primera luz del sol hasta el toque del crepúsculo (8:00 - 18:00)";
            return View();
        }

        // 🚨 Emergencias (contacto con guardianes o soporte)
        public IActionResult Emergencias()
        {
            ViewBag.ContactoEmergencia = "Consejo de Guardianes";
            ViewBag.Mensaje = "Si el reino está en peligro o un portal se ha desestabilizado, contacta a los magos del Consejo.";
            ViewBag.Telefono = "+56 600 777 900 (Línea de Azeroth)";
            ViewBag.Correo = "soporte@reinosdeazeroth.com";
            return View();
        }

        // 🗺️ Ubicación (mapa de reinos)
        public IActionResult Ubicacion()
        {
            ViewBag.Lugar = "Ciudad de Ventormenta, Reino del Este";
            ViewBag.Descripcion = "El corazón de la Alianza, donde convergen héroes de todos los reinos.";
            ViewBag.Mapa = "/images/mapa-azeroth.jpg";
            return View();
        }

        // 💀 Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("Ocurrió un fallo en la travesía del aventurero");
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

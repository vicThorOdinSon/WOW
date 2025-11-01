// Controllers/DashboardController.cs - Tablero Global de Azeroth
using Microsoft.AspNetCore.Mvc;
using WOW.Models;

namespace WOW.Controllers
{
    public class DashboardController : Controller
    {
        // Datos simulados desde los módulos existentes
        private static List<Heroe> _heroes = new List<Heroe>
        {
            new Heroe { CodigoHeroe = "HR001", Nombre = "Tharion", Raza = "Elfo de la Noche", Clase = "Druida", FechaNacimiento = new DateTime(512,3,12) },
            new Heroe { CodigoHeroe = "HR002", Nombre = "Brakka", Raza = "Orco", Clase = "Guerrero", FechaNacimiento = new DateTime(478,9,5) },
            new Heroe { CodigoHeroe = "HR003", Nombre = "Elandra", Raza = "Humana", Clase = "Sacerdotisa", FechaNacimiento = new DateTime(530,1,2) }
        };

        private static List<Maestro> _maestros = new List<Maestro>
        {
            new Maestro { CodigoMaestro = "MA001", Nombre = "Elandra", Linaje = "Luz de la Aurora", Especialidad = "Sanación", NumeroSelloMagico = "LX-2341", AniosExperiencia = 120 },
            new Maestro { CodigoMaestro = "MA002", Nombre = "Thalgrim", Linaje = "Forja de Hierro", Especialidad = "Runas y Forja", NumeroSelloMagico = "RF-7785", AniosExperiencia = 180 }
        };

        private static List<Mision> _misiones = new List<Mision>
        {
            new Mision { CodigoMision = "MS001", Titulo = "Defender Ventormenta", Dificultad = DificultadMision.Épica, Estado = EstadoMision.EnCurso },
            new Mision { CodigoMision = "MS002", Titulo = "Recolectar Cristales Arcanos", Dificultad = DificultadMision.Media, Estado = EstadoMision.Disponible },
            new Mision { CodigoMision = "MS003", Titulo = "Investigar las Tierras Sombrías", Dificultad = DificultadMision.Difícil, Estado = EstadoMision.Completada }
        };

        public IActionResult Index()
        {
            ViewBag.TotalHeroes = _heroes.Count;
            ViewBag.TotalMaestros = _maestros.Count;
            ViewBag.TotalMisiones = _misiones.Count;

            // Estadísticas: Misiones por estado
            var stats = _misiones
                .GroupBy(m => m.Estado)
                .Select(g => new { Estado = g.Key.ToString(), Cantidad = g.Count() })
                .ToList();

            ViewBag.MisionesPorEstado = stats;

            return View();
        }
    }
}

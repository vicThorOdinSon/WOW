// Models/Mision.cs - Versión con relación estructurada a héroes
using System;
using System.ComponentModel.DataAnnotations;

namespace WOW.Models
{
    public enum DificultadMision { Fácil, Media, Difícil, Épica }
    public enum EstadoMision { Disponible, EnCurso, Completada, Fallida }

    public class Mision
    {
        [Key] // ⚔️ Clave primaria para EF Core
        [Required(ErrorMessage = "El código de la misión es obligatorio")]
        [Display(Name = "Código de Misión")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "El código debe tener entre 3 y 10 caracteres")]
        public string CodigoMision { get; set; }

        [Required(ErrorMessage = "El título de la misión es obligatorio")]
        [Display(Name = "Título de la Misión")]
        [StringLength(100)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La descripción de la misión es obligatoria")]
        [Display(Name = "Descripción")]
        [DataType(DataType.MultilineText)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Debe indicar la dificultad de la misión")]
        [Display(Name = "Dificultad")]
        public DificultadMision Dificultad { get; set; }

        [Required(ErrorMessage = "Debe indicar el estado de la misión")]
        [Display(Name = "Estado")]
        public EstadoMision Estado { get; set; }

        [Display(Name = "Recompensa")]
        [StringLength(100)]
        public string? Recompensa { get; set; }

        [Display(Name = "Código del Héroe Asignado")]
        public string? CodigoHeroe { get; set; }

        [Display(Name = "Fecha de Asignación")]
        [DataType(DataType.Date)]
        public DateTime FechaAsignacion { get; set; } = DateTime.Today;

        [Display(Name = "Fecha Límite")]
        [DataType(DataType.Date)]
        public DateTime? FechaLimite { get; set; }

        // 🔗 Propiedad de navegación (relación con Héroe)
        public Heroe? Heroe { get; set; }

        // 🧙 Propiedad calculada (estado automático)
        [Display(Name = "Estado Automático")]
        public string EstadoAutomatico =>
            (Estado == EstadoMision.Completada) ? "Completada" :
            (FechaLimite.HasValue && FechaLimite.Value < DateTime.Today) ? "Fallida" :
            Estado.ToString();
    }
}

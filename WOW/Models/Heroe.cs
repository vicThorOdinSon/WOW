using System.ComponentModel.DataAnnotations;

namespace WOW.Models
{
    public class Heroe
    {
        [Key] // 🔑 MUY IMPORTANTE
        [Required]
        [Display(Name = "Código del Héroe")]
        [StringLength(10)]
        public string CodigoHeroe { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Raza { get; set; }

        [Required]
        public string Clase { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        public string? Reino { get; set; }
        public string? Correo { get; set; }
        public int NivelPoder { get; set; }
        public string? ArmaPrincipal { get; set; }
        public string? Gremio { get; set; }
    
    // ⚔️ Propiedad calculada: no se guarda en la base de datos
[Display(Name = "Título Completo")]
        public string TituloCompleto
        {
            get
            {
                return $"{Nombre} el {Clase} de {Raza}";
            }
        }
        [Display(Name = "Edad en Azeroth (Años)")]
        public int Edad
        {
            get
            {
                var hoy = DateTime.Today;
                var edad = hoy.Year - FechaNacimiento.Year;
                if (FechaNacimiento.Date > hoy.AddYears(-edad)) edad--;
                return edad;
            }

        }
    }
}   
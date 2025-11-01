using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WOW.Models
{
    public partial class Maestro
    {
        [Key]
        [StringLength(10)]
        public string CodigoMaestro { get; set; } = null!;

        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        [StringLength(50)]
        public string Linaje { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public string CanalComunicacion { get; set; } = null!;

        [StringLength(60)]
        public string Especialidad { get; set; } = null!;

        [StringLength(30)]
        public string NumeroSelloMagico { get; set; } = null!;

        [StringLength(100)]
        public string? Horarios { get; set; }

        public int AniosExperiencia { get; set; }

        // ⚡️ Propiedad calculada (no se guarda en BD)
        [NotMapped]
        [Display(Name = "Título Completo")]
        public string TituloCompleto
        {
            get
            {
                return $"{Nombre} de {Linaje}, Maestro en {Especialidad}";
            }
        }
    }
}
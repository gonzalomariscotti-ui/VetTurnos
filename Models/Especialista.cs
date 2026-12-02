using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VetTurnosApp.Models
{
    public class Especialista
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required]
        [StringLength(50)]
        public string Especialidad { get; set; }

        [Required]
        [StringLength(30)]
        public string Telefono { get; set; }

        public string ImagenUrl { get; set; }

        public List<Turno> Turnos { get; set; }
    }
}
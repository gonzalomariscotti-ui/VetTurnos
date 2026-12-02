using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VetTurnosApp.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Raza { get; set; }

        [Required]
        [Range(0.5, 120)]
        public double Peso { get; set; }

        [Required]
        [Range(0, 30)]
        public int Edad { get; set; }

        [Required]
        [StringLength(80)]
        public string NombreDueno { get; set; }

        public List<Turno> Turnos { get; set; }
    }
}
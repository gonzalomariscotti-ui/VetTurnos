using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VetTurnosApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string NombreCompleto { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } = "Usuario";

        public List<Turno> Turnos { get; set; }
    }
}
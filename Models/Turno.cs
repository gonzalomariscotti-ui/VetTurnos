using System;
using System.ComponentModel.DataAnnotations;

namespace VetTurnosApp.Models
{
    public class Turno
    {
        public int Id { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public string Hora { get; set; }

        [Required]
        public string MotivoConsulta { get; set; }

        public bool EsUrgencia { get; set; }

        public string? ComentarioUrgencia { get; set; }

        public decimal CostoTotal { get; set; }

        public string Estado { get; set; } = "Pendiente";

        public string? ObservacionesMedico { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public int MascotaId { get; set; }
        public Mascota Mascota { get; set; }

        public int EspecialistaId { get; set; }
        public Especialista Especialista { get; set; }
    }
}
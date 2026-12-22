using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Informacion_adicional_solicitud")]
    public class InformacionAdicionalSolicitud
    {
        [Key]
        [Column("id_informacion_adicional_solicitud")]
        public int IdInformacionAdicionalSolicitud { get; set; }

        [Required]
        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Column("mensaje")]
        public string? Mensaje { get; set; }

        [Required]
        [Column("fecha_envio")]
        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(IdSolicitud))]
        public Solicitud? Solicitud { get; set; }
    }
}
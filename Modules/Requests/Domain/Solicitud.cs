using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Solicitud")]
    public class Solicitud
    {
        [Key]
        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("asunto")]
        public string Asunto { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("id_estudiante")]
        public int IdEstudiante { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("estado")]
        public string Estado { get; set; } = "Radicada";

        [Required]
        [Column("id_sub_tipo_solicitud")]
        public int IdSubTipoSolicitud { get; set; }

        [Required]
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Catálogo
        [ForeignKey(nameof(IdSubTipoSolicitud))]
        public SubTipoSolicitud? SubTipoSolicitud { get; set; }

        // Tablas relacionadas del DBML
        public ICollection<ArchivoSolicitud> Archivos { get; set; } = new List<ArchivoSolicitud>();
        public ICollection<AuditoriaSolicitud> Auditorias { get; set; } = new List<AuditoriaSolicitud>();
        public ICollection<InformacionAdicionalSolicitud> InformacionesAdicionales { get; set; } = new List<InformacionAdicionalSolicitud>();
        public ICollection<SolicitudActa> SolicitudActas { get; set; } = new List<SolicitudActa>();
    }
}
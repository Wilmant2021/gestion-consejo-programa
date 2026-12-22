using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Auditoria_solicitud")]
    public class AuditoriaSolicitud
    {
        [Key]
        [Column("id_auditoria_solicitud")]
        public int IdAuditoriaSolicitud { get; set; }

        [Required]
        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("accion")]
        public string Accion { get; set; } = string.Empty;

        [Required]
        [Column("fecha_cambio")]
        public DateTime FechaCambio { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(100)]
        [Column("campo_modificado")]
        public string CampoModificado { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("valor_anterior")]
        public string? ValorAnterior { get; set; }

        [MaxLength(500)]
        [Column("valor_nuevo")]
        public string? ValorNuevo { get; set; }

        [MaxLength(500)]
        [Column("motivo")]
        public string? Motivo { get; set; }

        [ForeignKey(nameof(IdSolicitud))]
        public Solicitud? Solicitud { get; set; }
    }
}
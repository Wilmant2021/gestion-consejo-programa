using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Archivo")]
    public class ArchivoSolicitud
    {
        [Key]
        [Column("id_archivo")]
        public int IdArchivo { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nombre_original")]
        public string NombreOriginal { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("ruta_almacenamiento")]
        public string RutaAlmacenamiento { get; set; } = string.Empty;

        [Required]
        [Column("fecha_subida")]
        public DateTime FechaSubida { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("estado")]
        public string Estado { get; set; } = "Activo";

        [ForeignKey(nameof(IdSolicitud))]
        public Solicitud? Solicitud { get; set; }
    }
}
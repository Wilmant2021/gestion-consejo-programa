using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Solicitud_acta")]
    public class SolicitudActa
    {
        [Column("id_solicitud")]
        public int IdSolicitud { get; set; }

        [Column("id_acta")]
        public int IdActa { get; set; }

        [MaxLength(100)]
        [Column("resultado")]
        public string? Resultado { get; set; }

        [ForeignKey(nameof(IdSolicitud))]
        public Solicitud? Solicitud { get; set; }

        [ForeignKey(nameof(IdActa))]
        public Acta? Acta { get; set; }
    }
}
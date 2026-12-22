using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Modules.Requests.Domain
{
    [Table("Acta")]
    public class Acta
    {
        [Key]
        [Column("id_acta")]
        public int IdActa { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("numero_acta")]
        public string NumeroActa { get; set; } = string.Empty;

        [Required]
        [Column("fecha_reunion")]
        public DateTime FechaReunion { get; set; }

        [MaxLength(1000)]
        [Column("resumen")]
        public string? Resumen { get; set; }

        [MaxLength(30)]
        [Column("estado")]
        public string? Estado { get; set; }

        public ICollection<SolicitudActa> SolicitudActas { get; set; } = new List<SolicitudActa>();
    }
}
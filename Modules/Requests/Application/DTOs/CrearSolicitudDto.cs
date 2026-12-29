using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Modules.Requests.Application.DTOs
{
    public class CrearSolicitudDto
    {
        [Required]
        [MaxLength(100)]
        public string Asunto { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        public int IdSubTipoSolicitud { get; set; }

        public List<AdjuntarArchivoSolicitudDto> Archivos { get; set; } = new();
    }
}
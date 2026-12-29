using System.ComponentModel.DataAnnotations;

namespace Modules.Requests.Application.DTOs
{
    public class AdjuntarArchivoSolicitudDto
    {
        [Required]
        [MaxLength(100)]
        public string NombreOriginal { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string RutaAlmacenamiento { get; set; } = string.Empty;
    }
}
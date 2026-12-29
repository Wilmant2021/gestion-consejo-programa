using System;

namespace Modules.Requests.Application.DTOs
{
    public class SolicitudDto
    {
        public int IdSolicitud { get; set; }
        public string Asunto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int IdEstudiante { get; set; }
        public int IdSubTipoSolicitud { get; set; }
        public string? SubTipoNombre { get; set; }
        public string? TipoNombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CantidadArchivos { get; set; }
    }
}
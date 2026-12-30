using System;
using System.Collections.Generic;

namespace Modules.Requests.Application.DTOs
{
    public class FiltroSolicitudesDto
    {
        public int? IdTipoSolicitud { get; set; }
        public int? IdSubTipoSolicitud { get; set; }
        public string? Estado { get; set; }
        public int? IdEstudiante { get; set; }
        public DateTime? FechaDesdeUtc { get; set; }
        public DateTime? FechaHastaUtc { get; set; }
        public string? Texto { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 20;
    }

    public class ResultadoPaginadoDto<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalRegistros { get; set; }
        public int Pagina { get; set; }
        public int TamanoPagina { get; set; }
    }
}
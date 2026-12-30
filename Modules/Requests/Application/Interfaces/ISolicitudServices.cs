using System.Threading.Tasks;
using Modules.Requests.Application.DTOs;

namespace Modules.Requests.Application.Interfaces
{
    public interface ISolicitudService
    {
        Task<SolicitudDto> CrearSolicitudAsync(int idUsuarioAutenticado, CrearSolicitudDto dto);

        Task<ResultadoPaginadoDto<SolicitudDto>> ObtenerMisSolicitudesAsync(
            int idUsuarioAutenticado,
            FiltroSolicitudesDto? filtro);

        Task<ResultadoPaginadoDto<SolicitudDto>> ConsultarSolicitudesAsync(
            int idUsuarioAutenticado,
            string rolActivo,
            FiltroSolicitudesDto? filtro);

        Task<SolicitudDto?> ObtenerSolicitudPorIdAsync(
            int idSolicitud,
            int idUsuarioAutenticado,
            string rolActivo);
    }
}
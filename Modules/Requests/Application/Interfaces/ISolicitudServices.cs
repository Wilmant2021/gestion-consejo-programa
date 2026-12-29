using System.Threading.Tasks;
using Modules.Requests.Application.DTOs;

namespace Modules.Requests.Application.Interfaces
{
    public interface ISolicitudService
    {
        Task<SolicitudDto> CrearSolicitudAsync(int idUsuarioAutenticado, CrearSolicitudDto dto);
    }
}
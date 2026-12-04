using Microsoft.EntityFrameworkCore;
using Modules.Requests.Application.DOTs;
using Modules.Requests.Domain;
using Plataforma.Modules.Requests.Infrastructure;

namespace Modules.Requests.Application.Services
{
    public class TipoSolicitudService
    {
        private readonly RequestsDbContext _context;

        public TipoSolicitudService(RequestsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TipoSolicitudDto>> ObtenerTodosAsync(bool soloActivos = false)
        {
            var query = _context.TipoSolicitudes
                .AsNoTracking()
                .AsQueryable();

            if (soloActivos)
            {
                query = query.Where(t => t.Estado.ToLower() == "activo");
            }

            return await query
                .OrderBy(t => t.Nombre)
                .Select(t => new TipoSolicitudDto
                {
                    IdTipoSolicitud = t.IdTipoSolicitud,
                    Nombre = t.Nombre,
                    Estado = t.Estado,
                    Descripcion = string.IsNullOrWhiteSpace(t.Descripcion) ? null : t.Descripcion
                })
                .ToListAsync();
        }

        public async Task<TipoSolicitudDto?> ObtenerPorIdAsync(int id)
        {
            return await _context.TipoSolicitudes
                .AsNoTracking()
                .Where(t => t.IdTipoSolicitud == id)
                .Select(t => new TipoSolicitudDto
                {
                    IdTipoSolicitud = t.IdTipoSolicitud,
                    Nombre = t.Nombre,
                    Estado = t.Estado,
                    Descripcion = string.IsNullOrWhiteSpace(t.Descripcion) ? null : t.Descripcion
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CrearTipoSolicitudAsync(CrearTipoSolicitudDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return false;

            string nombreNormalizado = dto.Nombre.Trim();
            string estadoNormalizado = string.IsNullOrWhiteSpace(dto.Estado)
                ? "Activo"
                : dto.Estado.Trim();
            string? descripcionNormalizada = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null
                : dto.Descripcion.Trim();

            var existe = await _context.TipoSolicitudes
                .AnyAsync(t => t.Nombre.ToLower() == nombreNormalizado.ToLower());

            if (existe)
                return false;

            var tipoSolicitud = new TipoSolicitud
            {
                Nombre = nombreNormalizado,
                Estado = estadoNormalizado,
                Descripcion = descripcionNormalizada
            };

            _context.TipoSolicitudes.Add(tipoSolicitud);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarTipoSolicitudAsync(ActualizarTipoSolicitudDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return false;

            var tipoSolicitud = await _context.TipoSolicitudes
                .FirstOrDefaultAsync(t => t.IdTipoSolicitud == dto.IdTipoSolicitud);

            if (tipoSolicitud == null)
                return false;

            string nombreNormalizado = dto.Nombre.Trim();
            string estadoNormalizado = string.IsNullOrWhiteSpace(dto.Estado)
                ? tipoSolicitud.Estado
                : dto.Estado.Trim();
            string? descripcionNormalizada = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null
                : dto.Descripcion.Trim();

            var duplicado = await _context.TipoSolicitudes
                .AnyAsync(t =>
                    t.IdTipoSolicitud != dto.IdTipoSolicitud &&
                    t.Nombre.ToLower() == nombreNormalizado.ToLower());

            if (duplicado)
                return false;

            tipoSolicitud.Nombre = nombreNormalizado;
            tipoSolicitud.Estado = estadoNormalizado;
            tipoSolicitud.Descripcion = descripcionNormalizada;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado = "Inactivo")
        {
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                return false;

            string estadoLimpio = nuevoEstado.Trim();
            if (!string.Equals(estadoLimpio, "Activo", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(estadoLimpio, "Inactivo", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var tipoSolicitud = await _context.TipoSolicitudes
                .FirstOrDefaultAsync(t => t.IdTipoSolicitud == id);

            if (tipoSolicitud == null)
                return false;

            string estadoNormalizado = char.ToUpper(estadoLimpio[0]) + estadoLimpio[1..].ToLower();

            if (tipoSolicitud.Estado == estadoNormalizado)
                return true;

            tipoSolicitud.Estado = estadoNormalizado;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarTipoSolicitudAsync(int id)
        {
            var tipoSolicitud = await _context.TipoSolicitudes.FindAsync(id);
            if (tipoSolicitud == null)
                return false;

            _context.TipoSolicitudes.Remove(tipoSolicitud);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
using Microsoft.EntityFrameworkCore;
using Modules.Requests.Application.DOTs;
using Modules.Requests.Domain;
using Plataforma.Modules.Requests.Infrastructure;

namespace Modules.Requests.Application.Services
{
    public class SubTipoSolicitudService
    {
        private readonly RequestsDbContext _context;

        public SubTipoSolicitudService(RequestsDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubTipoSolicitudDto>> ObtenerTodosAsync(bool soloActivos = false)
        {
            var query = _context.SubTipoSolicitudes
                .AsNoTracking()
                .AsQueryable();

            if (soloActivos)
            {
                query = query.Where(sts => sts.Estado.ToLower() == "activo");
            }

            return await query
                .OrderBy(sts => sts.Nombre)
                .Select(sts => new SubTipoSolicitudDto
                {
                    IdSubTipoSolicitud = sts.IdSubTipoSolicitud,
                    IdTipoSolicitud = sts.IdTipoSolicitud,
                    NombreTipoSolicitud = sts.TipoSolicitud != null ? sts.TipoSolicitud.Nombre : null,
                    Nombre = sts.Nombre,
                    Estado = sts.Estado,
                    Descripcion = string.IsNullOrWhiteSpace(sts.Descripcion) ? null : sts.Descripcion
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SubTipoSolicitudDto>> ObtenerPorIdTipoSolicitudAsync(
            int idTipoSolicitud,
            bool soloActivos = false)
        {
            var query = _context.SubTipoSolicitudes
                .AsNoTracking()
                .Where(sts => sts.IdTipoSolicitud == idTipoSolicitud);

            if (soloActivos)
            {
                query = query.Where(sts => sts.Estado.ToLower() == "activo");
            }

            return await query
                .OrderBy(sts => sts.Nombre)
                .Select(sts => new SubTipoSolicitudDto
                {
                    IdSubTipoSolicitud = sts.IdSubTipoSolicitud,
                    IdTipoSolicitud = sts.IdTipoSolicitud,
                    NombreTipoSolicitud = sts.TipoSolicitud != null ? sts.TipoSolicitud.Nombre : null,
                    Nombre = sts.Nombre,
                    Estado = sts.Estado,
                    Descripcion = string.IsNullOrWhiteSpace(sts.Descripcion) ? null : sts.Descripcion
                })
                .ToListAsync();
        }

        public async Task<bool> CrearSubTipoSolicitudAsync(CrearSubTipoSolicitudDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return false;

            var tipoExiste = await _context.TipoSolicitudes
                .AnyAsync(t => t.IdTipoSolicitud == dto.IdTipoSolicitud);

            if (!tipoExiste)
                return false;

            string nombreNormalizado = dto.Nombre.Trim();
            string estadoNormalizado = string.IsNullOrWhiteSpace(dto.Estado)
                ? "Activo"
                : dto.Estado.Trim();
            string? descripcionNormalizada = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null
                : dto.Descripcion.Trim();

            var existe = await _context.SubTipoSolicitudes
                .AnyAsync(sts =>
                    sts.IdTipoSolicitud == dto.IdTipoSolicitud &&
                    sts.Nombre.ToLower() == nombreNormalizado.ToLower());

            if (existe)
                return false;

            var subTipoSolicitud = new SubTipoSolicitud
            {
                IdTipoSolicitud = dto.IdTipoSolicitud,
                Nombre = nombreNormalizado,
                Estado = estadoNormalizado,
                Descripcion = descripcionNormalizada
            };

            _context.SubTipoSolicitudes.Add(subTipoSolicitud);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado = "Inactivo")
        {
            if (string.IsNullOrWhiteSpace(nuevoEstado))
                return false;

            var subTipoSolicitud = await _context.SubTipoSolicitudes
                .FirstOrDefaultAsync(sts => sts.IdSubTipoSolicitud == id);

            if (subTipoSolicitud == null)
                return false;

            string estadoNormalizado = nuevoEstado.Trim();

            if (string.Equals(subTipoSolicitud.Estado, estadoNormalizado, StringComparison.OrdinalIgnoreCase))
                return true;

            subTipoSolicitud.Estado = estadoNormalizado;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarSubTipoSolicitudAsync(ActualizarSubTipoSolicitudDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return false;

            var subTipoSolicitud = await _context.SubTipoSolicitudes
                .FirstOrDefaultAsync(sts => sts.IdSubTipoSolicitud == dto.IdSubTipoSolicitud);

            if (subTipoSolicitud == null)
                return false;

            var tipoExiste = await _context.TipoSolicitudes
                .AnyAsync(t => t.IdTipoSolicitud == dto.IdTipoSolicitud);

            if (!tipoExiste)
                return false;

            string nombreNormalizado = dto.Nombre.Trim();
            string estadoNormalizado = string.IsNullOrWhiteSpace(dto.Estado)
                ? subTipoSolicitud.Estado
                : dto.Estado.Trim();
            string? descripcionNormalizada = string.IsNullOrWhiteSpace(dto.Descripcion)
                ? null
                : dto.Descripcion.Trim();

            var duplicado = await _context.SubTipoSolicitudes
                .AnyAsync(sts =>
                    sts.IdSubTipoSolicitud != dto.IdSubTipoSolicitud &&
                    sts.IdTipoSolicitud == dto.IdTipoSolicitud &&
                    sts.Nombre.ToLower() == nombreNormalizado.ToLower());

            if (duplicado)
                return false;

            subTipoSolicitud.IdTipoSolicitud = dto.IdTipoSolicitud;
            subTipoSolicitud.Nombre = nombreNormalizado;
            subTipoSolicitud.Estado = estadoNormalizado;
            subTipoSolicitud.Descripcion = descripcionNormalizada;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarSubTipoSolicitudAsync(int id)
        {
            var subTipoSolicitud = await _context.SubTipoSolicitudes.FindAsync(id);
            if (subTipoSolicitud == null)
            {
                return false;
            }

            _context.SubTipoSolicitudes.Remove(subTipoSolicitud);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
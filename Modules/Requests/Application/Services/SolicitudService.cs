using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modules.Requests.Application.DTOs;
using Modules.Requests.Application.Interfaces;
using Modules.Requests.Domain;
using Plataforma.Modules.Profile.Infrastructure;
using Plataforma.Modules.Requests.Infrastructure;

namespace Modules.Requests.Application.Services
{
    public class SolicitudService : ISolicitudService
    {
        private readonly RequestsDbContext _context;
        private readonly PerfilDbContext _perfilContext;

        public SolicitudService(RequestsDbContext context, PerfilDbContext perfilContext)
        {
            _context = context;
            _perfilContext = perfilContext;
        }

        public async Task<SolicitudDto> CrearSolicitudAsync(int idUsuarioAutenticado, CrearSolicitudDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Asunto))
                throw new ArgumentException("El asunto de la solicitud es obligatorio.", nameof(dto.Asunto));

            // 1. Validar usuario activo, rol Estudiante y resolver id_estudiante desde Profile
            int idEstudiante = await ObtenerIdEstudianteValidadoAsync(idUsuarioAutenticado);

            // 2. Validar subtipo y tipo padre activos
            var subTipo = await _context.SubTipoSolicitudes
                .AsNoTracking()
                .Include(st => st.TipoSolicitud)
                .FirstOrDefaultAsync(st => st.IdSubTipoSolicitud == dto.IdSubTipoSolicitud);

            if (subTipo == null)
                throw new KeyNotFoundException($"No existe el subtipo de solicitud con id {dto.IdSubTipoSolicitud}.");

            if (!string.Equals(subTipo.Estado, "Activo", StringComparison.OrdinalIgnoreCase) ||
                (subTipo.TipoSolicitud != null &&
                 !string.Equals(subTipo.TipoSolicitud.Estado, "Activo", StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("El tipo o subtipo de solicitud seleccionado no se encuentra activo.");
            }

            // 3. Crear solicitud en UTC y estado inicial "Radicada"
            DateTime ahoraUtc = DateTime.UtcNow;

            var solicitud = new Solicitud
            {
                Asunto = dto.Asunto.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(dto.Descripcion) ? null : dto.Descripcion.Trim(),
                IdEstudiante = idEstudiante,
                IdSubTipoSolicitud = dto.IdSubTipoSolicitud,
                Estado = "Radicada",
                FechaCreacion = ahoraUtc
            };

            // 4. Adjuntar archivos ya cargados (alineado a la tabla Archivo sin columnas extra)
            if (dto.Archivos != null && dto.Archivos.Count > 0)
            {
                foreach (var archivo in dto.Archivos)
                {
                    if (string.IsNullOrWhiteSpace(archivo.NombreOriginal) ||
                        string.IsNullOrWhiteSpace(archivo.RutaAlmacenamiento))
                    {
                        throw new ArgumentException("Cada archivo adjunto debe incluir nombre original y ruta de almacenamiento.");
                    }

                    solicitud.Archivos.Add(new ArchivoSolicitud
                    {
                        NombreOriginal = archivo.NombreOriginal.Trim(),
                        RutaAlmacenamiento = archivo.RutaAlmacenamiento.Trim(),
                        FechaSubida = ahoraUtc,
                        Estado = "Activo"
                    });
                }
            }

            // 5. Registrar auditoría inicial de radicación
            solicitud.Auditorias.Add(new AuditoriaSolicitud
            {
                IdUsuario = idUsuarioAutenticado,
                Accion = "Creacion",
                FechaCambio = ahoraUtc,
                CampoModificado = "estado",
                ValorAnterior = null,
                ValorNuevo = "Radicada",
                Motivo = "Radicación inicial por el estudiante"
            });

            // 6. Guardar en una sola transacción
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Solicitudes.Add(solicitud);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            // 7. Retornar DTO de respuesta
            return new SolicitudDto
            {
                IdSolicitud = solicitud.IdSolicitud,
                Asunto = solicitud.Asunto,
                Estado = solicitud.Estado,
                IdEstudiante = solicitud.IdEstudiante,
                IdSubTipoSolicitud = solicitud.IdSubTipoSolicitud,
                SubTipoNombre = subTipo.Nombre,
                TipoNombre = subTipo.TipoSolicitud?.Nombre,
                FechaCreacion = solicitud.FechaCreacion,
                CantidadArchivos = solicitud.Archivos.Count
            };
        }

        private async Task<int> ObtenerIdEstudianteValidadoAsync(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new UnauthorizedAccessException("Usuario autenticado no válido.");

            var usuario = await _perfilContext.Usuarios
                .AsNoTracking()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null || !string.Equals(usuario.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("Usuario no válido o inactivo.");

            bool esEstudiante = usuario.UsuarioRoles.Any(ur =>
                string.Equals(ur.Rol?.RolNombre, "Estudiante", StringComparison.OrdinalIgnoreCase));

            if (!esEstudiante)
                throw new UnauthorizedAccessException("Solo un estudiante puede crear solicitudes.");

            int idEstudiante = await _perfilContext.Estudiantes
                .AsNoTracking()
                .Where(e => e.IdUsuario == idUsuario)
                .Select(e => e.IdEstudiante)
                .FirstOrDefaultAsync();

            if (idEstudiante <= 0)
                throw new UnauthorizedAccessException("No se encontró el perfil de estudiante asociado al usuario.");

            return idEstudiante;
        }
    }
}
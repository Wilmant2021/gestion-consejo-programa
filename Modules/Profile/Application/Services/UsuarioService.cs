using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Modules.Profile.Application.DTOs;
using Modules.Profile.Domain;
using Plataforma.Modules.Profile.Infrastructure;

namespace Modules.Profile.Application.Services
{
    public class UsuarioService
    {
        private readonly PerfilDbContext _context;

        public UsuarioService(PerfilDbContext context)
        {
            _context = context;
        }

        public async Task<PaginaResultadoDto<UsuarioListaResponseDto>> ObtenerUsuariosAsync(
            string? busqueda = null,
            int? rolId = null,
            string? estado = null,
            int pageNumber = 1,
            int pageSize = 20)
        {
            int paginaSegura = pageNumber < 1 ? 1 : pageNumber;
            int tamanoSeguro = pageSize < 1 ? 20 : Math.Min(pageSize, 100);

            var query = _context.Usuarios
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                string filtro = busqueda.Trim().ToLower();
                query = query.Where(u =>
                    u.Nombre.ToLower().Contains(filtro) ||
                    (u.SegundoNombre != null && u.SegundoNombre.ToLower().Contains(filtro)) ||
                    u.Apellido.ToLower().Contains(filtro) ||
                    (u.SegundoApellido != null && u.SegundoApellido.ToLower().Contains(filtro)) ||
                    u.CorreoInstitucional.ToLower().Contains(filtro));
            }

            if (rolId.HasValue)
            {
                query = query.Where(u => u.UsuarioRoles.Any(ur => ur.IdRol == rolId.Value));
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                string estadoNormalizado = estado.Trim().ToLower();
                query = query.Where(u => u.Estado.ToLower() == estadoNormalizado);
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(u => u.Apellido)
                .ThenBy(u => u.Nombre)
                .ThenBy(u => u.IdUsuario)
                .Skip((paginaSegura - 1) * tamanoSeguro)
                .Take(tamanoSeguro)
                .Select(u => new UsuarioListaResponseDto
                {
                    IdUsuario = u.IdUsuario,
                    IdentityProviderId = u.IdentityProviderId,
                    Nombre = u.Nombre,
                    SegundoNombre = string.IsNullOrWhiteSpace(u.SegundoNombre) ? null : u.SegundoNombre,
                    Apellido = u.Apellido,
                    SegundoApellido = string.IsNullOrWhiteSpace(u.SegundoApellido) ? null : u.SegundoApellido,
                    CorreoInstitucional = u.CorreoInstitucional,
                    Estado = u.Estado,
                    RolesYProgramas = u.UsuarioRoles.Select(ur => new RolProgramaResponseDto
                    {
                        RolId = ur.IdRol,
                        RolNombre = ur.Rol != null ? ur.Rol.RolNombre : string.Empty,
                        ProgramaId = ur.IdPrograma,
                        ProgramaNombre = ur.Programa != null ? ur.Programa.Nombre : null
                    }).ToList(),
                    ProgramasEstudiante = _context.EstudianteProgramas
                        .Where(ep => ep.Estudiante != null && ep.Estudiante.IdUsuario == u.IdUsuario)
                        .Select(ep => new ProgramaEstudianteResumenDto
                        {
                            IdEstudiantePrograma = ep.IdEstudiantePrograma,
                            IdPrograma = ep.IdPrograma,
                            ProgramaNombre = ep.Programa != null ? ep.Programa.Nombre : string.Empty,
                            CodigoEstudiantil = ep.CodigoEstudiantil,
                            Semestre = ep.Semestre,
                            SituacionAcademica = ep.SituacionAcademica,
                            PorcentajeCreditosAprobados = ep.PorcentajeCreditosAprobados,
                            PlanEstudio = ep.PlanEstudio
                        }).ToList()
                })
                .ToListAsync();

            return new PaginaResultadoDto<UsuarioListaResponseDto>
            {
                Items = items,
                PageNumber = paginaSegura,
                PageSize = tamanoSeguro,
                TotalCount = totalCount
            };
        }

        // Método centralizado para inactivar cualquier usuario (Borrado Lógico)
        public async Task<bool> InactivarUsuarioAsync(int idUsuario)
        {
            var usuario = await _context.Usuarios.FindAsync(idUsuario);

            if (usuario == null || usuario.Estado == "Inactivo")
            {
                return false; // No existe o ya se encuentra inactivo
            }

            usuario.Estado = "Inactivo";
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActivarUsuarioAsync(int idUsuario)
        {
            var usuario = await _context.Usuarios.FindAsync(idUsuario);

            if (usuario == null || usuario.Estado == "Activo")
            {
                return false; // No existe o ya está activo
            }

            usuario.Estado = "Activo";
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<(bool Ok, string Mensaje)> CambiarRolAsync(CambiarRolUsuarioDto dto)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.IdUsuario == dto.IdUsuario);

            if (!usuarioExiste)
                return (false, "No se encontró el usuario indicado.");

            var rolExiste = await _context.Roles
                .AnyAsync(r => r.IdRol == dto.IdRol);

            if (!rolExiste)
                return (false, "El rol seleccionado no existe.");

            if (dto.IdPrograma.HasValue)
            {
                var programaExiste = await _context.Programas
                    .AnyAsync(p => p.IdPrograma == dto.IdPrograma.Value);

                if (!programaExiste)
                    return (false, "El programa seleccionado no existe.");
            }

            // Busca la asignación existente del usuario (y del programa si aplica)
            var usuarioRol = await _context.UsuarioRoles
                .FirstOrDefaultAsync(ur =>
                    ur.IdUsuario == dto.IdUsuario &&
                    (!dto.IdPrograma.HasValue || ur.IdPrograma == dto.IdPrograma.Value));

            if (usuarioRol != null)
            {
                if (usuarioRol.IdRol == dto.IdRol)
                    return (false, "El usuario ya tiene asignado ese rol.");

                usuarioRol.IdRol = dto.IdRol;
                if (dto.IdPrograma.HasValue)
                {
                    usuarioRol.IdPrograma = dto.IdPrograma.Value;
                }
            }
            else
            {
                if (!dto.IdPrograma.HasValue)
                    return (false, "Debe indicar un programa para asignar el rol.");

                var nuevoUsuarioRol = new UsuarioRol
                {
                    IdUsuario = dto.IdUsuario,
                    IdRol = dto.IdRol,
                    IdPrograma = dto.IdPrograma.Value
                };

                _context.UsuarioRoles.Add(nuevoUsuarioRol);
            }

            await _context.SaveChangesAsync();
            return (true, "Rol del usuario actualizado exitosamente.");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Modules.Requests.Application.DTOs;
using Modules.Requests.Application.Interfaces;
using Modules.Profile.Application.Services;
using Plataforma.Modules.Profile.Infrastructure;

namespace Plataforma.Modules.Requests.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SolicitudesController : ControllerBase
    {
        private readonly ISolicitudService _solicitudService;
        private readonly ICurrentUserService _currentUserService;
        private readonly PerfilDbContext _perfilContext;

        public SolicitudesController(
            ISolicitudService solicitudService,
            ICurrentUserService currentUserService,
            PerfilDbContext perfilContext)
        {
            _solicitudService = solicitudService;
            _currentUserService = currentUserService;
            _perfilContext = perfilContext;
        }

        [HttpPost("crear")]
        [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SolicitudDto>> Crear([FromBody] CrearSolicitudDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            int idUsuario = await ResolverIdUsuarioActualAsync();
            if (idUsuario <= 0)
                return Unauthorized(new { message = "No se pudo identificar al usuario autenticado." });

            try
            {
                SolicitudDto creada = await _solicitudService.CrearSolicitudAsync(idUsuario, dto);
                return StatusCode(StatusCodes.Status201Created, creada);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private async Task<int> ResolverIdUsuarioActualAsync()
        {
            string? claimId = User.FindFirstValue("id_usuario") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(claimId, out int idDesdeClaim) && idDesdeClaim > 0)
                return idDesdeClaim;

            string correo = _currentUserService.GetUserEmail()?.Trim().ToLowerInvariant() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(correo))
            {
                return await _perfilContext.Usuarios
                    .AsNoTracking()
                    .Where(u => u.CorreoInstitucional.ToLower() == correo)
                    .Select(u => u.IdUsuario)
                    .FirstOrDefaultAsync();
            }

            string identityId = _currentUserService.GetCurrentIdentityProviderId();
            if (!string.IsNullOrWhiteSpace(identityId))
            {
                return await _perfilContext.Usuarios
                    .AsNoTracking()
                    .Where(u => u.IdentityProviderId == identityId)
                    .Select(u => u.IdUsuario)
                    .FirstOrDefaultAsync();
            }

            return 0;
        }
    }
}
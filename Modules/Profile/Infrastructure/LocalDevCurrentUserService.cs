using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Modules.Profile.Application.Services;

namespace Plataforma.Modules.Profile.Infrastructure
{
    public class LocalDevCurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostEnvironment _environment;

        public LocalDevCurrentUserService(
            IHttpContextAccessor httpContextAccessor,
            IHostEnvironment environment)
        {
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
        }

        public string GetCurrentIdentityProviderId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User;

            // 1. Usuario autenticado (JWT o esquema válido): solo claims, nunca headers
            if (user?.Identity?.IsAuthenticated == true)
            {
                var id = user.FindFirst("oid")?.Value
                    ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? user.FindFirst("sub")?.Value;

                return string.IsNullOrWhiteSpace(id) ? string.Empty : id.Trim();
            }

            // 2. Fallback de simulación: solo en Development y sin sesión autenticada
            if (_environment.IsDevelopment())
            {
                var headers = httpContext?.Request.Headers;
                if (headers != null && headers.TryGetValue("X-Simulated-User-Id", out var value))
                {
                    var trimmed = value.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed))
                    {
                        return trimmed;
                    }
                }

                return "local-dev-user-001";
            }

            return string.Empty;
        }

        public string GetUserEmail()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User;

            // 1. Usuario autenticado (JWT o esquema válido): solo claims, nunca headers
            if (user?.Identity?.IsAuthenticated == true)
            {
                var email = user.FindFirst(ClaimTypes.Email)?.Value
                    ?? user.FindFirst("email")?.Value
                    ?? user.FindFirst("preferred_username")?.Value;

                return string.IsNullOrWhiteSpace(email) ? string.Empty : email.Trim();
            }

            // 2. Fallback de simulación: solo en Development y sin sesión autenticada
            if (_environment.IsDevelopment())
            {
                var headers = httpContext?.Request.Headers;
                if (headers != null && headers.TryGetValue("X-Simulated-User-Email", out var value))
                {
                    var trimmed = value.ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed))
                    {
                        return trimmed;
                    }
                }

                return "usuario.prueba@universidad.edu.co";
            }

            return string.Empty;
        }
    }
}
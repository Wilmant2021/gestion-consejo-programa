using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Modules.Profile.Application.DTOs;

namespace Modules.Profile.Application.Services
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateToken(UsuarioLoginResponseDto usuario, string? identityProviderId);
    }

    public sealed class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime ExpiresAtUtc) GenerateToken(UsuarioLoginResponseDto usuario, string? identityProviderId)
        {
            var issuer = _configuration["Jwt:Issuer"] ?? "Plataforma.Api";
            var audience = _configuration["Jwt:Audience"] ?? "Plataforma.Client";
            var secretKey = _configuration["Jwt:SecretKey"]
                ?? throw new InvalidOperationException("Falta configurar Jwt:SecretKey.");
            var expirationMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var mins) ? mins : 60;

            var expiresAtUtc = DateTime.UtcNow.AddMinutes(expirationMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new(JwtRegisteredClaimNames.Email, usuario.CorreoInstitucional),
                new(ClaimTypes.Email, usuario.CorreoInstitucional)
            };

            if (!string.IsNullOrWhiteSpace(identityProviderId))
            {
                claims.Add(new Claim("oid", identityProviderId));
            }

            var roles = usuario.RolesYProgramas
                .Select(r => r.RolNombre)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAtUtc,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
            return (tokenString, expiresAtUtc);
        }
    }
}
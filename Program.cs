using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Modules.Profile.Application.Services;
using Modules.Requests.Application.Services;
using Plataforma.Modules.Profile.Infrastructure;
using Plataforma.Modules.Requests.Infrastructure; // Ajusta si tu namespace de Infrastructure es distinto
using Modules.Requests.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DbContext del módulo Profile
builder.Services.AddDbContext<PerfilDbContext>(options =>
    options.UseSqlServer(connectionString));

// DbContext del módulo Requests (con tabla de migraciones separada en el esquema 'requests')
builder.Services.AddDbContext<RequestsDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory_Requests", "requests")));

// 1. OBLIGATORIO: Necesario para que el servicio local lea las cabeceras HTTP (X-Simulated-User-Id)
builder.Services.AddHttpContextAccessor();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 1. CAMBIO AQUÍ: Usar AddSwaggerGen en lugar de AddOpenApi
builder.Services.AddSwaggerGen();

// 2. OBLIGATORIO: Registrar la interfaz de identidad con su implementación de desarrollo local
builder.Services.AddScoped<ICurrentUserService, LocalDevCurrentUserService>();

// Servicios del módulo Profile
builder.Services.AddScoped<EstudianteService>();
builder.Services.AddScoped<CoordinadorService>();
builder.Services.AddScoped<AutentificacionService>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<ProgramaService>();
builder.Services.AddScoped<RolService>();

// Servicios del módulo Requests
builder.Services.AddScoped<TipoSolicitudService>();
builder.Services.AddScoped<SubTipoSolicitudService>();
builder.Services.AddScoped<SolicitudService>();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<ISolicitudService, SolicitudService>();

// Autenticación JWT Bearer (reemplaza la cookie Identity.Application)
var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:SecretKey.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // 2. CAMBIO AQUÍ: Habilitar Swagger y SwaggerUI
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 1. Primero valida el JWT si viene Authorization: Bearer ...
app.UseAuthentication();

// 2. Simulación SOLO en Development y SOLO si no vino un JWT válido
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (context.User?.Identity?.IsAuthenticated != true &&
            context.Request.Headers.TryGetValue("X-Simulated-User-Id", out var userIdHeader) &&
            !string.IsNullOrWhiteSpace(userIdHeader))
        {
            var userIdRaw = userIdHeader.ToString().Trim();
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userIdRaw),
                new("sub", userIdRaw)
            };

            // Si envías X-Simulated-Role (ej. Estudiante o Administrador), úsalo; si no, consulta BD
            if (context.Request.Headers.TryGetValue("X-Simulated-Role", out var roleHeader) &&
                !string.IsNullOrWhiteSpace(roleHeader))
            {
                foreach (var rol in roleHeader.ToString().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    claims.Add(new Claim(ClaimTypes.Role, rol));
                }
            }
            else if (int.TryParse(userIdRaw, out var idUsuario))
            {
                var dbContext = context.RequestServices.GetRequiredService<PerfilDbContext>();
                var rolesDb = await dbContext.UsuarioRoles
                    .Where(ur => ur.IdUsuario == idUsuario && ur.Rol != null)
                    .Select(ur => ur.Rol!.RolNombre)
                    .Distinct()
                    .ToListAsync();

                foreach (var rol in rolesDb)
                {
                    claims.Add(new Claim(ClaimTypes.Role, rol));
                }
            }

            var identity = new ClaimsIdentity(claims, "LocalDevSimulation");
            context.User = new ClaimsPrincipal(identity);
        }

        await next();
    });
}

// 3. Al final evalúa [Authorize] y [Authorize(Roles = "...")] con los claims ya cargados
app.UseAuthorization();

app.MapControllers();

app.Run();
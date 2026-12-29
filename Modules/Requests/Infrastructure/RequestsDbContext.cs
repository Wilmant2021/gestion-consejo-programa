using Microsoft.EntityFrameworkCore;
using Modules.Requests.Domain;

namespace Plataforma.Modules.Requests.Infrastructure
{
    public class RequestsDbContext : DbContext
    {
        public RequestsDbContext(DbContextOptions<RequestsDbContext> options) : base(options)
        {
        }

        public DbSet<TipoSolicitud> TipoSolicitudes { get; set; }
        public DbSet<SubTipoSolicitud> SubTipoSolicitudes { get; set; }
        public DbSet<Solicitud> Solicitudes { get; set; }
        public DbSet<ArchivoSolicitud> ArchivosSolicitud { get; set; }
        public DbSet<AuditoriaSolicitud> AuditoriasSolicitud { get; set; }
        public DbSet<Acta> Actas { get; set; }
        public DbSet<SolicitudActa> SolicitudActas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Esquema propio del módulo de solicitudes para aislarlo de "perfil"
            modelBuilder.HasDefaultSchema("requests");

            // Configuración de la tabla Tipo_solicitud
            modelBuilder.Entity<TipoSolicitud>(entity =>
            {
                entity.ToTable("Tipo_solicitud");
                entity.HasKey(e => e.IdTipoSolicitud);

                entity.Property(e => e.IdTipoSolicitud)
                    .HasColumnName("id_tipo_solicitud");

                entity.Property(e => e.Nombre)
                    .HasColumnName("nombre")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("Activo");

                entity.Property(e => e.Descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(500);

                // Relación uno a muchos: un TipoSolicitud tiene varios SubTipos
                entity.HasMany(e => e.SubTipoSolicitud)
                    .WithOne(s => s.TipoSolicitud)
                    .HasForeignKey(s => s.IdTipoSolicitud)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de la tabla Sub_tipo_solicitud
            modelBuilder.Entity<SubTipoSolicitud>(entity =>
            {
                entity.ToTable("Sub_tipo_solicitud");
                entity.HasKey(e => e.IdSubTipoSolicitud);

                entity.Property(e => e.IdSubTipoSolicitud)
                    .HasColumnName("id_sub_tipo_solicitud");

                entity.Property(e => e.IdTipoSolicitud)
                    .HasColumnName("id_tipo_solicitud")
                    .IsRequired();

                entity.Property(e => e.Nombre)
                    .HasColumnName("nombre")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("Activo");

                entity.Property(e => e.Descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(500);
            });

            // Configuración de la tabla Solicitud
            modelBuilder.Entity<Solicitud>(entity =>
            {
                entity.ToTable("Solicitud");
                entity.HasKey(e => e.IdSolicitud);

                entity.Property(e => e.IdSolicitud)
                    .HasColumnName("id_solicitud");

                entity.Property(e => e.Asunto)
                    .HasColumnName("asunto")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(500);

                entity.Property(e => e.IdEstudiante)
                    .HasColumnName("id_estudiante")
                    .IsRequired();

                entity.Property(e => e.IdSubTipoSolicitud)
                    .HasColumnName("id_sub_tipo_solicitud")
                    .IsRequired();

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("Radicada");

                entity.Property(e => e.FechaCreacion)
                    .HasColumnName("fecha_creacion")
                    .IsRequired();

                entity.HasOne(e => e.SubTipoSolicitud)
                    .WithMany()
                    .HasForeignKey(e => e.IdSubTipoSolicitud)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Archivos)
                    .WithOne(a => a.Solicitud)
                    .HasForeignKey(a => a.IdSolicitud)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Auditorias)
                    .WithOne(au => au.Solicitud)
                    .HasForeignKey(au => au.IdSolicitud)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación opcional 0..N hacia actas mediante Solicitud_acta
                entity.HasMany(e => e.SolicitudActas)
                    .WithOne(sa => sa.Solicitud)
                    .HasForeignKey(sa => sa.IdSolicitud)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de la tabla Archivo
            modelBuilder.Entity<ArchivoSolicitud>(entity =>
            {
                entity.ToTable("Archivo");
                entity.HasKey(e => e.IdArchivo);

                entity.Property(e => e.IdArchivo)
                    .HasColumnName("id_archivo");

                entity.Property(e => e.IdSolicitud)
                    .HasColumnName("id_solicitud")
                    .IsRequired();

                entity.Property(e => e.NombreOriginal)
                    .HasColumnName("nombre_original")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.RutaAlmacenamiento)
                    .HasColumnName("ruta_almacenamiento")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FechaSubida)
                    .HasColumnName("fecha_subida")
                    .IsRequired();

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasDefaultValue("Activo");
            });

            // Configuración de la tabla Auditoria_solicitud
            modelBuilder.Entity<AuditoriaSolicitud>(entity =>
            {
                entity.ToTable("Auditoria_solicitud");
                entity.HasKey(e => e.IdAuditoriaSolicitud);

                entity.Property(e => e.IdAuditoriaSolicitud)
                    .HasColumnName("id_auditoria_solicitud");

                entity.Property(e => e.IdSolicitud)
                    .HasColumnName("id_solicitud")
                    .IsRequired();

                entity.Property(e => e.IdUsuario)
                    .HasColumnName("id_usuario")
                    .IsRequired();

                entity.Property(e => e.Accion)
                    .HasColumnName("accion")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FechaCambio)
                    .HasColumnName("fecha_cambio")
                    .IsRequired();

                entity.Property(e => e.CampoModificado)
                    .HasColumnName("campo_modificado")
                    .HasMaxLength(100);

                entity.Property(e => e.ValorAnterior)
                    .HasColumnName("valor_anterior")
                    .HasMaxLength(255);

                entity.Property(e => e.ValorNuevo)
                    .HasColumnName("valor_nuevo")
                    .HasMaxLength(255);

                entity.Property(e => e.Motivo)
                    .HasColumnName("motivo")
                    .HasMaxLength(500);
            });

            // Configuración de la tabla Acta
            modelBuilder.Entity<Acta>(entity =>
            {
                entity.ToTable("Acta");
                entity.HasKey(e => e.IdActa);

                entity.Property(e => e.IdActa)
                    .HasColumnName("id_acta");

                entity.Property(e => e.NumeroActa)
                    .HasColumnName("numero_acta")
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.FechaReunion)
                    .HasColumnName("fecha_reunion")
                    .IsRequired();

                entity.Property(e => e.Resumen)
                    .HasColumnName("resumen")
                    .HasMaxLength(1000);

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .HasMaxLength(30);

                entity.HasMany(e => e.SolicitudActas)
                    .WithOne(sa => sa.Acta)
                    .HasForeignKey(sa => sa.IdActa)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de la tabla puente Solicitud_acta (0..N)
            modelBuilder.Entity<SolicitudActa>(entity =>
            {
                entity.ToTable("Solicitud_acta");
                entity.HasKey(e => new { e.IdSolicitud, e.IdActa });

                entity.Property(e => e.IdSolicitud)
                    .HasColumnName("id_solicitud");

                entity.Property(e => e.IdActa)
                    .HasColumnName("id_acta");

                entity.Property(e => e.Resultado)
                    .HasColumnName("resultado")
                    .HasMaxLength(100);

                entity.HasOne(e => e.Solicitud)
                    .WithMany(s => s.SolicitudActas)
                    .HasForeignKey(e => e.IdSolicitud)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Acta)
                    .WithMany(a => a.SolicitudActas)
                    .HasForeignKey(e => e.IdActa)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
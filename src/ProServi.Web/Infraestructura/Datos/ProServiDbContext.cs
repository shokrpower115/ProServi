using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProServi.Web.Modulos.Cuentas;

namespace ProServi.Web.Infraestructura.Datos;

/// <summary>
/// Única base de datos del monolito modular (ADR-01, ADR-04).
/// Cada módulo registrará aquí sus tablas con su propia configuración.
/// </summary>
public class ProServiDbContext(DbContextOptions<ProServiDbContext> options)
    : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Identity fija nombres como "AspNetUsers"; se renombran para que todo quede en snake_case
        // y se pueda consultar en SQL sin comillas.
        builder.Entity<Usuario>(usuario =>
        {
            usuario.ToTable("usuarios");
            usuario.Property(u => u.NombreCompleto).HasMaxLength(150);
        });
        builder.Entity<IdentityRole<Guid>>().ToTable("roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("usuario_roles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("usuario_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("usuario_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("usuario_tokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("rol_claims");

        // Las configuraciones de cada módulo (IEntityTypeConfiguration) se aplican automáticamente.
        builder.ApplyConfigurationsFromAssembly(typeof(ProServiDbContext).Assembly);
    }
}

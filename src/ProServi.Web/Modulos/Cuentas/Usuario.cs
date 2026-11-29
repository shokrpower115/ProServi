using Microsoft.AspNetCore.Identity;

namespace ProServi.Web.Modulos.Cuentas;

/// <summary>
/// Cuenta de cualquier persona en ProServi: cliente, prestador o administrador (PS-020 §M2, ADR-05).
/// El rol determina qué puede hacer; los datos propios de cada rol viven en su módulo.
/// </summary>
public class Usuario : IdentityUser<Guid>
{
    /// <summary>Nombre para mostrar. Se pide al completar el registro (M2).</summary>
    public string? NombreCompleto { get; set; }

    public DateTimeOffset FechaRegistro { get; set; } = DateTimeOffset.UtcNow;
}

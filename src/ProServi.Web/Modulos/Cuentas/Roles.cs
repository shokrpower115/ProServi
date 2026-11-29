using Microsoft.AspNetCore.Identity;

namespace ProServi.Web.Modulos.Cuentas;

/// <summary>Roles del MVP base (PS-020 §1, ADR-05).</summary>
public static class Roles
{
    public const string Cliente = "Cliente";
    public const string Prestador = "Prestador";
    public const string Administrador = "Administrador";

    public static readonly IReadOnlyList<string> Todos = [Cliente, Prestador, Administrador];

    /// <summary>Crea los roles que falten. Es idempotente: se puede ejecutar en cada arranque.</summary>
    public static async Task CrearFaltantesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var nombre in Todos)
        {
            if (await roleManager.RoleExistsAsync(nombre))
            {
                continue;
            }

            var resultado = await roleManager.CreateAsync(new IdentityRole<Guid>(nombre));
            if (!resultado.Succeeded)
            {
                var errores = string.Join("; ", resultado.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"No se pudo crear el rol '{nombre}': {errores}");
            }
        }
    }
}

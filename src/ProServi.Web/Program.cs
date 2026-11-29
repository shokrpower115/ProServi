using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProServi.Web.Infraestructura.Datos;
using ProServi.Web.Modulos.Cuentas;

var builder = WebApplication.CreateBuilder(args);

// ----- Base de datos (ADR-04) -----
// En desarrollo la cadena vive en user-secrets; en Azure, en la configuración de App Service (ADR-10).
var cadenaConexion = builder.Configuration.GetConnectionString("ProServi")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'ConnectionStrings:ProServi'. En desarrollo, configúrala con dotnet user-secrets.");

builder.Services.AddDbContext<ProServiDbContext>(opciones =>
    opciones.UseNpgsql(cadenaConexion)
            .UseSnakeCaseNamingConvention());

// ----- Cuentas con ASP.NET Core Identity y cookies (ADR-05) -----
builder.Services
    .AddDefaultIdentity<Usuario>(opciones =>
    {
        opciones.SignIn.RequireConfirmedAccount = true;
        opciones.User.RequireUniqueEmail = true;
        opciones.Password.RequiredLength = 8;
        opciones.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ProServiDbContext>();

builder.Services.AddRazorPages();

var app = builder.Build();

// ----- Roles iniciales (idempotente) -----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProServiDbContext>();
    if ((await db.Database.GetPendingMigrationsAsync()).Any())
    {
        app.Logger.LogWarning("Hay migraciones pendientes; no se crean los roles. Ejecuta: dotnet ef database update");
    }
    else
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        await Roles.CrearFaltantesAsync(roleManager);
    }
}

// ----- Pipeline HTTP -----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

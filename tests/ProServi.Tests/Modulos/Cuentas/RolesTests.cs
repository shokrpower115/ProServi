using ProServi.Web.Modulos.Cuentas;

namespace ProServi.Tests.Modulos.Cuentas;

public class RolesTests
{
    [Fact]
    public void Todos_contiene_los_tres_roles_del_MVP_base()
    {
        Assert.Equal(
            [Roles.Cliente, Roles.Prestador, Roles.Administrador],
            Roles.Todos);
    }

    [Fact]
    public void Todos_no_tiene_roles_repetidos()
    {
        Assert.Equal(Roles.Todos.Count, Roles.Todos.Distinct().Count());
    }
}

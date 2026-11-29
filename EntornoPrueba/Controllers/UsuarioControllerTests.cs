using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class UsuarioControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetUsuarios_RetornaOkConListaDeUsuarios()
    {
        // Act
        var response = await Client.GetAsync("/api/usuarios");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuarios = await response.Content.ReadFromJsonAsync<List<Usuario>>(JsonOptions);
        Assert.NotNull(usuarios);
        Assert.NotEmpty(usuarios);
    }

    [Fact]
    public async Task GetUsuario_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/usuarios/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var usuario = await response.Content.ReadFromJsonAsync<Usuario>(JsonOptions);
        Assert.NotNull(usuario);
        Assert.Equal(1, usuario.UsuarioID);
        Assert.Equal("admin", usuario.NombreUsuario);
    }

    [Fact]
    public async Task GetUsuario_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/usuarios/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

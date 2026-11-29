using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class NivelControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetNiveles_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/niveles");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var niveles = await response.Content.ReadFromJsonAsync<List<Nivel>>(JsonOptions);
        Assert.NotNull(niveles);
        Assert.NotEmpty(niveles);
    }

    [Fact]
    public async Task GetNivel_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/niveles/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var nivel = await response.Content.ReadFromJsonAsync<Nivel>(JsonOptions);
        Assert.NotNull(nivel);
        Assert.Equal(1, nivel.NivelId);
        Assert.Equal("Piso 1", nivel.Nombre);
    }

    [Fact]
    public async Task GetNivel_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/niveles/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

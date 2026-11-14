using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class SalidaControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetSalidas_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/registrasalidas");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var salidas = await response.Content.ReadFromJsonAsync<List<RegistraSalida>>(JsonOptions);
        Assert.NotNull(salidas);
        Assert.NotEmpty(salidas);
    }

    [Fact]
    public async Task GetSalida_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/registrasalidas/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var salida = await response.Content.ReadFromJsonAsync<RegistraSalida>(JsonOptions);
        Assert.NotNull(salida);
        Assert.Equal(1, salida.SalidaID);
        Assert.Equal(1, salida.EntradaID);
    }

    [Fact]
    public async Task GetSalida_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/registrasalidas/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostSalida_ConDatosValidos_RetornaCreated()
    {
        // Arrange
        var nuevaSalida = new RegistraSalida
        {
            EntradaID = 1,
            HoraSalidad = DateTime.UtcNow
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/registrasalidas", nuevaSalida);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var creada = await response.Content.ReadFromJsonAsync<RegistraSalida>(JsonOptions);
        Assert.NotNull(creada);
        Assert.True(creada.SalidaID > 0);
        Assert.Equal(1, creada.EntradaID);
    }
}

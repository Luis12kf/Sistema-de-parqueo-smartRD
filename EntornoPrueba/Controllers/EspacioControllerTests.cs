using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class EspacioControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetEspacios_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/espacios");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var espacios = await response.Content.ReadFromJsonAsync<List<Espacio>>(JsonOptions);
        Assert.NotNull(espacios);
        Assert.NotEmpty(espacios);
    }

    [Fact]
    public async Task GetEspacio_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/espacios/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var espacio = await response.Content.ReadFromJsonAsync<Espacio>(JsonOptions);
        Assert.NotNull(espacio);
        Assert.Equal(1, espacio.EspacioId);
        Assert.Equal(101, espacio.Numero);
    }

    [Fact]
    public async Task GetEspacio_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/espacios/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutEspacio_ConDatosValidos_RetornaNoContent()
    {
        // Arrange
        var espacioActualizado = new Espacio
        {
            EspacioId = 1,
            Numero = 101,
            NivelId = 1,
            Estado = "Ocupado"
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/espacios/1", espacioActualizado);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task PutEspacio_ConIdDiferente_RetornaBadRequest()
    {
        // Arrange
        var espacioInvalido = new Espacio
        {
            EspacioId = 2,
            Numero = 102,
            NivelId = 1,
            Estado = "Ocupado"
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/espacios/1", espacioInvalido);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

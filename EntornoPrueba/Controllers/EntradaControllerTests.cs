using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class EntradaControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetEntradas_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/registraentradas");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var entradas = await response.Content.ReadFromJsonAsync<List<RegistraEntrada>>(JsonOptions);
        Assert.NotNull(entradas);
        Assert.NotEmpty(entradas);
    }

    [Fact]
    public async Task GetEntrada_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/registraentradas/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var entrada = await response.Content.ReadFromJsonAsync<RegistraEntrada>(JsonOptions);
        Assert.NotNull(entrada);
        Assert.Equal(1, entrada.EntradaID);
        Assert.Equal("A123456", entrada.Placa);
    }

    [Fact]
    public async Task GetEntrada_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/registraentradas/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostEntrada_ConDatosValidos_RetornaCreated()
    {
        // Arrange
        var nuevaEntrada = new RegistraEntrada
        {
            EspacioID = 2,
            HoraEntrada = DateTime.UtcNow,
            NombreCliente = "Maria Gomez",
            Placa = "B654321",
            Estado = true
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/registraentradas", nuevaEntrada);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var creada = await response.Content.ReadFromJsonAsync<RegistraEntrada>(JsonOptions);
        Assert.NotNull(creada);
        Assert.True(creada.EntradaID > 0);
        Assert.Equal("B654321", creada.Placa);
    }

    [Fact]
    public async Task ActualizarEstado_ConIdExistente_RetornaNoContent()
    {
        // Act
        var response = await Client.PutAsJsonAsync("/api/registraentradas/1/estado", false);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}

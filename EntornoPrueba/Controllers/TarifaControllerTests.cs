using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class TarifaControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetTarifas_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/tarifas");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tarifas = await response.Content.ReadFromJsonAsync<List<Tarifa>>(JsonOptions);
        Assert.NotNull(tarifas);
        Assert.NotEmpty(tarifas);
    }

    [Fact]
    public async Task GetTarifa_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/tarifas/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tarifa = await response.Content.ReadFromJsonAsync<Tarifa>(JsonOptions);
        Assert.NotNull(tarifa);
        Assert.Equal(1, tarifa.TarifaId);
        Assert.Equal(100m, tarifa.PrimeraHora);
    }

    [Fact]
    public async Task GetTarifa_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/tarifas/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostTarifa_ConDatosValidos_RetornaCreated()
    {
        // Arrange
        var nuevaTarifa = new Tarifa
        {
            PrimeraHora = 120m,
            HoraAdicional = 60m,
            TarifaMaximaDiaria = 600m,
            FechaVigenciaDesde = DateTime.UtcNow.Date,
            Activa = true
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/tarifas", nuevaTarifa);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var creada = await response.Content.ReadFromJsonAsync<Tarifa>(JsonOptions);
        Assert.NotNull(creada);
        Assert.True(creada.TarifaId > 0);
        Assert.Equal(120m, creada.PrimeraHora);
    }

    [Fact]
    public async Task PutTarifa_ConDatosValidos_RetornaNoContent()
    {
        // Arrange
        var tarifaActualizada = new Tarifa
        {
            TarifaId = 1,
            PrimeraHora = 110m,
            HoraAdicional = 55m,
            TarifaMaximaDiaria = 550m,
            FechaVigenciaDesde = DateTime.UtcNow.Date,
            Activa = true
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/tarifas/1", tarifaActualizada);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}

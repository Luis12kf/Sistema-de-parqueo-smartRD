using System.Net;
using System.Net.Http.Json;
using SmartParkApi.Models;

namespace EntornoPrueba.Controllers;

public class TransaccionControllerTests(CustomWebApplicationFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetTransacciones_RetornaOkConLista()
    {
        // Act
        var response = await Client.GetAsync("/api/transacciones");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var transacciones = await response.Content.ReadFromJsonAsync<List<Transaccion>>(JsonOptions);
        Assert.NotNull(transacciones);
        Assert.NotEmpty(transacciones);
    }

    [Fact]
    public async Task GetTransaccion_ConIdExistente_RetornaOk()
    {
        // Act
        var response = await Client.GetAsync("/api/transacciones/1");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var transaccion = await response.Content.ReadFromJsonAsync<Transaccion>(JsonOptions);
        Assert.NotNull(transaccion);
        Assert.Equal(1, transaccion.TransaccionId);
        Assert.Equal(150.00m, transaccion.Monto);
    }

    [Fact]
    public async Task GetTransaccion_ConIdInexistente_RetornaNotFound()
    {
        // Act
        var response = await Client.GetAsync("/api/transacciones/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostTransaccion_ConDatosValidos_RetornaCreated()
    {
        // Arrange
        var nuevaTransaccion = new Transaccion
        {
            EntradaID = 1,
            TarifaId = 1,
            UsuarioId = 1,
            Monto = 200.00m,
            FechaHora = DateTime.UtcNow
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/transacciones", nuevaTransaccion);

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var creada = await response.Content.ReadFromJsonAsync<Transaccion>(JsonOptions);
        Assert.NotNull(creada);
        Assert.True(creada.TransaccionId > 0);
        Assert.Equal(200.00m, creada.Monto);
    }

    [Fact]
    public async Task PutTransaccion_ConDatosValidos_RetornaNoContent()
    {
        // Arrange
        var transaccionActualizada = new Transaccion
        {
            TransaccionId = 1,
            EntradaID = 1,
            TarifaId = 1,
            UsuarioId = 1,
            Monto = 180.00m,
            FechaHora = DateTime.UtcNow
        };

        // Act
        var response = await Client.PutAsJsonAsync("/api/transacciones/1", transaccionActualizada);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task GetReporte_ConRangoFechas_RetornaOk()
    {
        // Act
        var hoy = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var response = await Client.GetAsync($"/api/transacciones/reporte?inicio={hoy}&fin={hoy}");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var reporte = await response.Content.ReadFromJsonAsync<List<TransaccionReporteDto>>(JsonOptions);
        Assert.NotNull(reporte);
        Assert.NotEmpty(reporte);
    }
}

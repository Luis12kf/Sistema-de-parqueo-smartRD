using SmartParkApi.Models;
using SmartParkApi.Services;

namespace EntornoPrueba.Fakes;

public class TestTarifaService : TarifaService
{
    private readonly List<Tarifa> _tarifas =
    [
        new Tarifa
        {
            TarifaId = 1,
            PrimeraHora = 100m,
            HoraAdicional = 50m,
            TarifaMaximaDiaria = 500m,
            FechaVigenciaDesde = DateTime.UtcNow.Date,
            Activa = true
        }
    ];

    public override Task<IEnumerable<Tarifa>> ObtenerTodasAsync()
    {
        return Task.FromResult<IEnumerable<Tarifa>>(_tarifas);
    }

    public override Task<Tarifa?> ObtenerPorIdAsync(int id)
    {
        var tarifa = _tarifas.FirstOrDefault(t => t.TarifaId == id);
        return Task.FromResult(tarifa);
    }

    public override Task<int> CrearAsync(Tarifa tarifa)
    {
        var nuevoId = _tarifas.Any() ? _tarifas.Max(t => t.TarifaId) + 1 : 1;
        tarifa.TarifaId = nuevoId;
        _tarifas.Add(tarifa);
        return Task.FromResult(nuevoId);
    }

    public override Task<bool> ActualizarAsync(Tarifa tarifa)
    {
        var index = _tarifas.FindIndex(t => t.TarifaId == tarifa.TarifaId);
        if (index == -1) return Task.FromResult(false);

        _tarifas[index] = tarifa;
        return Task.FromResult(true);
    }
}

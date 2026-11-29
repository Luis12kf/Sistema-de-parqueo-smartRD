using SmartParkApi.Models;
using SmartParkApi.Services;

namespace EntornoPrueba.Fakes;

public class TestRegistraSalidaService : RegistraSalidaService
{
    private readonly List<RegistraSalida> _salidas =
    [
        new RegistraSalida
        {
            SalidaID = 1,
            EntradaID = 1,
            HoraSalidad = DateTime.UtcNow
        }
    ];

    public override Task<IEnumerable<RegistraSalida>> ObtenerTodasAsync()
    {
        return Task.FromResult<IEnumerable<RegistraSalida>>(_salidas);
    }

    public override Task<RegistraSalida?> ObtenerPorIdAsync(int id)
    {
        var salida = _salidas.FirstOrDefault(s => s.SalidaID == id);
        return Task.FromResult(salida);
    }

    public override Task<int> CrearAsync(RegistraSalida salida)
    {
        var nuevoId = _salidas.Any() ? _salidas.Max(s => s.SalidaID) + 1 : 1;
        salida.SalidaID = nuevoId;
        _salidas.Add(salida);
        return Task.FromResult(nuevoId);
    }
}

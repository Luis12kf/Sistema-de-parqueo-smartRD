using SmartParkApi.Models;
using SmartParkApi.Servicios;

namespace EntornoPrueba.Fakes;

public class TestRegistraEntradaService : RegistraEntradaService
{
    private readonly List<RegistraEntrada> _entradas =
    [
        new RegistraEntrada
        {
            EntradaID = 1,
            EspacioID = 1,
            HoraEntrada = DateTime.UtcNow.AddHours(-1),
            NombreCliente = "Carlos Ramirez",
            Placa = "A123456",
            Estado = true
        }
    ];

    public override Task<IEnumerable<RegistraEntrada>> ObtenerTodasAsync()
    {
        return Task.FromResult<IEnumerable<RegistraEntrada>>(_entradas.Where(e => e.Estado == true).ToList());
    }

    public override Task<RegistraEntrada?> ObtenerPorIdAsync(int id)
    {
        var entrada = _entradas.FirstOrDefault(e => e.EntradaID == id);
        return Task.FromResult(entrada);
    }

    public override Task<int> CrearAsync(RegistraEntrada entrada)
    {
        var nuevoId = _entradas.Any() ? _entradas.Max(e => e.EntradaID) + 1 : 1;
        entrada.EntradaID = nuevoId;
        _entradas.Add(entrada);
        return Task.FromResult(nuevoId);
    }

    public override Task<bool> ActualizarEstadoAsync(int entradaId, bool estado)
    {
        var entrada = _entradas.FirstOrDefault(e => e.EntradaID == entradaId);
        if (entrada == null) return Task.FromResult(false);

        entrada.Estado = estado;
        return Task.FromResult(true);
    }
}

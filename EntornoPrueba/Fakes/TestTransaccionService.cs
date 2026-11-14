using SmartParkApi.Models;
using SmartParkApi.Servicios;

namespace EntornoPrueba.Fakes;

public class TestTransaccionService : TransaccionService
{
    private readonly List<Transaccion> _transacciones =
    [
        new Transaccion
        {
            TransaccionId = 1,
            EntradaID = 1,
            TarifaId = 1,
            UsuarioId = 1,
            Monto = 150.00m,
            FechaHora = DateTime.UtcNow
        }
    ];

    public override Task<IEnumerable<Transaccion>> ObtenerTodasAsync()
    {
        return Task.FromResult<IEnumerable<Transaccion>>(_transacciones);
    }

    public override Task<Transaccion?> ObtenerPorIdAsync(int id)
    {
        var transaccion = _transacciones.FirstOrDefault(t => t.TransaccionId == id);
        return Task.FromResult(transaccion);
    }

    public override Task<int> CrearAsync(Transaccion transaccion)
    {
        var nuevoId = _transacciones.Any() ? _transacciones.Max(t => t.TransaccionId) + 1 : 1;
        transaccion.TransaccionId = nuevoId;
        _transacciones.Add(transaccion);
        return Task.FromResult(nuevoId);
    }

    public override Task<bool> ActualizarAsync(Transaccion transaccion)
    {
        var index = _transacciones.FindIndex(t => t.TransaccionId == transaccion.TransaccionId);
        if (index == -1) return Task.FromResult(false);

        _transacciones[index] = transaccion;
        return Task.FromResult(true);
    }

    public override Task<IEnumerable<TransaccionReporteDto>> ObtenerReporteAsync(DateTime inicio, DateTime fin)
    {
        var reporte = _transacciones
            .Where(t => t.FechaHora.Date >= inicio.Date && t.FechaHora.Date <= fin.Date)
            .Select(t => new TransaccionReporteDto
            {
                TransaccionId = t.TransaccionId,
                FechaHora = t.FechaHora,
                Placa = "A123456",
                MinutosEstadia = 60,
                Monto = t.Monto
            });

        return Task.FromResult(reporte);
    }
}

using SmartParkApi.Models;
using SmartParkApi.Servicios;

namespace EntornoPrueba.Fakes;

public class TestEspacioService : EspacioService
{
    private readonly List<Espacio> _espacios =
    [
        new Espacio
        {
            EspacioId = 1,
            Numero = 101,
            NivelId = 1,
            Estado = "Disponible"
        },
        new Espacio
        {
            EspacioId = 2,
            Numero = 102,
            NivelId = 1,
            Estado = "Ocupado"
        }
    ];

    public override Task<IEnumerable<Espacio>> ObtenerTodosAsync()
    {
        return Task.FromResult<IEnumerable<Espacio>>(_espacios);
    }

    public override Task<Espacio?> ObtenerPorIdAsync(int id)
    {
        var espacio = _espacios.FirstOrDefault(e => e.EspacioId == id);
        return Task.FromResult(espacio);
    }

    public override Task<bool> ActualizarAsync(Espacio espacio)
    {
        var index = _espacios.FindIndex(e => e.EspacioId == espacio.EspacioId);
        if (index == -1) return Task.FromResult(false);

        _espacios[index] = espacio;
        return Task.FromResult(true);
    }
}

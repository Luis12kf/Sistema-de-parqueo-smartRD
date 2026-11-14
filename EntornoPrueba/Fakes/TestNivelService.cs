using SmartParkApi.Models;
using SmartParkApi.Services;

namespace EntornoPrueba.Fakes;

public class TestNivelService : NivelService
{
    private readonly List<Nivel> _niveles =
    [
        new Nivel
        {
            NivelId = 1,
            Nombre = "Piso 1",
            Capacidad = 50
        },
        new Nivel
        {
            NivelId = 2,
            Nombre = "Piso 2",
            Capacidad = 40
        }
    ];

    public override Task<IEnumerable<Nivel>> ObtenerTodosAsync()
    {
        return Task.FromResult<IEnumerable<Nivel>>(_niveles);
    }

    public override Task<Nivel?> ObtenerPorIdAsync(int id)
    {
        var nivel = _niveles.FirstOrDefault(n => n.NivelId == id);
        return Task.FromResult(nivel);
    }
}

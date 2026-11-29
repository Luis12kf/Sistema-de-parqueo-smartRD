using SmartParkApi.Models;
using SmartParkApi.Services;

namespace EntornoPrueba.Fakes;

public class TestUsuarioService : UsuarioService
{
    private readonly List<Usuario> _usuarios =
    [
        new Usuario
        {
            UsuarioID = 1,
            NombreUsuario = "admin",
            NombreCompleto = "Administrador General",
            ContrasenaHash = "admin123",
            Rol = "Admin",
            Activo = true
        },
        new Usuario
        {
            UsuarioID = 2,
            NombreUsuario = "operador1",
            NombreCompleto = "Juan Perez",
            ContrasenaHash = "pass123",
            Rol = "Operador",
            Activo = true
        }
    ];

    public override Task<IEnumerable<Usuario>> ObtenerTodosAsync()
    {
        return Task.FromResult<IEnumerable<Usuario>>(_usuarios);
    }

    public override Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        var usuario = _usuarios.FirstOrDefault(u => u.UsuarioID == id);
        return Task.FromResult(usuario);
    }

    public override Task<int> CrearAsync(Usuario usuario)
    {
        var nuevoId = _usuarios.Any() ? _usuarios.Max(u => u.UsuarioID) + 1 : 1;
        usuario.UsuarioID = nuevoId;
        _usuarios.Add(usuario);
        return Task.FromResult(nuevoId);
    }
}

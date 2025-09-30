using ConsoleApp6.Interfaces;

namespace ConsoleApp6.Models;

public class RepositorioUsuario : IReporisory<Usuario>
{
    private List<Usuario> usuarios = new List<Usuario>();
    
    
    public void agregar(Usuario entidad)
    {
        usuarios.Add(entidad);
        Console.WriteLine("Usuario agregado");
    }

    public IEnumerable<Usuario> obtener()
    {
        return usuarios;
    }
}
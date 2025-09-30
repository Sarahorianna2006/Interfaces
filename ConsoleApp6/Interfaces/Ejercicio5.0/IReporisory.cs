namespace ConsoleApp6.Interfaces;

public interface IReporisory<T>
{
    void agregar(T entidad);
    IEnumerable<T> obtener();
}
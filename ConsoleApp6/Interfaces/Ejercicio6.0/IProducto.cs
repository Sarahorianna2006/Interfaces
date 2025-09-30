namespace ConsoleApp6.Interfaces.Ejercicio6._0;

public interface IProducto<T>
{
    void Crear(T entidad);
    IEnumerable<T> Listar();
}
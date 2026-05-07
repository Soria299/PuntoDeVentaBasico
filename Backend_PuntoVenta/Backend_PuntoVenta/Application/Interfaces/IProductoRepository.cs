using Backend_PuntoVenta.Domain.Entities;

namespace Backend_PuntoVenta.Aplication.Interfaces
{
    public interface IProductoRepository
    {
        List<Producto> GetAll();
        List<Producto> Buscar(string filtro);
        Producto GetById(int id);
    }
}
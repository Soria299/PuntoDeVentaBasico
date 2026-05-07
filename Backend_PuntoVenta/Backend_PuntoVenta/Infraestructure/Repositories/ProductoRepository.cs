using Backend_PuntoVenta.Domain.Entities;
using Backend_PuntoVenta.Infrastructure.Data;
using Backend_PuntoVenta.Aplication.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend_PuntoVenta.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly PuntoVentaContext _context;

        public ProductoRepository(PuntoVentaContext context)
        {
            _context = context;
        }

        public List<Producto> GetAll()
        {
            return _context.Productos
                .Include(p => p.Categoria)
                .ToList();
        }

        public List<Producto> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return GetAll();

            filtro = filtro.ToLower();

            return _context.Productos
                .Include(p => p.Categoria)
                .Where(p =>
                    p.Id.ToString().Contains(filtro) ||
                    p.Nombre.ToLower().Contains(filtro) ||
                    p.Precio.ToString().Contains(filtro) ||
                    p.Stock.ToString().Contains(filtro) ||
                    (p.Categoria != null && p.Categoria.Nombre.ToLower().Contains(filtro))
                )
                .ToList();
        }

        public Producto GetById(int id)
        {
            return _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefault(p => p.Id == id);
        }
    }
}
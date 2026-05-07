using Backend_PuntoVenta.Domain.Entities;
using Backend_PuntoVenta.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend_PuntoVenta.Infrastructure.Repositories
{
    public class FacturaRepository
    {
        private readonly PuntoVentaContext _context;

        public FacturaRepository(PuntoVentaContext context)
        {
            _context = context;
        }

        public void Guardar(Factura factura)
        {
            _context.Facturas.Add(factura);

            // GARANTIZA QUE SE GUARDE EL STOCK 
            _context.SaveChanges();
        }

        public List<Factura> GetAll()
        {
            return _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalle)
                    .ThenInclude(d => d.Producto)
                .ToList();
        }

        public Factura GetById(int id)
        {
            return _context.Facturas
                .Include(f => f.Cliente)
                .Include(f => f.Detalle)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefault(f => f.Id == id);
        }
    }
}
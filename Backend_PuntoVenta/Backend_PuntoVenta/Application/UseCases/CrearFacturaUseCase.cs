using Backend_PuntoVenta.Domain.Entities;
using Backend_PuntoVenta.Aplication.Interfaces;

namespace Backend_PuntoVenta.Aplication.UseCases
{
    public class CrearFacturaUseCase
    {
        private readonly IProductoRepository _productoRepo;

        public CrearFacturaUseCase(IProductoRepository productoRepo)
        {
            _productoRepo = productoRepo;
        }

        public void Ejecutar(Factura factura)
        {
            if (factura == null)
                throw new Exception("Factura inválida");

            if (factura.Detalle == null || factura.Detalle.Count == 0)
                throw new Exception("Debe agregar productos");

            if (factura.ClienteId == null)
                throw new Exception("Debe seleccionar un cliente");

            decimal subtotal = 0;
            var productosUsados = new HashSet<int>();

            foreach (var d in factura.Detalle)
            {
                if (!productosUsados.Add(d.ProductoId))
                    throw new Exception("Producto repetido");

                if (d.Cantidad <= 0)
                    throw new Exception("Cantidad inválida");

                var producto = _productoRepo.GetById(d.ProductoId);

                if (producto == null)
                    throw new Exception("Producto no existe");

                if (d.Cantidad > producto.Stock)
                    throw new Exception("Stock insuficiente");

                d.Nombre = producto.Nombre;
                d.Precio = producto.Precio;
                d.Producto = null;

                subtotal += d.Precio * d.Cantidad;

                producto.Stock -= d.Cantidad;
            }

            var ivaValor = subtotal * factura.Iva / 100;

            factura.Total = subtotal + ivaValor;
            factura.Fecha = DateTime.Now;
        }
    }
}
using Backend_PuntoVenta.Domain.Entities;
using Backend_PuntoVenta.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend_PuntoVenta.Infrastructure.Repositories
{
    public class ClienteRepository
    {
        private readonly PuntoVentaContext _context;

        public ClienteRepository(PuntoVentaContext context)
        {
            _context = context;
        }

        public List<Cliente> GetAll()
        {
            return _context.Clientes.ToList();
        }

        public List<Cliente> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return GetAll();

            filtro = filtro.ToLower();

            return _context.Clientes
                .Where(c =>

                    c.Id.ToString().Contains(filtro) ||
                    (c.Nombre != null && c.Nombre.ToLower().Contains(filtro)) ||

                    (c.Apellido != null && c.Apellido.ToLower().Contains(filtro)) ||

                    (c.Telefono != null && c.Telefono.Contains(filtro)) ||

                    (c.Correo != null && c.Correo.ToLower().Contains(filtro)) ||

                    (c.Direccion != null && c.Direccion.ToLower().Contains(filtro))
                )
                .ToList();
        }

        public Cliente GetById(int id)
        {
            return _context.Clientes
                .FirstOrDefault(c => c.Id == id);
        }

        // INSERTAR
        public void Insert(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        // ACTUALIZAR
        public void Update(Cliente cliente)
        {
            var existente = _context.Clientes.Find(cliente.Id);

            if (existente == null) return;

            existente.Nombre = cliente.Nombre;
            existente.Apellido = cliente.Apellido;
            existente.Telefono = cliente.Telefono;
            existente.Direccion = cliente.Direccion;
            existente.Correo = cliente.Correo;

            _context.SaveChanges();
        }

        // ELIMINAR
        public void Delete(int id)
        {
            var tieneFacturas = _context.Facturas.Any(f => f.ClienteId == id);

            if (tieneFacturas)
                throw new Exception("No se puede eliminar, el cliente tiene facturas");

            var cliente = _context.Clientes.Find(id);

            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }

        public bool ExisteCorreoEditar(int id, string correo)
        {
            return _context.Clientes
                .Any(c => c.Id != id &&
                          c.Correo.ToLower() == correo.ToLower());
        }
    }
}
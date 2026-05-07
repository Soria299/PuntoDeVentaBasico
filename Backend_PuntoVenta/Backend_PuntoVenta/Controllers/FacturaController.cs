using Backend_PuntoVenta.Aplication.UseCases;
using Backend_PuntoVenta.Domain.Entities;
using Backend_PuntoVenta.Infrastructure.Repositories;
using Backend_PuntoVenta.Utils;
using Microsoft.AspNetCore.Mvc;

namespace Backend_PuntoVenta.Controllers
{
    [ApiController]
    [Route("api/factura")]
    public class FacturaController : ControllerBase
    {
        private readonly CrearFacturaUseCase _useCase;
        private readonly FacturaRepository _repo;

        public FacturaController(CrearFacturaUseCase useCase, FacturaRepository repo)
        {
            _useCase = useCase;
            _repo = repo;
        }

        // CREAR FACTURA
        [HttpPost]
        public IActionResult Crear(Factura factura)
        {
            try
            {
                _useCase.Ejecutar(factura);
                _repo.Guardar(factura);
                return Ok(factura);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // LISTAR FACTURAS (HISTORIAL)
        [HttpGet]
        public IActionResult GetAll()
        {
            var lista = _repo.GetAll();

            var resultado = lista.Select(f => new
            {
                id = f.Id,
                clienteNombre = f.Cliente != null
                    ? f.Cliente.Nombre + " " + f.Cliente.Apellido
                    : "SIN CLIENTE",
                clienteId = f.Cliente?.Id,
                total = f.Total,
                fecha = f.Fecha.ToString("dd/MM/yyyy")
            });

            return Ok(resultado);
        }

        // DETALLE FACTURA
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var f = _repo.GetById(id);

            if (f == null)
                return NotFound("Factura no encontrada");

            return Ok(new
            {
                id = f.Id,
                fecha = f.Fecha.ToString("dd/MM/yyyy"),
                iva = f.Iva,

                cliente = f.Cliente == null ? null : new
                {
                    id = f.Cliente.Id,
                    nombre = f.Cliente.Nombre,
                    apellido = f.Cliente.Apellido,
                    telefono = f.Cliente.Telefono,
                    direccion = f.Cliente.Direccion,
                    correo = f.Cliente.Correo
                },

                detalle = f.Detalle.Select(d => new
                {
                    productoId = d.ProductoId,
                    nombre = d.Nombre,
                    precio = d.Precio,
                    cantidad = d.Cantidad
                })
            });
        }

        // BUSCAR FACTURAS
        [HttpGet("buscar")]
        public IActionResult BuscarFacturas(string filtro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtro))
                    return Ok(new List<object>());

                filtro = filtro.ToLower();

                var lista = _repo.GetAll()
                    .Where(f =>
                        // Buscar por ID factura
                        f.Id.ToString().Contains(filtro)

                        // Buscar por fecha
                        || f.Fecha.ToString("dd/MM/yyyy").Contains(filtro)

                        // Buscar por cliente 
                        || (f.Cliente != null &&
                            (
                                f.Cliente.Id.ToString().Contains(filtro) ||
                                f.Cliente.Nombre.ToLower().Contains(filtro) ||
                                f.Cliente.Apellido.ToLower().Contains(filtro) ||
                                f.Cliente.Telefono.ToLower().Contains(filtro)
                            )
                        )
                    )
                    .Select(f => new
                    {
                        id = f.Id,
                        clienteNombre = f.Cliente != null
                            ? f.Cliente.Nombre + " " + f.Cliente.Apellido
                            : "SIN CLIENTE",
                        clienteId = f.Cliente?.Id,
                        total = f.Total,
                        fecha = f.Fecha.ToString("dd/MM/yyyy")
                    })
                    .ToList();

                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
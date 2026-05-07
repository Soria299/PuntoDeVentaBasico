using Backend_PuntoVenta.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend_PuntoVenta.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteRepository _repo;

        public ClientesController(ClienteRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("buscar")]
        public IActionResult Buscar(string filtro)
        {
            return Ok(_repo.Buscar(filtro));
        }

        // CREAR
        [HttpPost]
        public IActionResult Crear([FromBody] Cliente cliente)
        {
            if (_repo.ExisteCorreo(cliente.Correo))
            {
                return BadRequest("Ya existe un cliente con ese correo.");
            }

            _repo.Insert(cliente);

            return Ok(cliente);
        }

        // ACTUALIZAR 
        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, [FromBody] Cliente cliente)
        {
            if (cliente == null || id != cliente.Id)
                return BadRequest("Datos inválidos");

            _repo.Update(cliente);

            return Ok(cliente);
        }

        // ELIMINAR
        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            _repo.Delete(id);
            return Ok();
        }
    }

}
using Backend_PuntoVenta.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend_PuntoVenta.Controllers
{
    [ApiController]
    [Route("api/productos")]
    public class ProductosController : ControllerBase
    {
        private readonly ProductoRepository _repo;

        public ProductosController(ProductoRepository repo)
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
    }
}
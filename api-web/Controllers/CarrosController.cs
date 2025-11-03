using api_web.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace api_web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CarrosController(AppDbContext context) 
        {
            _context = context;
        }

        // GET: api/<CarrosController>
        [HttpGet]
        public IActionResult BuscarCarros()
        {
            var carros = _context.Carros.ToList();
            return Ok(carros);
        }

        // GET api/<CarrosController>/5
        [HttpGet("{id}")]
        public IActionResult BuscarCarrosPorID(int id)
        {
            var carro = _context.Carros.Find(id);

            if(carro == null)
            {
                return BadRequest("Carro não encontrado!");
            }

            return Ok(carro);
        }

        // POST api/<CarrosController>
        [HttpPost]
        public IActionResult InserirCarro([FromBody] Models.Carro carroModel)
        {
            if(carroModel == null)
            {
                return BadRequest("Ocorreu um erro na solicitação!");
            }
            _context.Carros.Add(carroModel);
            _context.SaveChanges();

            return CreatedAtAction(nameof(BuscarCarrosPorID), new { id = carroModel.Id }, carroModel);
        }

        // PUT api/<CarrosController>/5
        [HttpPut("{id}")]
        public IActionResult EditarCarro(int id, [FromBody] Models.Carro carroModel)
        {
            var carro = _context.Carros.Find(id);
            
            if(carro == null)
            {
                return NotFound("Carro não encontrado!");
            }

            carro.Modelo = carroModel.Modelo;
            carro.Marca = carroModel.Marca;
            carro.Cor = carroModel.Cor;
            carro.Ano = carroModel.Ano;
            carro.Valor = carroModel.Valor;

            _context.Carros.Update(carro);
            _context.SaveChanges();

            return Ok("Carro editado com sucesso!");
        }

        // DELETE api/<CarrosController>/5
        [HttpDelete("{id}")]
        public IActionResult DeletarCarro(int id)
        {
            var carro = _context.Carros.Find(id);
            if(carro == null) 
            { 
                return NotFound("Carro não encontrado!");
            }
            
            _context.Carros.Remove(carro);
            _context.SaveChanges();

            return Ok("Carro deletado com sucesso!");
        }
    }
}

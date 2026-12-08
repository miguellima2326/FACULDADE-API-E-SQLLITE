using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("api/jogos")]
    public class JogosController : ControllerBase
    {
        private readonly IJogoService _jogoService;

        public JogosController(IJogoService jogoService)
        {
            _jogoService = jogoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_jogoService.GetAll());
        }

        [HttpGet("ativos")]
        public IActionResult GetAtivos()
        {
            return Ok(_jogoService.GetAtivos());
        }

        [HttpGet("genero/{genero}")]
        public IActionResult GetByGenero(string genero)
        {
            return Ok(_jogoService.GetByGenero(genero));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var jogo = _jogoService.GetById(id);
            if (jogo == null)
            {
                return NotFound("Jogo não encontrado.");
            }
            return Ok(jogo);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Jogo jogo)
        {
            if (!_jogoService.Add(jogo))
            {
                return Conflict("Já existe um jogo com esse título.");
            }
            return CreatedAtAction(nameof(GetById), new { id = jogo.Id }, jogo);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Jogo jogo)
        {
            if (_jogoService.GetById(id) == null)
            {
                return NotFound("Jogo não encontrado.");
            }

            jogo.Id = id;
            if (!_jogoService.Update(jogo))
            {
                return Conflict("Já existe um jogo com esse título.");
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_jogoService.GetById(id) == null)
            {
                return NotFound("Jogo não encontrado.");
            }

            _jogoService.Delete(id);
            return NoContent();
        }
    }
}

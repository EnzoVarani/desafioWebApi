using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalasController : ControllerBase
    {
        private static List<Sala> salas = new List<Sala>
        {
            new Sala { Id = 1, Numero = "101", Bloco = "A", Capacidade = 50, Disponivel = true },
            new Sala { Id = 2, Numero = "203", Bloco = "B", Capacidade = 30, Disponivel = false },
            new Sala { Id = 3, Numero = "LabInf", Bloco = "C", Capacidade = 25, Disponivel = true }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Sala>> GetSalas() => Ok(salas);

        [HttpGet("{id}")]
        public ActionResult<Sala> GetSala(int id)
        {
            var sala = salas.FirstOrDefault(s => s.Id == id);
            if (sala == null) return NotFound();
            return Ok(sala);
        }

        [HttpPost]
        public ActionResult<Sala> PostSala(Sala novaSala)
        {
            novaSala.Id = proximoId++;
            salas.Add(novaSala);
            return CreatedAtAction(nameof(GetSala), new { id = novaSala.Id }, novaSala);
        }

        [HttpPut("{id}")]
        public IActionResult PutSala(int id, Sala salaAtualizada)
        {
            var sala = salas.FirstOrDefault(s => s.Id == id);
            if (sala == null) return NotFound();

            sala.Numero = salaAtualizada.Numero;
            sala.Bloco = salaAtualizada.Bloco;
            sala.Capacidade = salaAtualizada.Capacidade;
            sala.Disponivel = salaAtualizada.Disponivel;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteSala(int id)
        {
            var sala = salas.FirstOrDefault(s => s.Id == id);
            if (sala == null) return NotFound();
            salas.Remove(sala);
            return NoContent();
        }

        [HttpGet("buscar-numero")]
        public ActionResult<IEnumerable<Sala>> BuscarPorNumero([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(salas.Where(s => s.Numero != null && s.Numero.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-bloco")]
        public ActionResult<IEnumerable<Sala>> BuscarPorBloco([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(salas.Where(s => s.Bloco != null && s.Bloco.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
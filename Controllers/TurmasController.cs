using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TurmasController : ControllerBase
    {
        private static List<Turma> turmas = new List<Turma>
        {
            new Turma { Id = 1, Codigo = "ES01", Periodo = "2024.1", Vagas = 40, Ativa = true },
            new Turma { Id = 2, Codigo = "CC01", Periodo = "2024.1", Vagas = 35, Ativa = true },
            new Turma { Id = 3, Codigo = "ES02", Periodo = "2023.2", Vagas = 40, Ativa = false }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Turma>> GetTurmas() => Ok(turmas);

        [HttpGet("{id}")]
        public ActionResult<Turma> GetTurma(int id)
        {
            var turma = turmas.FirstOrDefault(t => t.Id == id);
            if (turma == null) return NotFound();
            return Ok(turma);
        }

        [HttpPost]
        public ActionResult<Turma> PostTurma(Turma novaTurma)
        {
            novaTurma.Id = proximoId++;
            turmas.Add(novaTurma);
            return CreatedAtAction(nameof(GetTurma), new { id = novaTurma.Id }, novaTurma);
        }

        [HttpPut("{id}")]
        public IActionResult PutTurma(int id, Turma turmaAtualizada)
        {
            var turma = turmas.FirstOrDefault(t => t.Id == id);
            if (turma == null) return NotFound();

            turma.Codigo = turmaAtualizada.Codigo;
            turma.Periodo = turmaAtualizada.Periodo;
            turma.Vagas = turmaAtualizada.Vagas;
            turma.Ativa = turmaAtualizada.Ativa;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTurma(int id)
        {
            var turma = turmas.FirstOrDefault(t => t.Id == id);
            if (turma == null) return NotFound();
            turmas.Remove(turma);
            return NoContent();
        }

        [HttpGet("buscar-codigo")]
        public ActionResult<IEnumerable<Turma>> BuscarPorCodigo([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(turmas.Where(t => t.Codigo != null && t.Codigo.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-periodo")]
        public ActionResult<IEnumerable<Turma>> BuscarPorPeriodo([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(turmas.Where(t => t.Periodo != null && t.Periodo.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
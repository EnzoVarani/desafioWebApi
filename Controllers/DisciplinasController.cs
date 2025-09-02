using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisciplinasController : ControllerBase
    {
        private static List<Disciplina> disciplinas = new List<Disciplina>
        {
            new Disciplina { Id = 1, Nome = "Cálculo I", CargaHoraria = 90, Curso = "Engenharia de Software", Ativa = true },
            new Disciplina { Id = 2, Nome = "Algoritmos", CargaHoraria = 120, Curso = "Ciência da Computação", Ativa = true },
            new Disciplina { Id = 3, Nome = "Banco de Dados", CargaHoraria = 90, Curso = "Engenharia de Software", Ativa = false }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Disciplina>> GetDisciplinas() => Ok(disciplinas);

        [HttpGet("{id}")]
        public ActionResult<Disciplina> GetDisciplina(int id)
        {
            var disciplina = disciplinas.FirstOrDefault(d => d.Id == id);
            if (disciplina == null) return NotFound();
            return Ok(disciplina);
        }

        [HttpPost]
        public ActionResult<Disciplina> PostDisciplina(Disciplina novaDisciplina)
        {
            novaDisciplina.Id = proximoId++;
            disciplinas.Add(novaDisciplina);
            return CreatedAtAction(nameof(GetDisciplina), new { id = novaDisciplina.Id }, novaDisciplina);
        }

        [HttpPut("{id}")]
        public IActionResult PutDisciplina(int id, Disciplina disciplinaAtualizada)
        {
            var disciplina = disciplinas.FirstOrDefault(d => d.Id == id);
            if (disciplina == null) return NotFound();

            disciplina.Nome = disciplinaAtualizada.Nome;
            disciplina.CargaHoraria = disciplinaAtualizada.CargaHoraria;
            disciplina.Curso = disciplinaAtualizada.Curso;
            disciplina.Ativa = disciplinaAtualizada.Ativa;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDisciplina(int id)
        {
            var disciplina = disciplinas.FirstOrDefault(d => d.Id == id);
            if (disciplina == null) return NotFound();
            disciplinas.Remove(disciplina);
            return NoContent();
        }

        [HttpGet("buscar-nome")]
        public ActionResult<IEnumerable<Disciplina>> BuscarPorNome([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(disciplinas.Where(d => d.Nome != null && d.Nome.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-curso")]
        public ActionResult<IEnumerable<Disciplina>> BuscarPorCurso([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(disciplinas.Where(d => d.Curso != null && d.Curso.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
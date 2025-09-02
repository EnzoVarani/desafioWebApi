using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessoresController : ControllerBase
    {
        private static List<Professor> professores = new List<Professor>
        {
            new Professor { Id = 1, Nome = "Dr. Ricardo", Email = "ricardo@email.com", Titulacao = "Doutorado", Ativo = true },
            new Professor { Id = 2, Nome = "Dra. Ana", Email = "ana@email.com", Titulacao = "Doutorado", Ativo = true },
            new Professor { Id = 3, Nome = "Msc. Pedro", Email = "pedro@email.com", Titulacao = "Mestrado", Ativo = false }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Professor>> GetProfessores() => Ok(professores);

        [HttpGet("{id}")]
        public ActionResult<Professor> GetProfessor(int id)
        {
            var professor = professores.FirstOrDefault(p => p.Id == id);
            if (professor == null) return NotFound();
            return Ok(professor);
        }

        [HttpPost]
        public ActionResult<Professor> PostProfessor(Professor novoProfessor)
        {
            novoProfessor.Id = proximoId++;
            professores.Add(novoProfessor);
            return CreatedAtAction(nameof(GetProfessor), new { id = novoProfessor.Id }, novoProfessor);
        }

        [HttpPut("{id}")]
        public IActionResult PutProfessor(int id, Professor professorAtualizado)
        {
            var professor = professores.FirstOrDefault(p => p.Id == id);
            if (professor == null) return NotFound();

            professor.Nome = professorAtualizado.Nome;
            professor.Email = professorAtualizado.Email;
            professor.Titulacao = professorAtualizado.Titulacao;
            professor.Ativo = professorAtualizado.Ativo;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProfessor(int id)
        {
            var professor = professores.FirstOrDefault(p => p.Id == id);
            if (professor == null) return NotFound();
            professores.Remove(professor);
            return NoContent();
        }

        [HttpGet("buscar-nome")]
        public ActionResult<IEnumerable<Professor>> BuscarPorNome([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(professores.Where(p => p.Nome != null && p.Nome.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-titulacao")]
        public ActionResult<IEnumerable<Professor>> BuscarPorTitulacao([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(professores.Where(p => p.Titulacao != null && p.Titulacao.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
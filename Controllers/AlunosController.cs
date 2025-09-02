using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunosController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>
        {
            new Aluno { Id = 1, Nome = "João Silva", Matricula = "2021001", Curso = "Engenharia de Software", Ativo = true, AnoIngresso = 2021 },
            new Aluno { Id = 2, Nome = "Maria Oliveira", Matricula = "2022002", Curso = "Ciência da Computação", Ativo = true, AnoIngresso = 2022 },
            new Aluno { Id = 3, Nome = "Carlos Pereira", Matricula = "2020003", Curso = "Engenharia de Software", Ativo = false, AnoIngresso = 2020 }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Aluno>> GetAlunos() => Ok(alunos);

        [HttpGet("{id}")]
        public ActionResult<Aluno> GetAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null) return NotFound();
            return Ok(aluno);
        }

        [HttpPost]
        public ActionResult<Aluno> PostAluno(Aluno novoAluno)
        {
            novoAluno.Id = proximoId++;
            alunos.Add(novoAluno);
            return CreatedAtAction(nameof(GetAluno), new { id = novoAluno.Id }, novoAluno);
        }

        [HttpPut("{id}")]
        public IActionResult PutAluno(int id, Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null) return NotFound();

            aluno.Nome = alunoAtualizado.Nome;
            aluno.Matricula = alunoAtualizado.Matricula;
            aluno.Curso = alunoAtualizado.Curso;
            aluno.Ativo = alunoAtualizado.Ativo;
            aluno.AnoIngresso = alunoAtualizado.AnoIngresso;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null) return NotFound();
            alunos.Remove(aluno);
            return NoContent();
        }

        [HttpGet("buscar-nome")]
        public ActionResult<IEnumerable<Aluno>> BuscarPorNome([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(alunos.Where(a => a.Nome != null && a.Nome.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-curso")]
        public ActionResult<IEnumerable<Aluno>> BuscarPorCurso([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(alunos.Where(a => a.Curso != null && a.Curso.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
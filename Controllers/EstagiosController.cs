using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstagiosController : ControllerBase
    {
        private static List<Estagio> estagios = new List<Estagio>
        {
            new Estagio { Id = 1, Empresa = "TechCorp", Aluno = "João Silva", CargaHoraria = 30, Remunerado = true },
            new Estagio { Id = 2, Empresa = "InovaSoft", Aluno = "Maria Oliveira", CargaHoraria = 20, Remunerado = true },
            new Estagio { Id = 3, Empresa = "DevHouse", Aluno = "Pedro Santos", CargaHoraria = 30, Remunerado = false }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Estagio>> GetEstagios() => Ok(estagios);

        [HttpGet("{id}")]
        public ActionResult<Estagio> GetEstagio(int id)
        {
            var estagio = estagios.FirstOrDefault(e => e.Id == id);
            if (estagio == null) return NotFound();
            return Ok(estagio);
        }

        [HttpPost]
        public ActionResult<Estagio> PostEstagio(Estagio novoEstagio)
        {
            novoEstagio.Id = proximoId++;
            estagios.Add(novoEstagio);
            return CreatedAtAction(nameof(GetEstagio), new { id = novoEstagio.Id }, novoEstagio);
        }

        [HttpPut("{id}")]
        public IActionResult PutEstagio(int id, Estagio estagioAtualizado)
        {
            var estagio = estagios.FirstOrDefault(e => e.Id == id);
            if (estagio == null) return NotFound();

            estagio.Empresa = estagioAtualizado.Empresa;
            estagio.Aluno = estagioAtualizado.Aluno;
            estagio.CargaHoraria = estagioAtualizado.CargaHoraria;
            estagio.Remunerado = estagioAtualizado.Remunerado;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEstagio(int id)
        {
            var estagio = estagios.FirstOrDefault(e => e.Id == id);
            if (estagio == null) return NotFound();
            estagios.Remove(estagio);
            return NoContent();
        }

        [HttpGet("buscar-empresa")]
        public ActionResult<IEnumerable<Estagio>> BuscarPorEmpresa([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(estagios.Where(e => e.Empresa != null && e.Empresa.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-aluno")]
        public ActionResult<IEnumerable<Estagio>> BuscarPorAluno([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(estagios.Where(e => e.Aluno != null && e.Aluno.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
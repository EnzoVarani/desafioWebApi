using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipamentosController : ControllerBase
    {
        private static List<Equipamento> equipamentos = new List<Equipamento>
        {
            new Equipamento { Id = 1, Nome = "Projetor Dell", Patrimonio = "12345", Setor = "TI", EmUso = true },
            new Equipamento { Id = 2, Nome = "Notebook HP", Patrimonio = "67890", Setor = "Secretaria", EmUso = false },
            new Equipamento { Id = 3, Nome = "Impressora HP", Patrimonio = "54321", Setor = "TI", EmUso = true }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Equipamento>> GetEquipamentos() => Ok(equipamentos);

        [HttpGet("{id}")]
        public ActionResult<Equipamento> GetEquipamento(int id)
        {
            var equipamento = equipamentos.FirstOrDefault(e => e.Id == id);
            if (equipamento == null) return NotFound();
            return Ok(equipamento);
        }

        [HttpPost]
        public ActionResult<Equipamento> PostEquipamento(Equipamento novoEquipamento)
        {
            novoEquipamento.Id = proximoId++;
            equipamentos.Add(novoEquipamento);
            return CreatedAtAction(nameof(GetEquipamento), new { id = novoEquipamento.Id }, novoEquipamento);
        }

        [HttpPut("{id}")]
        public IActionResult PutEquipamento(int id, Equipamento equipamentoAtualizado)
        {
            var equipamento = equipamentos.FirstOrDefault(e => e.Id == id);
            if (equipamento == null) return NotFound();

            equipamento.Nome = equipamentoAtualizado.Nome;
            equipamento.Patrimonio = equipamentoAtualizado.Patrimonio;
            equipamento.Setor = equipamentoAtualizado.Setor;
            equipamento.EmUso = equipamentoAtualizado.EmUso;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEquipamento(int id)
        {
            var equipamento = equipamentos.FirstOrDefault(e => e.Id == id);
            if (equipamento == null) return NotFound();
            equipamentos.Remove(equipamento);
            return NoContent();
        }

        [HttpGet("buscar-nome")]
        public ActionResult<IEnumerable<Equipamento>> BuscarPorNome([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(equipamentos.Where(e => e.Nome != null && e.Nome.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-patrimonio")]
        public ActionResult<IEnumerable<Equipamento>> BuscarPorPatrimonio([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(equipamentos.Where(e => e.Patrimonio != null && e.Patrimonio.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
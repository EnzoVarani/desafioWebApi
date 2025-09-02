using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace MinhaBibliotecaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicacoesController : ControllerBase
    {
        private static List<Publicacao> publicacoes = new List<Publicacao>
        {
            new Publicacao { Id = 1, Titulo = "IA em Educação", Tipo = "Artigo", Ano = 2023, AutorPrincipal = "Dr. Ricardo" },
            new Publicacao { Id = 2, Titulo = "Redes Neurais Convolucionais", Tipo = "Tese", Ano = 2022, AutorPrincipal = "Dra. Ana" },
            new Publicacao { Id = 3, Titulo = "Desenvolvimento Ágil", Tipo = "Artigo", Ano = 2024, AutorPrincipal = "Msc. Pedro" }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Publicacao>> GetPublicacoes() => Ok(publicacoes);

        [HttpGet("{id}")]
        public ActionResult<Publicacao> GetPublicacao(int id)
        {
            var publicacao = publicacoes.FirstOrDefault(p => p.Id == id);
            if (publicacao == null) return NotFound();
            return Ok(publicacao);
        }

        [HttpPost]
        public ActionResult<Publicacao> PostPublicacao(Publicacao novaPublicacao)
        {
            novaPublicacao.Id = proximoId++;
            publicacoes.Add(novaPublicacao);
            return CreatedAtAction(nameof(GetPublicacao), new { id = novaPublicacao.Id }, novaPublicacao);
        }

        [HttpPut("{id}")]
        public IActionResult PutPublicacao(int id, Publicacao publicacaoAtualizada)
        {
            var publicacao = publicacoes.FirstOrDefault(p => p.Id == id);
            if (publicacao == null) return NotFound();

            publicacao.Titulo = publicacaoAtualizada.Titulo;
            publicacao.Tipo = publicacaoAtualizada.Tipo;
            publicacao.Ano = publicacaoAtualizada.Ano;
            publicacao.AutorPrincipal = publicacaoAtualizada.AutorPrincipal;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePublicacao(int id)
        {
            var publicacao = publicacoes.FirstOrDefault(p => p.Id == id);
            if (publicacao == null) return NotFound();
            publicacoes.Remove(publicacao);
            return NoContent();
        }

        [HttpGet("buscar-titulo")]
        public ActionResult<IEnumerable<Publicacao>> BuscarPorTitulo([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(publicacoes.Where(p => p.Titulo != null && p.Titulo.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-autor")]
        public ActionResult<IEnumerable<Publicacao>> BuscarPorAutor([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(publicacoes.Where(p => p.AutorPrincipal != null && p.AutorPrincipal.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
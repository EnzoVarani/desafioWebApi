using Microsoft.AspNetCore.Mvc;
using desafioWebApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace desafioWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmesController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>
        {
            new Filme { Id = 1, Titulo = "Pulp Fiction", Diretor = "Quentin Tarantino", Ano = 1994, Nota = 8.9, Genero = "Crime" },
            new Filme { Id = 2, Titulo = "O Poderoso Chefão", Diretor = "Francis Ford Coppola", Ano = 1972, Nota = 9.2, Genero = "Crime" },
            new Filme { Id = 3, Titulo = "Batman: O Cavaleiro das Trevas", Diretor = "Christopher Nolan", Ano = 2008, Nota = 9.0, Genero = "Ação" }
        };
        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Filme>> GetFilmes() => Ok(filmes);

        [HttpGet("{id}")]
        public ActionResult<Filme> GetFilme(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null) return NotFound();
            return Ok(filme);
        }

        [HttpPost]
        public ActionResult<Filme> PostFilme(Filme novoFilme)
        {
            novoFilme.Id = proximoId++;
            filmes.Add(novoFilme);
            return CreatedAtAction(nameof(GetFilme), new { id = novoFilme.Id }, novoFilme);
        }

        [HttpPut("{id}")]
        public IActionResult PutFilme(int id, Filme filmeAtualizado)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null) return NotFound();

            filme.Titulo = filmeAtualizado.Titulo;
            filme.Diretor = filmeAtualizado.Diretor;
            filme.Ano = filmeAtualizado.Ano;
            filme.Nota = filmeAtualizado.Nota;
            filme.Genero = filmeAtualizado.Genero;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFilme(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);
            if (filme == null) return NotFound();
            filmes.Remove(filme);
            return NoContent();
        }

        [HttpGet("buscar-titulo")]
        public ActionResult<IEnumerable<Filme>> BuscarPorTitulo([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(filmes.Where(f => f.Titulo != null && f.Titulo.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }

        [HttpGet("buscar-diretor")]
        public ActionResult<IEnumerable<Filme>> BuscarPorDiretor([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q)) return BadRequest();
            return Ok(filmes.Where(f => f.Diretor != null && f.Diretor.Contains(q, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}

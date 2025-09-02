using desafioWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace desafioWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>
        {
            new Livro { Id = 1, Titulo = "O Senhor dos Anéis", Autor = "J.R.R. Tolkien", Ano = 1954, Disponivel = true },
            new Livro { Id = 2, Titulo = "O Hobbit", Autor = "J.R.R. Tolkien", Ano = 1937, Disponivel = false },
            new Livro { Id = 3, Titulo = "Crônicas de Nárnia", Autor = "C.S. Lewis", Ano = 1950, Disponivel = true }
        };

        private static int proximoId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Livro>> GetLivros()
        {
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public ActionResult<Livro> GetLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null)
            {
                return NotFound();
            }
            return Ok(livro);
        }

        [HttpPost]
        public ActionResult<Livro> PostLivro(Livro novoLivro)
        {
            novoLivro.Id = proximoId++;
            livros.Add(novoLivro);
            return CreatedAtAction(nameof(GetLivro), new { id = novoLivro.Id }, novoLivro);
        }

        [HttpPut("{id}")]
        public IActionResult PutLivro(int id, Livro livroAtualizado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null)
            {
                return NotFound();
            }

            livro.Titulo = livroAtualizado.Titulo;
            livro.Autor = livroAtualizado.Autor;
            livro.Ano = livroAtualizado.Ano;
            livro.Disponivel = livroAtualizado.Disponivel;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null)
            {
                return NotFound();
            }
            livros.Remove(livro);
            return NoContent();
        }

        [HttpGet("buscar-titulo")]
        public ActionResult<IEnumerable<Livro>> BuscarPorTitulo([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return BadRequest("O parâmetro de busca 'q' não pode ser vazio.");
            }
            var resultado = livros.Where(l => l.Titulo != null && l.Titulo.Contains(q, StringComparison.OrdinalIgnoreCase));
            return Ok(resultado);
        }

        [HttpGet("buscar-autor")]
        public ActionResult<IEnumerable<Livro>> BuscarPorAutor([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return BadRequest("O parâmetro de busca 'q' não pode ser vazio.");
            }
            var resultado = livros.Where(l => l.Autor != null && l.Autor.Contains(q, StringComparison.OrdinalIgnoreCase));
            return Ok(resultado);
        }
    }
}
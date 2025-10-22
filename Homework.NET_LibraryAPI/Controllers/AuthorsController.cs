using Homework.NET_LibraryAPI.Repositories.Interfaces;
using Homework.NET_LibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homework.NET_LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly ILibraryRepository _repo;
        public AuthorsController(ILibraryRepository repository)
        {
            _repo = repository;
        }

        [HttpGet]
        public IActionResult GetAllAuthors()
        {
            return Ok(_repo.GetAllAuthors());
        }

        [HttpGet("{id}")]
        public IActionResult GetAuthorById(int id)
        {
            var author = _repo.GetAuthorById(id);
            if (author != null)
            {
                return Ok(author);
            }
            return NotFound($"Автора с  ID: {id} не существует");
        }

        [HttpPost]
        public IActionResult AddAuthor(Author author)
        {
            var createdAuthor = _repo.CreateAuthor(author);
            return CreatedAtAction(nameof(GetAuthorById), new { id = createdAuthor.Id }, createdAuthor);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAuthor(int id, Author author)
        {
            author.Id = id;
            var existsAuthor = _repo.GetAuthorById(id);
            if (existsAuthor != null)
            {
                    _repo.UpdateAuthor(author);
                    return Ok();
            }
            return NotFound($"Автора с  ID: {id} не существует");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAuthor(int id)
        {
            if (_repo.GetAuthorById(id) != null)
            {
                _repo.DeleteAuthor(id);
                return Ok();
            }
            return NotFound($"Автора с  ID: {id} не существует");
        }
    }
}

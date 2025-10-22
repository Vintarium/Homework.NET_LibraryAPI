using Homework.NET_LibraryAPI.Models;
using Homework.NET_LibraryAPI.Repositories.Interfaces;
using Homework.NET_LibraryAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Homework.NET_LibraryAPI.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly ILibraryRepository _repo;

        public BooksController(ILibraryRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(_repo.GetAllBooks());
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _repo.GetBookById(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            if (AuthorExists(book.AuthorId))
            {
                var createdBook = _repo.CreateBook(book);
                return CreatedAtAction(nameof(GetBookById), new { id = createdBook.Id }, createdBook);
            }
            return BadRequest($"Автора с ID {book.AuthorId} не существует.");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book book)
        {
            book.Id = id;
            if (AuthorExists(book.AuthorId))
            {
               var updateOperationWithBook = _repo.UpdateBook(book);
                if (updateOperationWithBook)
                {
                    return NoContent();
                }
                return NotFound($"Книги с ID: {id} не существует");
            }
            return BadRequest($"Автора с ID {book.AuthorId} не существует.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {

            var bookExists = _repo.DeleteBook(id);
            if (bookExists)
            {
                return NoContent();
            }
                return NotFound();
        }

        private bool AuthorExists(int authorId)
        {
            return _repo.GetAuthorById(authorId) != null;
        }
    }
}
using Homework.NET_LibraryAPI.Models;
using Homework.NET_LibraryAPI.Repositories.Interfaces;

namespace Homework.NET_LibraryAPI.Repositories
{
    public class InMemoryRepository : ILibraryRepository
    {
        private readonly List<Author> _authors = new List<Author>();
        private readonly List<Book> _books = new List<Book>();
        private int _authorCountId = 1;
        private int _bookCountId = 1;

        public Author CreateAuthor(Author author)
        {
            author.Id = _authorCountId;
            _authorCountId++;
            _authors.Add(author);
            return author;
        }
        public Book CreateBook(Book book)
        {
            book.Id = _bookCountId;
            _bookCountId++;
            _books.Add(book);
            return book;
        }
        public bool DeleteAuthor(int id)
        {
            var author = GetAuthorById(id);
            if (author != null)
            {
                _authors.Remove(author);
                return true;
            }
            return false;

        }
        public bool DeleteBook(int id)
        {
            var book = GetBookById(id);
            if (book != null)
            {
                _books.Remove(book);
                return true;
            }
            return false;
        }
        public List<Author> GetAllAuthors()
        {
            return _authors;
        }
        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public Author? GetAuthorById(int id)
        {
            var author = _authors.FirstOrDefault(author => author.Id == id);
            return author;
        }

        public Book? GetBookById(int id)
        {
            var book = _books.FirstOrDefault(book => book.Id == id);
            return book;
        }

        public bool UpdateAuthor(Author author)
        {
            var existsAuthor = GetAuthorById(author.Id);
            if (existsAuthor != null)
            {
                existsAuthor.Name = author.Name;
                existsAuthor.DateOfBirth = author.DateOfBirth;
                return true;
            }
            return false;
        }

        public bool UpdateBook(Book book)
        {
            var existingBook = GetBookById(book.Id);
            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.PublishedYear = book.PublishedYear;
                existingBook.AuthorId = book.AuthorId;
                return true;
            }
            return false;
        }
    }
}

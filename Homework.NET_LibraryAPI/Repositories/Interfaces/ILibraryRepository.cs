using Homework.NET_LibraryAPI.Models;

namespace Homework.NET_LibraryAPI.Repositories.Interfaces
{
    public interface ILibraryRepository
    {
        List<Author> GetAllAuthors();
        Author? GetAuthorById(int id);
        Author CreateAuthor(Author author);
        bool UpdateAuthor(Author author);
        bool DeleteAuthor(int id);

        List<Book> GetAllBooks();
        Book? GetBookById(int id);
        Book CreateBook(Book book);
        bool UpdateBook(Book book);
        bool DeleteBook(int id);
    }
}

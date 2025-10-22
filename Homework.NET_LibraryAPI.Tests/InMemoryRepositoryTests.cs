using Homework.NET_LibraryAPI.Models;
using Homework.NET_LibraryAPI.Repositories;
using Xunit;

namespace Homework.NET_LibraryAPI.Tests
{
    public class InMemoryRepositoryTests
    {
        [Fact]
        public void CreateAuthor_Should_Add_Author_To_List_And_Assign_Id()
        {
            // ARRANGE
            var repo = new InMemoryRepository();
            var newAuthor = new Author { Name = "Тестовый Автор", DateOfBirth = 1990 };

            // ACT
            var createdAuthor = repo.CreateAuthor(newAuthor);

            // ASSERT
            Assert.Equal(1, createdAuthor.Id);
            Assert.Equal("Тестовый Автор", createdAuthor.Name);
            var allAuthors = repo.GetAllAuthors();
            Assert.Single(allAuthors);

        }

        [Theory]
        [InlineData(1, "Автор 1", true)] 
        [InlineData(2, "Автор 2", true)]
        [InlineData(999, null, false)]
        public void GetAuthorById_Should_Return_Correct_Result(int idToFind, string? expectedName, bool shouldExist)
        {
            // ARRANGE
            var repo = new InMemoryRepository();
            repo.CreateAuthor(new Author { Name = "Автор 1" });
            repo.CreateAuthor(new Author { Name = "Автор 2" });

            // ACT
            var foundAuthor = repo.GetAuthorById(idToFind);

            // ASSERT
            if (shouldExist)
            {
                Assert.NotNull(foundAuthor);
                Assert.Equal(idToFind, foundAuthor.Id);
                Assert.Equal(expectedName, foundAuthor.Name);
            }
            else
            {
                Assert.Null(foundAuthor);
            }
        }

        [Fact]
        public void UpdateAuthor_Should_Return_False_When_Not_Found()
        {
            // ARRANGE
            var repo = new InMemoryRepository();
            var authorToUpdate = new Author { Id = 999, Name = "Призрак" };

            // ACT
            var result = repo.UpdateAuthor(authorToUpdate);

            // ASSERT
            Assert.False(result);
        }
    }
}
using BookService.Models;
using BookService.Repos.Interface;

namespace BookService.GraphQL;

public class BookQueries
{
    public Task<IEnumerable<Book>> GetBooks([Service] IBookRepository repository) =>
        repository.GetAllBooksAsync();

    public Task<Book?> GetBookById(int id, [Service] IBookRepository repository) =>
        repository.GetBookByIdAsync(id);
}
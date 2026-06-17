using BookService.Models;
using BookService.Repos.Interface;

namespace BookService.GraphQL;

public class BookMutations
{
    public async Task<Book> AddBook(AddBookInput input, [Service] IBookRepository repository)
    {
        var book = new Book
        {
            Title = input.Title,
            Author = input.Author,
            Isbn = input.Isbn,
            PublishedYear = input.PublishedYear,
            Genre = input.Genre,
            IsAvailable = input.IsAvailable,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await repository.AddBookAsync(book);
    }

    public async Task<Book?> UpdateBook(UpdateBookInput input, [Service] IBookRepository repository)
    {
        var existingBook = await repository.GetBookByIdAsync(input.Id);
        if (existingBook is null)
        {
            return null;
        }

        existingBook.Title = input.Title;
        existingBook.Author = input.Author;
        existingBook.Isbn = input.Isbn;
        existingBook.PublishedYear = input.PublishedYear;
        existingBook.Genre = input.Genre;
        existingBook.IsAvailable = input.IsAvailable;
        existingBook.UpdatedAt = DateTime.UtcNow;

        return await repository.UpdateBookAsync(existingBook);
    }

    public Task<bool> DeleteBook(int id, [Service] IBookRepository repository) =>
        repository.DeleteBookAsync(id);
}

public record AddBookInput(
    string Title,
    string Author,
    string Isbn,
    int PublishedYear,
    string Genre,
    bool IsAvailable);

public record UpdateBookInput(
    int Id,
    string Title,
    string Author,
    string Isbn,
    int PublishedYear,
    string Genre,
    bool IsAvailable);
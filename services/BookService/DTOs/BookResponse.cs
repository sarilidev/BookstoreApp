using BookService.Models;

namespace BookService.DTOs;

public record BookResponse(
    int Id,
    string Title,
    string Author,
    string? CoverUrl,
    decimal Price,
    int StockQuantity
)
{
    public static BookResponse CreateResponse(Book book)
    {
        return new BookResponse(
            book.Id,
            book.Title,
            book.Author,
            book.CoverUrl,
            book.Price,
            book.StockQuantity
        );
    }
}
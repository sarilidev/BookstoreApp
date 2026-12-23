using BookstoreWeb.Models;

namespace BookstoreWeb.Services;

public class CartService
{
    public List<CartItem> Items { get; } = [];

    public decimal Total =>
        Items.Sum(i => i.Book.Price * i.Quantity);

    public void Add(Book book)
    {
        var item = Items.FirstOrDefault(
            i => i.Book.Id == book.Id);

        if (item is null)
        {
            Items.Add(new CartItem { Book = book });
        }
        else
        {
            item.Quantity++;
        }
    }

    public void Remove(int bookId)
    {
        Items.RemoveAll(i => i.Book.Id == bookId);
    }

    public void Clear()
    {
        Items.Clear();
    }
}
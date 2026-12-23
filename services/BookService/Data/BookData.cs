using BookService.Models;

namespace BookService.Data;

// CoverUrl data from https://www.penguin.co.uk
public static class BookData
{
    public static List<Book> Books =>
    [
        new() {
            Title = "Pride and Prejudice",
            Author = "Jane Austen",
            Price = 159m,
            StockQuantity = 150,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141439518%2F9780141439518-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Great Gatsby",
            Author = "F. Scott Fitzgerald",
            Price = 139m,
            StockQuantity = 120,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780099541530%2F9780099541530-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "One Hundred Years of Solitude",
            Author = "Gabriel García Márquez",
            Price = 159m,
            StockQuantity = 110,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241968581%2F9780241968581-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Brave New World",
            Author = "Aldous Huxley",
            Price = 119m,
            StockQuantity = 140,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9781784870140%2F9781784870140-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Crime and Punishment",
            Author = "Fyodor Dostoyevsky",
            Price = 129m,
            StockQuantity = 150,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780140449136%2F9780140449136-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Secret History",
            Author = "Donna Tartt",
            Price = 149m,
            StockQuantity = 90,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241621905%2F9780241621905-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Call of the Wild",
            Author = "Jack London",
            Price = 99m,
            StockQuantity = 80,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241341490%2F9780241341490-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Frankenstein",
            Author = "Mary Shelley",
            Price = 109m,
            StockQuantity = 110,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141973883%2F9780141973883-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Master and Margarita",
            Author = "Mikhail Bulgakov",
            Price = 139m,
            StockQuantity = 140,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780099540946%2F9780099540946-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Iliad",
            Author = "Homer",
            Price = 129m,
            StockQuantity = 180,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780140444445%2F9780140444445-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "War And Peace",
            Author = "Leo Tolstoy",
            Price = 159m,
            StockQuantity = 150,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141959801%2F9780141959801-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Middlemarch",
            Author = "George Eliot",
            Price = 149m,
            StockQuantity = 110,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141439549%2F9780141439549-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Count of Monte Cristo",
            Author = "Alexandre Dumas",
            Price = 189m,
            StockQuantity = 160,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141392462%2F9780141392462-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Grapes of Wrath",
            Author = "John Steinbeck",
            Price = 169m,
            StockQuantity = 130,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141185064%2F9780141185064-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Brothers Karamazov",
            Author = "Fyodor Dostoyevsky",
            Price = 149m,
            StockQuantity = 160,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141915685%2F9780141915685-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "East of Eden",
            Author = "John Steinbeck",
            Price = 159m,
            StockQuantity = 140,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241980354%2F9780241980354-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Ulysses",
            Author = "James Joyce",
            Price = 169m,
            StockQuantity = 120,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9781784877712%2F9781784877712-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "A Tale of Two Cities",
            Author = "Charles Dickens",
            Price = 139m,
            StockQuantity = 140,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141199702%2F9780141199702-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Anna Karenina",
            Author = "Leo Tolstoy",
            Price = 149m,
            StockQuantity = 160,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9781784871956%2F9781784871956-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Don Quixote",
            Author = "Miguel Cervantes",
            Price = 139m,
            StockQuantity = 140,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241347768%2F9780241347768-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Wuthering Heights",
            Author = "Emily Brontë",
            Price = 119m,
            StockQuantity = 130,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141199085%2F9780141199085-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Adventures of Huckleberry Finn",
            Author = "Mark Twain",
            Price = 169m,
            StockQuantity = 130,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780143107323%2F9780143107323-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Sense and Sensibility",
            Author = "Jane Austen",
            Price = 109m,
            StockQuantity = 170,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141439662%2F9780141439662-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Picture of Dorian Gray",
            Author = "Oscar Wilde",
            Price = 109m,
            StockQuantity = 170,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780141199498%2F9780141199498-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Mrs Dalloway",
            Author = "Virginia Woolf",
            Price = 149m,
            StockQuantity = 160,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780099470458%2F9780099470458-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Castle",
            Author = "Franz Kafka",
            Price = 169m,
            StockQuantity = 130,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780241197806%2F9780241197806-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "Little Women",
            Author = "Louisa May Alcott",
            Price = 129m,
            StockQuantity = 100,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780147514011%2F9780147514011-jacket-large.jpg&w=379&q=100"},
        new() {
            Title = "The Lord Of The Rings: The Trilogy",
            Author = "J.R.R. Tolkien",
            Price = 499m,
            StockQuantity = 200,
            CoverUrl = "https://www.penguin.co.uk/_next/image?url=https%3A%2F%2Fcdn.penguin.co.uk%2Fdam-assets%2Fbooks%2F9780563528883%2F9780563528883-jacket-large.jpg&w=599&q=100"},
    ];
}

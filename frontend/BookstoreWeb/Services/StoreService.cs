using BookstoreWeb.Models;
using System.Net.Http.Json;

namespace BookstoreWeb.Services;

public class StoreService
{
    private readonly HttpClient _http;
    private readonly string _booksUrl;
    private readonly string _ordersUrl;


    public StoreService(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _booksUrl = configuration["Api:BooksUrl"] ?? throw new InvalidOperationException("Books API URL is missing.");
        _ordersUrl = configuration["Api:OrdersUrl"] ?? throw new InvalidOperationException("Orders API URL is missing.");
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _http.GetFromJsonAsync<List<Book>>(_booksUrl) ?? [];
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var response = await _http.PostAsJsonAsync(_ordersUrl, request);

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<OrderResponse>())!;
    }

    public async Task<OrderResponse?> GetOrderAsync(int id)
    {
        return await _http.GetFromJsonAsync<OrderResponse>($"{_ordersUrl}/{id}");
    }
}
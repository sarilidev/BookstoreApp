using OrderService.DTOs;
using System.Net;

namespace OrderService.Clients;

public class BookServiceClient
{
    private readonly HttpClient _httpClient;

    public BookServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<BookDetailsResponse?> GetBookAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/books/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BookDetailsResponse>(cancellationToken);
    }
}
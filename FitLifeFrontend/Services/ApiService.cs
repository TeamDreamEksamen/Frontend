using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FitLifeFrontend.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private readonly AuthService _auth;

    public ApiService(HttpClient http, AuthService auth)
    {
        _http = http;
        _auth = auth;
    }

    public async Task<T?> GetAsync<T>(string url)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Get, url);

        using var response = await _http.SendAsync(request);

        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string url,
        TRequest data)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Post, url);

        request.Content = JsonContent.Create(data);

        using var response = await _http.SendAsync(request);

        await EnsureSuccessAsync(response);

        return await response.Content
            .ReadFromJsonAsync<TResponse>();
    }

    public async Task PostAsync<TRequest>(
        string url,
        TRequest data)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Post, url);

        request.Content = JsonContent.Create(data);

        using var response = await _http.SendAsync(request);

        await EnsureSuccessAsync(response);
    }

    public async Task PutAsync<TRequest>(
        string url,
        TRequest data)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Put, url);

        request.Content = JsonContent.Create(data);

        using var response = await _http.SendAsync(request);

        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAsync(string url)
    {
        using var request = await CreateRequestAsync(
            HttpMethod.Delete, url);

        using var response = await _http.SendAsync(request);

        await EnsureSuccessAsync(response);
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(
        HttpMethod method,
        string url)
    {
        var request = new HttpRequestMessage(method, url);

        var token = await _auth.GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var details = await response.Content.ReadAsStringAsync();

        throw response.StatusCode switch
        {
            HttpStatusCode.Unauthorized =>
                new UnauthorizedAccessException(
                    "Din session er udløbet. Log ind igen."),

            HttpStatusCode.Forbidden =>
                new UnauthorizedAccessException(
                    "Du har ikke adgang til disse oplysninger."),

            HttpStatusCode.NotFound =>
                new HttpRequestException(
                    "De ønskede oplysninger blev ikke fundet."),

            _ => new HttpRequestException(
                $"API-fejl ({(int)response.StatusCode}): {details}")
        };
    }
}
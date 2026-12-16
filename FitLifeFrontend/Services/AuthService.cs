using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitLifeFrontend.Authentication;
using FitLifeFrontend.Models;
using Microsoft.JSInterop;

namespace FitLifeFrontend.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _js;
    private readonly JwtAuthenticationStateProvider _authStateProvider;
    private readonly string _identityApiUrl;

    public AuthService(
        HttpClient httpClient,
        IJSRuntime js,
        IConfiguration configuration,
        JwtAuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _js = js;
        _authStateProvider = authStateProvider;

        _identityApiUrl =
            configuration["ApiSettings:IdentityBaseUrl"]
            ?? "/api/identity";
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"{_identityApiUrl}/auth/login", dto);

        await EnsureSuccessAsync(response);

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        if (result == null || string.IsNullOrWhiteSpace(result.Token))
            throw new Exception("Login returnerede ikke et gyldigt token.");

        await SaveSessionAsync(result);

        _authStateProvider.NotifyUserAuthentication();

        return result;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"{_identityApiUrl}/auth/register", dto);

        await EnsureSuccessAsync(response);

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponseDto>();

        if (result == null || string.IsNullOrWhiteSpace(result.Token))
            throw new Exception("Registreringen returnerede ikke et gyldigt token.");

        await SaveSessionAsync(result);

        _authStateProvider.NotifyUserAuthentication();

        return result;
    }

    private async Task SaveSessionAsync(AuthResponseDto result)
    {
        await _js.InvokeVoidAsync(
            "fitlifeAuth.save",
            result.Token,
            result.ExpiresAt.ToString("O"),
            result.FullName,
            result.MedlemId?.ToString() ?? "");
    }

    public async Task<string?> GetTokenAsync()
    {
        return await _js.InvokeAsync<string?>(
            "fitlifeAuth.getToken");
    }

    public async Task LogoutAsync()
    {
        await _js.InvokeVoidAsync("fitlifeAuth.clear");

        _authStateProvider.NotifyUserLogout();
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new Exception("Forkert e-mail eller adgangskode.");

        if (response.StatusCode == HttpStatusCode.Conflict)
            throw new Exception("Der findes allerede en bruger med denne e-mail.");

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            try
            {
                var errors = JsonSerializer.Deserialize<List<string>>(body);

                if (errors?.Count > 0)
                    throw new Exception(string.Join(" ", errors));
            }
            catch (JsonException)
            {
                throw new Exception("Kontrollér de indtastede oplysninger.");
            }
        }

        throw new Exception(
            $"Der opstod en fejl ved kommunikationen med serveren ({(int)response.StatusCode}).");
    }
}
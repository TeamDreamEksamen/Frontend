using FitLifeFrontend.Models;

namespace FitLifeFrontend.Services;

public class HoldService
{
    private readonly ApiService _api;

    public HoldService(ApiService api)
    {
        _api = api;
    }

    public async Task<List<HoldDto>> GetAlleHoldAsync()
    {
        return await _api.GetAsync<List<HoldDto>>(
            "/api/hold") ?? new();
    }

    public async Task<List<HoldDto>> GetMineHoldAsync()
    {
        return await _api.GetAsync<List<HoldDto>>(
            "/api/hold/mine-hold") ?? new();
    }

    public async Task BookHoldAsync(string holdId)
    {
        await _api.PostAsync(
            "/api/hold/book",
            new BookingRequest { HoldId = holdId });
    }

    public async Task AfmeldHoldAsync(string holdId)
    {
        await _api.DeleteAsync(
            $"/api/hold/{Uri.EscapeDataString(holdId)}/afmeld");
    }
}
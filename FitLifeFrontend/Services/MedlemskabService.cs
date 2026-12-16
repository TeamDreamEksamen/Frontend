using FitLifeFrontend.Models;

namespace FitLifeFrontend.Services;

public class MedlemskabService
{
    private readonly ApiService _api;

    public MedlemskabService(ApiService api)
    {
        _api = api;
    }

    public async Task<MedlemskabDto?> GetMedlemAsync(string medlemId)
    {
        return await _api.GetAsync<MedlemskabDto>(
            $"/api/medlemskab/{Uri.EscapeDataString(medlemId)}");
    }

    public async Task OpdaterMedlemAsync(
        string medlemId,
        MedlemskabDto medlem)
    {
        await _api.PutAsync(
            $"/api/medlemskab/{Uri.EscapeDataString(medlemId)}",
            medlem);
    }
}
using FitLifeFrontend.Models;

namespace FitLifeFrontend.Services;

public class ProgressionService
{
    private readonly ApiService _api;

    public ProgressionService(ApiService api)
    {
        _api = api;
    }

    public async Task<List<TraeningsLogDto>> GetLogsAsync(
        string medlemId)
    {
        return await _api.GetAsync<List<TraeningsLogDto>>(
                   $"/api/progression/{Uri.EscapeDataString(medlemId)}/logs")
               ?? new();
    }

    public async Task OpretLogAsync(
        string medlemId,
        OpretTraeningsLogDto log)
    {
        await _api.PostAsync(
            $"/api/progression/{Uri.EscapeDataString(medlemId)}/logs",
            log);
    }
}
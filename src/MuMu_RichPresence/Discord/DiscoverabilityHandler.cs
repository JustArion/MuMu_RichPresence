using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using Dawn.MuMu.RichPresence.Models;
using Polly;
using Polly.Retry;

namespace Dawn.MuMu.RichPresence.Discord;

public class DiscoverabilityHandler
{
    private const int MAX_RETRIES = 3;
    private const string REMOTE_URL = "https://discord.com/api/v9/games/detectable";

    private static readonly JsonSerializerOptions _options = new() { PropertyNamingPolicy =  JsonNamingPolicy.CamelCase };
    private static readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(10) };

    private static readonly AsyncRetryPolicy<DiscoverableRichPresence[]?> _retryPolicy =
        Policy<DiscoverableRichPresence[]?>
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(MAX_RETRIES, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)));

    private readonly FileInfo _detectableInfo;
    private readonly string _tempFilePath; // We're using a string instead of a file info here since file info properties need refreshing, and a temp file is volatile
    private readonly Task _initializationTask;

    internal volatile DiscoverableRichPresence[] _discoverablePresences = [];

    public DiscoverabilityHandler(DirectoryInfo? cacheDirectory = null)
    {
        cacheDirectory ??= new(AppContext.BaseDirectory);
        cacheDirectory.Create();

        _detectableInfo = new(Path.Combine(cacheDirectory.FullName, "detectable.json"));
        _tempFilePath = Path.Combine(cacheDirectory.FullName, "detectable.temp.json");

        _initializationTask = Initialize();
    }

    private async Task Initialize()
    {
        await LoadCache();

        if (_discoverablePresences.Length == 0)
            await RefreshFromRemote(); // On first run we have nothing to show until remote answers
        else
            _ = RefreshFromRemote(); // On subsequent runs we have a cache so we refresh in background
    }

    private async Task LoadCache()
    {
        try
        {
            var ts = Stopwatch.GetTimestamp();
            if (!File.Exists(_detectableInfo.FullName))
                return;

            DiscoverableRichPresence[]? cached;
            await using (var fs = _detectableInfo.OpenRead())
                cached = await JsonSerializer.DeserializeAsync<DiscoverableRichPresence[]>(fs, _options);

            if (cached is { Length: > 0 })
            {
                _discoverablePresences = cached;
                Log.Debug("Read {Count} Official Presences from disk in {Time:F0} ms", cached.Length, Stopwatch.GetElapsedTime(ts).TotalMilliseconds);
            }
        }
        catch (Exception e)
        {
            Log.Warning(e, "Ignoring unreadable detectable.json");
        }
    }

    private async Task RefreshFromRemote()
    {
        try
        {
            var remote = await GetDiscoverablePresencesFromRemote();
            if (remote is null)
                return; // keep whatever we already have; try again next launch

            var local = _discoverablePresences;

            // Keeping local entries protects against remote shrinking its list.
            var merged = local
                .Concat(remote)
                .DistinctBy(x => x.Id)
                .ToArray();
            if (merged.Length == local.Length)
                return;

            _discoverablePresences = merged;
            Log.Debug("Merged {Added} new Official Presences ({Total} total)", merged.Length - local.Length,
                merged.Length);

            await SavePresencesToDisk(merged);
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to refresh Official Presences");
        }
    }

    // This is a bit more safer than directly writing to detectable.json
    // Since the app can exit / crash / the PC powers off during a JSON write, causing corruption
    private async Task SavePresencesToDisk(DiscoverableRichPresence[] presences)
    {
        try
        {
            _detectableInfo.Directory?.Create();
            await File.WriteAllTextAsync(_tempFilePath, JsonSerializer.Serialize(presences, _options));
            File.Move(_tempFilePath, _detectableInfo.FullName, overwrite: true);
            Log.Verbose("Saved Official Presences -> detectable.json");
        }
        catch (Exception e)
        {
            Log.Warning(e, "Failed to save detectable.json");
        }
        finally
        {
            if (File.Exists(_tempFilePath))
                File.Delete(_tempFilePath);
        }
    }

    private static async Task<DiscoverableRichPresence[]?> GetDiscoverablePresencesFromRemote()
    {
        try
        {
            var remote = await _retryPolicy.ExecuteAsync(() => _client.GetFromJsonAsync<DiscoverableRichPresence[]?>(REMOTE_URL, _options));

            if (remote is null)
                Log.Warning("Official Rich Presence endpoint returned no data");

            return remote;
        }
        catch (Exception e)
        {
            Log.Error(e, "Failed to get Official Rich Presence Ids");
            return null;
        }
    }

    public async ValueTask<bool> IsOfficialGame(string appName) => !string.IsNullOrWhiteSpace(await TryGetOfficialApplicationId(appName));

    public async ValueTask<string?> TryGetOfficialApplicationId(string appName)
    {
        try
        {
            await _initializationTask.WaitAsync(TimeSpan.FromSeconds(2));
        }
        catch (TimeoutException)
        {
            Log.Verbose("Abandoning wait, Official Presences did not load in time");
            return null;
        }

        var presences = _discoverablePresences;

        var appId = presences
            .FirstOrDefault(x => string.Equals(x.Name, appName, StringComparison.OrdinalIgnoreCase))?
            .Id;

        // if (appId != null)
        // {
        //     Log.Verbose("Found an Official Presence for Application {ApplicationName} ({ApplicationId})", appName, appId);
        // }
        // else
        //     Log.Verbose("Unable to find an AppId for {ApplicationName}", appName);

        return appId;
    }
}

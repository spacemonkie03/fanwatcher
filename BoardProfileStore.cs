using System.Text.Json;

namespace FanWatcher;

internal sealed class BoardProfileStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly IReadOnlyList<BoardProfile> _profiles;

    private BoardProfileStore(IReadOnlyList<BoardProfile> profiles, string sourceDescription)
    {
        _profiles = profiles;
        SourceDescription = sourceDescription;
    }

    public string SourceDescription { get; }

    public static BoardProfileStore Load()
    {
        var profilePath = Path.Combine(AppContext.BaseDirectory, "boards.json");

        if (File.Exists(profilePath))
        {
            try
            {
                var document = JsonSerializer.Deserialize<BoardProfilesDocument>(File.ReadAllText(profilePath), JsonOptions);
                var profiles = NormalizeProfiles(document);

                if (profiles.Count > 0)
                    return new BoardProfileStore(profiles, Path.GetFileName(profilePath));
            }
            catch
            {
                // Fall back to the baked-in defaults below.
            }
        }

        return new BoardProfileStore(CreateDefaultProfiles(), "built-in defaults");
    }

    public bool HasBoardProfile(string boardName)
    {
        return _profiles.Any(profile => profile.Matches(boardName));
    }

    public bool TryResolveHeaderName(string boardName, string sensorIdentifier, out string headerName)
    {
        foreach (var profile in _profiles)
        {
            if (!profile.Matches(boardName))
                continue;

            if (profile.SensorMappings.TryGetValue(sensorIdentifier, out var resolvedHeaderName) &&
                !string.IsNullOrWhiteSpace(resolvedHeaderName))
            {
                headerName = resolvedHeaderName;
                return true;
            }
        }

        headerName = string.Empty;
        return false;
    }

    private static IReadOnlyList<BoardProfile> NormalizeProfiles(BoardProfilesDocument? document)
    {
        if (document?.Boards == null)
            return [];

        var profiles = new List<BoardProfile>();

        foreach (var board in document.Boards)
        {
            if (board?.BoardNames == null ||
                board.BoardNames.Count == 0 ||
                board.SensorMappings == null ||
                board.SensorMappings.Count == 0)
            {
                continue;
            }

            var boardNames = board.BoardNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (boardNames.Count == 0)
                continue;

            var sensorMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var mapping in board.SensorMappings)
            {
                if (string.IsNullOrWhiteSpace(mapping.Key) || string.IsNullOrWhiteSpace(mapping.Value))
                    continue;

                sensorMappings[mapping.Key.Trim()] = mapping.Value.Trim();
            }

            if (sensorMappings.Count == 0)
                continue;

            profiles.Add(new BoardProfile(
                boardNames,
                ParseMatchMode(board.MatchMode),
                sensorMappings));
        }

        return profiles;
    }

    private static IReadOnlyList<BoardProfile> CreateDefaultProfiles()
    {
        return
        [
            new BoardProfile(
                ["ASUS B650M-AYW WIFI", "B650M-AYW WIFI"],
                BoardMatchMode.Contains,
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["/lpc/nct6799d/fan/0"] = "CHA_FAN1",
                    ["/lpc/nct6799d/control/0"] = "CHA_FAN1",
                    ["/lpc/nct6799d/fan/1"] = "CPU_FAN",
                    ["/lpc/nct6799d/control/1"] = "CPU_FAN",
                    ["/lpc/nct6799d/fan/2"] = "CHA_FAN2",
                    ["/lpc/nct6799d/control/2"] = "CHA_FAN2"
                })
        ];
    }

    private static BoardMatchMode ParseMatchMode(string? matchMode)
    {
        return matchMode?.Equals("exact", StringComparison.OrdinalIgnoreCase) == true
            ? BoardMatchMode.Exact
            : BoardMatchMode.Contains;
    }
}

internal sealed record BoardProfile(
    IReadOnlyList<string> BoardNames,
    BoardMatchMode MatchMode,
    IReadOnlyDictionary<string, string> SensorMappings)
{
    public bool Matches(string detectedBoardName)
    {
        if (string.IsNullOrWhiteSpace(detectedBoardName))
            return false;

        foreach (var boardName in BoardNames)
        {
            if (MatchMode == BoardMatchMode.Exact &&
                string.Equals(detectedBoardName, boardName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (MatchMode == BoardMatchMode.Contains &&
                detectedBoardName.Contains(boardName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}

internal sealed class BoardProfilesDocument
{
    public List<BoardProfileDefinition>? Boards { get; set; }
}

internal sealed class BoardProfileDefinition
{
    public List<string>? BoardNames { get; set; }

    public string? MatchMode { get; set; }

    public Dictionary<string, string>? SensorMappings { get; set; }
}

internal enum BoardMatchMode
{
    Contains,
    Exact
}

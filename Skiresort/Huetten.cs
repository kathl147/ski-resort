using System.Text.Json;
using System.Text.Json.Serialization;

public sealed class HuettenEintrag
{
    [JsonPropertyName("Menü")]
    public string? Menü { get; set; }

    [JsonPropertyName("Preis")]
    public string? Preis { get; set; }

    [JsonPropertyName("Extras")]
    public string? Extras { get; set; }
}

public static class Huetten
{
    private static readonly string CsvPath = FindCsv();

    public static IResult Get()
    {
        string[] lines = File.ReadAllLines(CsvPath);
        var entries = new List<HuettenEintrag>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] fields = lines[i].Split(',');
            if (fields.Length != 3)
                continue;

            entries.Add(new HuettenEintrag
            {
                Menü = fields[0].Trim(),
                Preis = fields[1].Trim(),
                Extras = fields[2].Trim()
            });
        }

        return Results.Json(entries);
    }

    public static async Task<IResult> Post(HttpRequest request)
    {
        HuettenEintrag? entry;

        try
        {
            entry = await JsonSerializer.DeserializeAsync<HuettenEintrag>(
                request.Body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            return Results.BadRequest();
        }

        if (entry is null || entry.Menü is null || entry.Preis is null || entry.Extras is null
            || !IsValid(entry.Menü) || !IsValid(entry.Preis) || !IsValid(entry.Extras))
            return Results.BadRequest();

        string line = string.Join(',', new[]
        {
            entry.Menü!.Trim(),
            entry.Preis!.Trim(),
            entry.Extras!.Trim()
        });

        File.AppendAllText(CsvPath, (File.ReadAllText(CsvPath).EndsWith('\n') ? "" : Environment.NewLine) + line + Environment.NewLine);

        return Results.Created("/huetten", new HuettenEintrag
        {
            Menü = entry.Menü.Trim(),
            Preis = entry.Preis.Trim(),
            Extras = entry.Extras.Trim()
        });
    }

    private static bool IsValid(string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && !value.Contains(';')
            && !value.Contains('\r')
            && !value.Contains('\n');
    }

    private static string FindCsv()
    {
        string[] candidates =
        {
            Path.Combine(Directory.GetCurrentDirectory(), "huetten.csv"),
            Path.Combine(Directory.GetCurrentDirectory(), "Skiresort", "huetten.csv"),
            Path.Combine(AppContext.BaseDirectory, "huetten.csv")
        };

        string? path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
            throw new FileNotFoundException("CSV-Datei nicht gefunden: huetten.csv");

        return path;
    }
}

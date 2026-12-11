using System.Text.Json;
using System.Text.Json.Serialization;

public sealed record HuettenEintrag(
    [property: JsonPropertyName("Menü")] string? Menü,
    [property: JsonPropertyName("Preis")] string? Preis,
    [property: JsonPropertyName("Extras")] string? Extras);

public static class Huetten
{
    private static readonly string CsvPath = Path.Combine(Directory.GetCurrentDirectory(), "huetten.csv");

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

            entries.Add(new HuettenEintrag(
                fields[0].Trim(),
                fields[1].Trim(),
                fields[2].Trim()));
        }

        return Results.Json(entries);
    }

    public static async Task<IResult> Post(HttpRequest request)
    {
        HuettenEintrag? entry;

        try
        {
            entry = await JsonSerializer.DeserializeAsync<HuettenEintrag>(request.Body);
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

        return Results.Created("/huetten", entry with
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
}

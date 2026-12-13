public static class Huetten
{
    private const string CsvPath = "huetten.csv";

    public static IResult Get()
    {
        string[] lines = File.ReadAllLines(CsvPath);
        var meals = new List<object>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] fields = lines[i].Split(',');
            if (fields.Length != 3)
                throw new InvalidDataException($"Ungültiger CSV-Datensatz in Zeile {i + 1}.");

            meals.Add(new
            {
                Menü = fields[0].Trim(),
                Preis = fields[1].Trim(),
                Extras = fields[2].Trim()
            });
        }

        return Results.Ok(meals);
    }

    public static IResult Post(HuettenEintrag? entry)
    {
        if (entry is null
            || !IsValid(entry.Menü)
            || !IsValid(entry.Preis)
            || !IsValid(entry.Extras))
        {
            return Results.BadRequest();
        }

        var savedEntry = new HuettenEintrag(
            entry.Menü!.Trim(),
            entry.Preis!.Trim(),
            entry.Extras!.Trim());
        string line = string.Join(',', savedEntry.Menü, savedEntry.Preis, savedEntry.Extras);
        string prefix = File.ReadAllText(CsvPath).EndsWith('\n') ? "" : Environment.NewLine;
        File.AppendAllText(CsvPath, prefix + line + Environment.NewLine);

        return Results.Created("/huetten", savedEntry);
    }

    private static bool IsValid(string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && !value.Contains(';')
            && !value.Contains('\r')
            && !value.Contains('\n');
    }
}

public record HuettenEintrag(string? Menü, string? Preis, string? Extras);

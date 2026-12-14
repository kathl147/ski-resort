using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult GetPisten()
{
    string[] lines = File.ReadAllLines("pisten.csv");
    var pistes = new List<object>();

    for (int i = 1; i < lines.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(lines[i]))
            continue;

        string[] fields = lines[i].Split(',');
        if (fields.Length != 3)
            throw new InvalidDataException($"Ungültiger Pisten-Datensatz in Zeile {i + 1}.");

        pistes.Add(new
        {
            name = fields[0].Trim(),
            kategorie = fields[1].Trim(),
            laenge_km = fields[2].Trim()
        });
    }

    return Results.Ok(pistes);
}

IResult GetSkiverleih()
{
    string[] lines = File.ReadAllLines("skiverleih_katja.csv");
    var items = new List<object>();

    for (int i = 1; i < lines.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(lines[i]))
            continue;

        string[] fields = lines[i].Split(',');
        if (fields.Length != 4)
            throw new InvalidDataException($"Ungültiger Skiverleih-Datensatz in Zeile {i + 1}.");

        items.Add(new
        {
            artikel = fields[0].Trim(),
            kategorie = fields[1].Trim(),
            preis_pro_stunde = fields[2].Trim(),
            größe = fields[3].Trim()
        });
    }

    return Results.Ok(items);
}

IResult GetHuetten()
{
    string[] lines = File.ReadAllLines("huetten.csv");
    var meals = new List<object>();

    for (int i = 1; i < lines.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(lines[i]))
            continue;

        string[] fields = lines[i].Split(',');
        if (fields.Length != 3)
            throw new InvalidDataException($"Ungültiger Hütten-Datensatz in Zeile {i + 1}.");

        meals.Add(new
        {
            Menü = fields[0].Trim(),
            Preis = fields[1].Trim(),
            Extras = fields[2].Trim()
        });
    }

    return Results.Ok(meals);
}

async Task<IResult> PostHuetten(JsonElement meal, CancellationToken cancellationToken)
{
    if (meal.ValueKind != JsonValueKind.Object ||
        !TryReadHuettenField(meal, "Menü", out string menu) ||
        !TryReadHuettenField(meal, "Preis", out string price) ||
        !TryReadHuettenField(meal, "Extras", out string extras))
    {
        return Results.BadRequest();
    }

    var savedMeal = new
    {
        Menü = menu,
        Preis = price,
        Extras = extras
    };

    string csvLine = $"{menu}, {price}, {extras}{Environment.NewLine}";
    await File.AppendAllTextAsync("huetten.csv", csvLine, cancellationToken);

    return Results.Created("/huetten", savedMeal);
}

bool TryReadHuettenField(JsonElement meal, string fieldName, out string value)
{
    value = string.Empty;

    if (!meal.TryGetProperty(fieldName, out JsonElement field) ||
        field.ValueKind != JsonValueKind.String)
    {
        return false;
    }

    string? text = field.GetString();
    if (string.IsNullOrWhiteSpace(text) || text.IndexOfAny(new[] { ';', '\r', '\n' }) >= 0)
    {
        return false;
    }

    value = text.Trim();
    return true;
}

app.MapGet("/pisten", GetPisten);
app.MapGet("/skiverleih", GetSkiverleih);
app.MapGet("/huetten", GetHuetten);
app.MapPost("/huetten", PostHuetten);
app.Run();

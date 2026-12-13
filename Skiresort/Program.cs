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

app.MapGet("/pisten", GetPisten);
app.MapGet("/skiverleih", GetSkiverleih);
app.MapGet("/huetten", GetHuetten);
app.Run();

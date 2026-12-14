using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

<<<<<<<<< Temporary merge branch 1
Console.WriteLine("Pisten werden geladen...");

string inhalt = File.ReadAllText("C:/Users/Daniela/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/Schule/3ck/APR/Skiresort/ski-resort/Skiresort/pisten.csv");
Console.WriteLine(inhalt);

IResult Pisten()
=========
IResult GetPisten()
>>>>>>>>> Temporary merge branch 2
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

<<<<<<<<< Temporary merge branch 1
IResult PistenAnlegen(JsonElement pisten)
{
    string name = pisten.GetProperty("name").GetString();
    Console.WriteLine(name);
    string kategorie = pisten.GetProperty("kategorie").GetString();
    Console.WriteLine(kategorie);
    int laenge_km = pisten.GetProperty("laenge_km").GetInt16();
    Console.WriteLine(laenge_km);

    string csv_zeile = name + "," + kategorie + "," + laenge_km.ToString();
    File.AppendAllText("C:/Users/Daniela/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/Schule/3ck/APR/Skiresort/ski-resort/Skiresort/pisten.csv", csv_zeile + Environment.NewLine);
    
    return Results.Json(pisten, statusCode: 201);
}
app.MapGet("/", () => "Hello World!");
app.MapGet("/pisten", Pisten);

app.MapPost("/newPiste", PistenAnlegen);

=========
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

IResult PistenAnlegen(JsonElement pisten)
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

async Task<IResult> PostHuetten(HuettenEintrag? meal, CancellationToken cancellationToken)
{
    if (meal is null ||
        UngültigesFeld(meal.Menü) ||
        UngültigesFeld(meal.Preis) ||
        UngültigesFeld(meal.Extras))
    {
        return Results.BadRequest();
    }

    string menu = meal.Menü!.Trim();
    string price = meal.Preis!.Trim();
    string extras = meal.Extras!.Trim();

    await File.AppendAllTextAsync(
        "huetten.csv",
        $"{menu}, {price}, {extras}{Environment.NewLine}",
        cancellationToken);

    return Results.Created("/huetten", new { Menü = menu, Preis = price, Extras = extras });
}

bool UngültigesFeld(string? feld) =>
    string.IsNullOrWhiteSpace(feld) ||
    feld.Contains(';') ||
    feld.Contains('\n') ||
    feld.Contains('\r');

app.MapGet("/pisten", GetPisten);
app.MapGet("/skiverleih", GetSkiverleih);
app.MapGet("/huetten", GetHuetten);
app.MapPost("/huetten", PostHuetten);
>>>>>>>>> Temporary merge branch 2
app.Run();

sealed record HuettenEintrag(string? Menü, string? Preis, string? Extras);

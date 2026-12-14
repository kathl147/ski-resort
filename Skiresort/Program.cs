var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult GetPisten()
{
    string[] lines = File.ReadAllLines("pisten.csv");
    var pistes = new List<object>();

    // Ab Zeile 1 lesen, damit die CSV-Kopfzeile nicht als Datensatz ausgegeben wird.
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

async Task<IResult> PostPisten(PistenEintrag? pisten, CancellationToken cancellationToken)
{
    if (pisten is null ||
        UngültigesFeld(pisten.name) ||
        UngültigesFeld(pisten.kategorie) ||
        UngültigesFeld(pisten.laenge_km))
    {
        return Results.BadRequest();
    }

    string name = pisten.name!.Trim();
    string kategorie = pisten.kategorie!.Trim();
    string laengeKm = pisten.laenge_km!.Trim();
    await AppendCsvRowAsync("pisten.csv", $"{name},{kategorie},{laengeKm}", cancellationToken);

    return Results.Created("/pisten", new { name, kategorie, laenge_km = laengeKm });
}

IResult GetSkiverleih()
{
    string[] lines = File.ReadAllLines("skiverleih_katja.csv");
    var items = new List<object>();

    // Die erste Zeile enthält die Spaltennamen und wird übersprungen.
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

async Task<IResult> PostSkiverleih(SkiverleihEintrag? item, CancellationToken cancellationToken)
{
    if (item is null ||
        UngültigesFeld(item.artikel) ||
        UngültigesFeld(item.kategorie) ||
        UngültigesFeld(item.preis_pro_stunde) ||
        UngültigesFeld(item.größe))
    {
        return Results.BadRequest();
    }

    string artikel = item.artikel!.Trim();
    string kategorie = item.kategorie!.Trim();
    string preis = item.preis_pro_stunde!.Trim();
    string größe = item.größe!.Trim();

    await AppendCsvRowAsync(
        "skiverleih_katja.csv",
        $"{artikel},{kategorie},{preis},{größe}",
        cancellationToken);

    return Results.Created(
        "/skiverleih",
        new { artikel, kategorie, preis_pro_stunde = preis, größe });
}

IResult GetHuetten()
{
    string[] lines = File.ReadAllLines("huetten.csv");
    var meals = new List<object>();

    // Die CSV-Kopfzeile überspringen und nur die Datenzeilen einlesen.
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
    // Alle drei Textfelder müssen befüllt sein und dürfen keine verbotenen Zeichen enthalten.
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

    // Die neue Zeile wird angehängt; vorhandene CSV-Daten bleiben erhalten.
    await AppendCsvRowAsync(
        "huetten.csv",
        $"{menu}, {price}, {extras}",
        cancellationToken);

    // 201 Created bestätigt, dass der neue Datensatz gespeichert wurde.
    return Results.Created("/huetten", new { Menü = menu, Preis = price, Extras = extras });
}

async Task AppendCsvRowAsync(string datei, string zeile, CancellationToken cancellationToken)
{
    string inhalt = await File.ReadAllTextAsync(datei, cancellationToken);
    string trennzeichen = inhalt.Length == 0 ||
        inhalt.EndsWith('\n') ||
        inhalt.EndsWith('\r')
        ? ""
        : Environment.NewLine;

    await File.AppendAllTextAsync(
        datei,
        $"{trennzeichen}{zeile}{Environment.NewLine}",
        cancellationToken);
}

// Leere Werte, Semikolons und Zeilenumbrüche sind laut Angabe ungültig.
bool UngültigesFeld(string? feld) =>
    string.IsNullOrWhiteSpace(feld) ||
    feld.Contains(';') ||
    feld.Contains('\n') ||
    feld.Contains('\r');

// GET liest die Daten; POST hängt einen neuen Hütten-Datensatz an dieselbe CSV an.
app.MapGet("/pisten", GetPisten);
app.MapGet("/skiverleih", GetSkiverleih);
app.MapGet("/huetten", GetHuetten);
app.MapPost("/pisten", PostPisten);
app.MapPost("/skiverleih", PostSkiverleih);
app.MapPost("/huetten", PostHuetten);
app.Run();

sealed record PistenEintrag(string? name, string? kategorie, string? laenge_km);
sealed record SkiverleihEintrag(string? artikel, string? kategorie, string? preis_pro_stunde, string? größe);
sealed record HuettenEintrag(string? Menü, string? Preis, string? Extras);

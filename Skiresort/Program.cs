using System.Globalization;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var pistenCsvPfad = Path.Combine(builder.Environment.ContentRootPath, "pisten.csv");
var skiverleihCsvPfad = Path.Combine(builder.Environment.ContentRootPath, "skiverleih_katja.csv");

app.MapGet("/", () => "Hello World!");
app.MapGet("/pisten", () => CsvLesen(pistenCsvPfad, ','));
app.MapGet("/skiverleih", () => CsvLesen(skiverleihCsvPfad, ','));
app.MapPost("/skiverleih", SkiverleihAnlegen);

app.Run();

IResult CsvLesen(string csvPfad, char trennzeichen)
{
    var zeilen = File.ReadAllLines(csvPfad);
    var kopfzeile = LeseKopfzeile(zeilen, trennzeichen);
    var eintraege = new List<Dictionary<string, object>>();

    for (var i = 1; i < zeilen.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(zeilen[i]))
        {
            continue;
        }

        var werte = zeilen[i].Split(trennzeichen);
        if (werte.Length != kopfzeile.Length)
        {
            throw new InvalidDataException($"CSV-Zeile {i + 1} hat nicht die erwartete Anzahl an Feldern.");
        }

        var eintrag = new Dictionary<string, object>(StringComparer.Ordinal);
        for (var j = 0; j < kopfzeile.Length; j++)
        {
            if (trennzeichen == ',' &&
                kopfzeile[j] == "laenge_km" &&
                int.TryParse(werte[j], NumberStyles.Integer, CultureInfo.InvariantCulture, out var laenge))
            {
                eintrag.Add(kopfzeile[j], laenge);
            }
            else
            {
                eintrag.Add(kopfzeile[j], werte[j]);
            }
        }

        eintraege.Add(eintrag);
    }

    return Results.Ok(eintraege);
}

IResult SkiverleihAnlegen(JsonElement artikel)
{
    var zeilen = File.ReadAllLines(skiverleihCsvPfad);
    var kopfzeile = LeseKopfzeile(zeilen, ',');
    if (artikel.ValueKind != JsonValueKind.Object)
    {
        return Results.BadRequest(new { fehler = "Der Request-Body muss ein JSON-Objekt sein." });
    }

    var angegebeneFelder = new HashSet<string>(StringComparer.Ordinal);
    foreach (var eigenschaft in artikel.EnumerateObject())
    {
        if (!angegebeneFelder.Add(eigenschaft.Name) ||
            !kopfzeile.Contains(eigenschaft.Name, StringComparer.Ordinal))
        {
            return Results.BadRequest(new { fehler = "Die Felder müssen exakt der CSV-Kopfzeile entsprechen." });
        }
    }

    if (angegebeneFelder.Count != kopfzeile.Length)
    {
        return Results.BadRequest(new { fehler = "Alle Felder aus der CSV-Kopfzeile sind erforderlich." });
    }

    var werte = new string[kopfzeile.Length];
    var gespeicherterArtikel = new Dictionary<string, string>(StringComparer.Ordinal);
    for (var i = 0; i < kopfzeile.Length; i++)
    {
        if (!artikel.TryGetProperty(kopfzeile[i], out var eigenschaft) ||
            eigenschaft.ValueKind != JsonValueKind.String)
        {
            return Results.BadRequest(new { fehler = $"Das Feld '{kopfzeile[i]}' muss ein Textwert sein." });
        }

        var wert = eigenschaft.GetString();
        if (string.IsNullOrWhiteSpace(wert) ||
            wert.Contains(',') ||
            wert.Contains(';') ||
            wert.Contains('\r') ||
            wert.Contains('\n'))
        {
            return Results.BadRequest(new { fehler = $"Das Feld '{kopfzeile[i]}' darf nicht leer sein und keine Trennzeichen oder Zeilenumbrüche enthalten." });
        }

        werte[i] = wert;
        gespeicherterArtikel.Add(kopfzeile[i], wert);
    }

    var csvInhalt = File.ReadAllText(skiverleihCsvPfad);
    var zeilenumbruch = csvInhalt.EndsWith('\n') || csvInhalt.EndsWith('\r')
        ? string.Empty
        : Environment.NewLine;
    File.AppendAllText(
        skiverleihCsvPfad,
        zeilenumbruch + string.Join(',', werte) + Environment.NewLine);

    return Results.Created("/skiverleih", gespeicherterArtikel);
}

string[] LeseKopfzeile(string[] zeilen, char trennzeichen)
{
    if (zeilen.Length == 0)
    {
        throw new InvalidDataException("Die CSV-Datei enthält keine Kopfzeile.");
    }

    var kopfzeile = zeilen[0].TrimStart('\uFEFF').Split(trennzeichen);
    if (kopfzeile.Any(string.IsNullOrWhiteSpace) ||
        kopfzeile.Distinct(StringComparer.Ordinal).Count() != kopfzeile.Length)
    {
        throw new InvalidDataException("Die CSV-Datei enthält eine ungültige Kopfzeile.");
    }

    return kopfzeile;
}

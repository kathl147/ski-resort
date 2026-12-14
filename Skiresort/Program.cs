using System.Globalization;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var pistenCsvPfad = Path.Combine(builder.Environment.ContentRootPath, "pisten.csv");
var huettenCsvPfad = Path.Combine(builder.Environment.ContentRootPath, "huetten.csv");
var skiverleihCsvPfad = Path.Combine(builder.Environment.ContentRootPath, "skiverleih_katja.csv");

app.MapGet("/", () => "Hello World!");
app.MapGet("/pisten", () => CsvLesen(pistenCsvPfad, ','));
app.MapPost("/pisten", (JsonElement eintrag) => CsvAnlegen(pistenCsvPfad, ',', "/pisten", eintrag));
app.MapGet("/huetten", () => CsvLesen(huettenCsvPfad, ','));
app.MapPost("/huetten", (JsonElement eintrag) => CsvAnlegen(huettenCsvPfad, ',', "/huetten", eintrag));
app.MapGet("/skiverleih", () => CsvLesen(skiverleihCsvPfad, ','));
app.MapPost("/skiverleih", (JsonElement eintrag) => CsvAnlegen(skiverleihCsvPfad, ',', "/skiverleih", eintrag));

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
            var wert = werte[j].Trim();
            if (kopfzeile[j] == "laenge_km" &&
                int.TryParse(wert, NumberStyles.Integer, CultureInfo.InvariantCulture, out var laenge))
            {
                eintrag.Add(kopfzeile[j], laenge);
            }
            else
            {
                eintrag.Add(kopfzeile[j], wert);
            }
        }

        eintraege.Add(eintrag);
    }

    return Results.Ok(eintraege);
}

IResult CsvAnlegen(string csvPfad, char trennzeichen, string route, JsonElement eintrag)
{
    var zeilen = File.ReadAllLines(csvPfad);
    var kopfzeile = LeseKopfzeile(zeilen, trennzeichen);
    if (eintrag.ValueKind != JsonValueKind.Object)
    {
        return Results.BadRequest(new { fehler = "Der Request-Body muss ein JSON-Objekt sein." });
    }

    var angegebeneFelder = new HashSet<string>(StringComparer.Ordinal);
    foreach (var eigenschaft in eintrag.EnumerateObject())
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
    var gespeicherterEintrag = new Dictionary<string, string>(StringComparer.Ordinal);
    for (var i = 0; i < kopfzeile.Length; i++)
    {
        if (!eintrag.TryGetProperty(kopfzeile[i], out var eigenschaft) ||
            eigenschaft.ValueKind != JsonValueKind.String)
        {
            return Results.BadRequest(new { fehler = $"Das Feld '{kopfzeile[i]}' muss ein Textwert sein." });
        }

        var wert = eigenschaft.GetString();
        if (string.IsNullOrWhiteSpace(wert) ||
            wert.Contains(trennzeichen) ||
            wert.Contains(';') ||
            wert.Contains('\r') ||
            wert.Contains('\n'))
        {
            return Results.BadRequest(new { fehler = $"Das Feld '{kopfzeile[i]}' darf nicht leer sein und keine Trennzeichen oder Zeilenumbrüche enthalten." });
        }

        werte[i] = wert;
        gespeicherterEintrag.Add(kopfzeile[i], wert);
    }

    var csvInhalt = File.ReadAllText(csvPfad);
    var zeilenumbruch = csvInhalt.EndsWith('\n') || csvInhalt.EndsWith('\r')
        ? string.Empty
        : Environment.NewLine;
    File.AppendAllText(
        csvPfad,
        zeilenumbruch + string.Join(trennzeichen, werte) + Environment.NewLine);

    return Results.Created(route, gespeicherterEintrag);
}

string[] LeseKopfzeile(string[] zeilen, char trennzeichen)
{
    if (zeilen.Length == 0)
    {
        throw new InvalidDataException("Die CSV-Datei enthält keine Kopfzeile.");
    }

    var kopfzeile = zeilen[0]
        .TrimStart('\uFEFF')
        .Split(trennzeichen)
        .Select(feld => feld.Trim())
        .ToArray();

    if (kopfzeile.Any(string.IsNullOrWhiteSpace) ||
        kopfzeile.Distinct(StringComparer.Ordinal).Count() != kopfzeile.Length)
    {
        throw new InvalidDataException("Die CSV-Datei enthält eine ungültige Kopfzeile.");
    }

    return kopfzeile;
}

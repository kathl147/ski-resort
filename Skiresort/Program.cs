using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult skiverleih()
{
    string[] inhalt = File.ReadAllLines("C:/Users/WOLFSBERGERKATJA/OneDrive - BHAK Judenburg, BAfEP Judenburg/3. HAK/APR/GitHub/ski-resort/Skiresort/skiverleih_katja.csv");

    Console.WriteLine(inhalt);
    var verleih = new List<object>();

    for (int i = 1; i < inhalt.Length; i++)
    {
        string[] felder = inhalt[i].Split(",");
        Console.WriteLine(felder[0]);

        verleih.Add(new{
            artikel = felder[0],
            kategorie = felder[1],
            preis_pro_stunde = felder[2],
            größe = felder[3]
        });
    }

    return Results.Json(verleih);
}

IResult huetten()
{
    string[] inhalt = File.ReadAllLines("huetten.csv");
    var speisen = new List<object>();

    for (int i = 1; i < inhalt.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(inhalt[i]))
            continue;

        string[] felder = inhalt[i].Split(',');
        speisen.Add(new
        {
            Menü = felder[0].Trim(),
            Preis = felder[1].Trim(),
            Extras = felder[2].Trim()
        });
    }

    return Results.Json(speisen);
}

async Task<IResult> huettenPost(HttpRequest request)
{
    HuettenEintrag? eintrag;

    try
    {
        eintrag = await JsonSerializer.DeserializeAsync<HuettenEintrag>(request.Body);
    }
    catch (JsonException)
    {
        return Results.BadRequest();
    }

    if (eintrag is null || !IstGueltig(eintrag.Menü) || !IstGueltig(eintrag.Preis) || !IstGueltig(eintrag.Extras))
        return Results.BadRequest();

    string line = string.Join(',', new[]
    {
        eintrag.Menü!.Trim(),
        eintrag.Preis!.Trim(),
        eintrag.Extras!.Trim()
    });

    string csvPath = "huetten.csv";
    string prefix = File.ReadAllText(csvPath).EndsWith('\n') ? "" : Environment.NewLine;
    File.AppendAllText(csvPath, prefix + line + Environment.NewLine);

    return Results.Created("/huetten", new
    {
        Menü = eintrag.Menü.Trim(),
        Preis = eintrag.Preis.Trim(),
        Extras = eintrag.Extras.Trim()
    });
}

bool IstGueltig(string? wert)
{
    return !string.IsNullOrWhiteSpace(wert)
        && !wert.Contains(';')
        && !wert.Contains('\r')
        && !wert.Contains('\n');
}

app.MapGet("/skiverleih", skiverleih);
app.MapGet("/huetten", huetten);
app.MapPost("/huetten", huettenPost);

app.Run();

record HuettenEintrag(string? Menü, string? Preis, string? Extras);

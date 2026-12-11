var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult skiverleih()
{
    string csvPath = FindCsv("skiverleih_katja.csv");
    string[] inhalt = File.ReadAllLines(csvPath);
    var verleih = new List<object>();

    for (int i = 1; i < inhalt.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(inhalt[i]))
            continue;

        string[] felder = inhalt[i].Split(',');
        if (felder.Length != 4)
            continue;

        verleih.Add(new{
            artikel = felder[0],
            kategorie = felder[1],
            preis_pro_stunde = felder[2],
            größe = felder[3]
        });
    }

    return Results.Json(verleih);
}

static string FindCsv(string fileName)
{
    string[] candidates =
    {
        Path.Combine(Directory.GetCurrentDirectory(), fileName),
        Path.Combine(Directory.GetCurrentDirectory(), "Skiresort", fileName),
        Path.Combine(AppContext.BaseDirectory, fileName)
    };

    string? path = candidates.FirstOrDefault(File.Exists);
    if (path is null)
        throw new FileNotFoundException($"CSV-Datei nicht gefunden: {fileName}");

    return path;
}

app.MapGet("/skiverleih", skiverleih);
app.MapGet("/huetten", Huetten.Get);
app.MapPost("/huetten", Huetten.Post);

app.Run();

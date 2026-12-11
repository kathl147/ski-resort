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

app.MapGet("/skiverleih", skiverleih);
app.MapGet("/huetten", Huetten.Get);
app.MapPost("/huetten", Huetten.Post);

app.Run();

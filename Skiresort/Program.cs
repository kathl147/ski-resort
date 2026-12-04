using System.Text.Json;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult pisten()
{
    string[] inhalt = File.ReadAllLines("C:/Users/Daniela/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/Schule/3ck/APR/Skiresort/ski-resort/Skiresort/pisten_dani.csv");

    Console.WriteLine(inhalt);
    var piste = new List<object>(); /*in Phython: products =[]*/

    for (int i = 1; i < inhalt.Length; i++)
    {
        string[] felder = inhalt[i].Split(",");
        Console.WriteLine(felder[0]);

        piste.Add(new{
            name = felder[0],
            kategorie = felder[1],
            laenge_km = felder[2]
        });
    }
    return Results.Json(piste);
}

app.MapGet("/", () => "Hello World!");
app.MapGet("/pisten", pisten);
app.Run();

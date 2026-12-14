
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult Pisten()
{
    
    string[] inhalt = File.ReadAllLines("C:/Users/Daniela/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/Schule/3ck/APR/Skiresort/ski-resort/Skiresort/pisten.csv");

    Console.WriteLine(inhalt);
    var pisten = new List<object>(); /*in Phython: pisten =[]*/

    for (int i = 1; i < inhalt.Length; i++)
    {
        string[] felder = inhalt[i].Split(",");
        Console.WriteLine(felder[0]);

        pisten.Add(new {
            name = felder[0],
            kategorie = felder[1],
            laenge_km = felder[2]
        });
    }

    return Results.Json(pisten);
}


app.MapGet("/skiverleih", skiverleih);



app.Run();



using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Console.WriteLine("Pisten werden geladen...");

string inhalt = File.ReadAllText("C:/Users/Daniela/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/Schule/3ck/APR/Skiresort/ski-resort/Skiresort/pisten.csv");
Console.WriteLine(inhalt);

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

app.Run();

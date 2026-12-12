
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult Pisten()
{
    string[] inhalt = File.ReadAllLines("C:/Users/WOLFSBERGERKATJA/OneDrive - BHAK Judenburg, BAfEP Judenburg/3. HAK/APR/GitHub/ski-resort/Skiresort/skiverleih_katja.csv");
    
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

    return Results.Json(verleih);
}

IResult ProduktAnlegen(JsonElement produkt)
{
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    string artikel = produkt.GetProperty("artikel").GetString();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
    Console.WriteLine(artikel);

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    string kategorie = produkt.GetProperty("kategorie").GetString();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
    Console.WriteLine(kategorie);

    int preis_pro_stunde = produkt.GetProperty("preis_pro_stunde").GetInt16();
    Console.WriteLine(preis_pro_stunde);

    int größe = produkt.GetProperty("größe").GetInt16();
    Console.WriteLine(größe);

    string csv_zeile = artikel + "," + kategorie + "," + preis_pro_stunde.ToString() + "," + größe.ToString();
    File.AppendAllText("C:/Users/WOLFSBERGERKATJA/OneDrive - BHAK Judenburg, BAfEP Judenburg/3. HAK/APR/WolfsCoffee/produkte.csv", csv_zeile + Environment.NewLine);

    return Results.Json(produkt, statusCode: 201);
}

app.MapGet("/skiverleih", skiverleih);
app.MapPost("/new", ProduktAnlegen);

app.Run();

    return Results.Json(pisten);
}

app.MapGet("/", () => "Hello World!");
app.MapGet("/pisten", Pisten);
app.Run();

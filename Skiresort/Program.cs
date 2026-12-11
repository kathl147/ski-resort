using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IResult skiverleih()
{
    string[] inhalt = File.ReadAllLines("C:/Users/WOLFSBERGERKATJA/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/GitHub/ski-resort/Skiresort/skiverleih_katja.csv");
    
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



    string csv_zeile = artikel + "," + kategorie + "," + preis_pro_stunde.ToString()+ "," + größe.ToString();
    File.AppendAllText("C:/Users/WOLFSBERGERKATJA/OneDrive - BHAK Judenburg, BAfEP Judenburg/Dokumente/GitHub/ski-resort/Skiresort/skiverleih_katja.csv", csv_zeile + Environment.NewLine);

    return Results.Json(produkt, statusCode: 201);
}

app.MapGet("/skiverleih", skiverleih);
app.MapPost("/new", ProduktAnlegen);


app.Run();

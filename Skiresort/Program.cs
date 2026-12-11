var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "all products");

IResult Huetten()
{
    string[] Inhalt = File.ReadAllLines("C:/Users/Jasmin/OneDrive - BHAK Judenburg, BAfEP Judenburg/3. Schuljahr/APR/Ski-resort/ski-resort/Skiresort/huetten.csv");
    
    Console.WriteLine(Inhalt);
    var huetten = new List<object>();
    //huetten = [] ==in Python

    for(int i = 1; i < Inhalt.Length; i++)
    //inhalt zählt automatisch von 1 bis max. länge der csv
    {
        //inhalt[i] -> eine zeile
        //inhalt[i].split(","), teilt eine zeile in mehrere zellen.
        string[] felder = Inhalt[i].Split(",");
        Console.WriteLine(Inhalt[i]); //gibt nur die erste Spalte aus

        huetten.Add(new {   //neues Objekt erstellen mit {}
            menu = felder[0],
            preis = felder[1],
            extras= felder[2]
        });
    }
    return Results.Json(huetten); //gibt json zurück
}

app.MapGet("/huetten", Huetten);
app.Run();
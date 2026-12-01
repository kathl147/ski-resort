var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/skiverleih", () => "Hello World!");


app.Run();

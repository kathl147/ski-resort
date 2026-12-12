var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

record HuettenEintrag(string? Menü, string? Preis, string? Extras);

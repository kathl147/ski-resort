public static class Huetten
{
    private const string CsvPath = "huetten.csv";

    public static IResult Get()
    {
        string[] lines = File.ReadAllLines(CsvPath);
        var meals = new List<object>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] fields = lines[i].Split(',');
            if (fields.Length != 3)
                throw new InvalidDataException($"Ungültiger CSV-Datensatz in Zeile {i + 1}.");

            meals.Add(new
            {
                Menü = fields[0].Trim(),
                Preis = fields[1].Trim(),
                Extras = fields[2].Trim()
            });
        }

        return Results.Ok(meals);
    }

}

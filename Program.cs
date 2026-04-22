using RoofBlockCalculator;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Render / Docker friendly: bind to the PORT environment variable when present.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    app.Urls.Add($"http://0.0.0.0:{port}");
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/calculate", (VolumeCalculator.DomeBlockInput input) =>
{
    try
    {
        var result = VolumeCalculator.Calculate(input);
        return Results.Ok(result);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();

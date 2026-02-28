using CRUDASPNETCoreWebAPI.Data;
using CRUDASPNETCoreWebAPI.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IDAL, DAL>();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapGet("/api/cert", (IDAL dataServce) =>
{
    var certs = dataServce.ListCertfications();
    return Results.Ok(certs);
});


app.MapGet("/api/certs/{code}", (IDAL dataService, string code) =>
{
    var products = dataService.GetCertfication(code);

    return products != null
                ? Results.Ok(products)
                : Results.NotFound();
});


app.MapPost("/api/certs", async (IDAL dataService, Certification cert) =>
{
    dataService.Save(cert);
    return Results.Created($"/products/{cert.Code}", cert);

});

app.MapPut("/api/certs", async (IDAL dataService, Certification cert) =>
{
    dataService.Update(cert);
    return Results.NoContent();

});


app.MapDelete("/api/certs/{code}", async (string code, IDAL dataService) =>
{
    dataService.Delete(code);
    return Results.NoContent();
});



var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
});

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

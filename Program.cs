using prueba1.Models;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var conexionbd = builder.Configuration.GetConnectionString("DefaultConnection");
var miReglaCORS = "PermitirNEXTJS";


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<DoramasContext>(options => options.UseSqlServer(conexionbd));
builder.Services.AddCors(options =>
{
    options.AddPolicy(name:miReglaCORS, policy =>
    {
        policy.WithOrigins("http://localhost:3000")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(miReglaCORS);

app.MapGet("/users", async (DoramasContext db) =>
{
    var datos = await db.Clientes.ToArrayAsync();
    Console.WriteLine(datos);
    return datos;
});



app.MapGet("/api/usuarios", async (DoramasContext db) =>
{

    var datos = await db.Clientes.Take(10).ToArrayAsync();
    return Results.Ok(datos);
});


app.MapPost("/api/new", async (DoramasContext db, Cliente nuevo) =>
{
    db.Clientes.Add(nuevo);
    await db.SaveChangesAsync();

    return Results.Created($"Se creo el usuario n {nuevo.IdCliente}",nuevo);
});



app.MapGet("user/add", async (DoramasContext db) =>
{
    var cluente_nuevo = new Cliente("Joaquin","Peñaloza","Lapaz");

    db.Clientes.Add(cluente_nuevo);
    await db.SaveChangesAsync();
    return await db.Clientes.ToArrayAsync();
});

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/hola", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    var list = Enumerable.Range(1,5).ToArray();
    Console.WriteLine(list[1]);
    return forecast;
})
.WithName("GetWeatherForecast");


app.MapGet("/api/user", () =>
{
    var saludo = new Saludo("Gabo");
    Console.WriteLine(saludo.edad);
    //var estado = new WeatherForecast(DateTime.Now.AddDays(1),12,)
    return saludo;
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}


record Saludo(String name)
{
    public string saludo => $"hola {name}";
    public int edad => 18;
}

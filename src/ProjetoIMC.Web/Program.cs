using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ProjetoIMC;
using ProjetoIMC.Web.Data;
using ProjetoIMC.Web.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CalculadoraIMC>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=imc.db";
builder.Services.AddDbContext<ImcDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.Configure<RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = true;
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ImcDbContext>();
    db.Database.EnsureCreated();
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (BadHttpRequestException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new ErroResponse(
            "O corpo da requisição JSON é inválido ou contém valores fora do formato esperado.",
            "body",
            ex.InnerException?.GetType().Name ?? nameof(BadHttpRequestException)));
    }
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/imc/calcular", (ImcRequest request, CalculadoraIMC calculadora) =>
{
    try
    {
        var (imc, classificacao) = calculadora.ObterResultadoCompleto(request.Peso, request.Altura);

        return Results.Ok(new ImcResponse(
            request.Peso,
            request.Altura,
            imc,
            classificacao));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new ErroResponse(
            ex.Message,
            ex.ParamName ?? "desconhecido",
            nameof(ArgumentException)));
    }
});

app.MapPost("/api/imc/classificar", (ClassificarRequest request, CalculadoraIMC calculadora) =>
{
    try
    {
        string classificacao = calculadora.ClassificarIMC(request.Imc);
        return Results.Ok(new ClassificarResponse(request.Imc, classificacao));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new ErroResponse(
            ex.Message,
            ex.ParamName ?? "imc",
            nameof(ArgumentException)));
    }
});

app.MapPost("/api/registros", async (CriarRegistroImcRequest request, CalculadoraIMC calculadora, ImcDbContext db) =>
{
    try
    {
        string? nomeNormalizado = NormalizarNomePaciente(request.NomePaciente);
        var (imc, classificacao) = calculadora.ObterResultadoCompleto(request.Peso, request.Altura);

        var registro = new RegistroImc
        {
            NomePaciente = nomeNormalizado,
            Peso = request.Peso,
            Altura = request.Altura,
            Imc = imc,
            Classificacao = classificacao,
            DataCalculoUtc = DateTime.UtcNow
        };

        db.RegistrosImc.Add(registro);
        await db.SaveChangesAsync();

        var response = ToResponse(registro);
        return Results.Created($"/api/registros/{registro.Id}", response);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new ErroResponse(
            ex.Message,
            ex.ParamName ?? "desconhecido",
            nameof(ArgumentException)));
    }
});

app.MapGet("/api/registros", async (string? classificacao, ImcDbContext db) =>
{
    IQueryable<RegistroImc> query = db.RegistrosImc.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(classificacao))
    {
        string filtro = classificacao.Trim().ToLower();
        query = query.Where(r => r.Classificacao.ToLower() == filtro);
    }

    var registros = await query
        .OrderByDescending(r => r.DataCalculoUtc)
        .ThenByDescending(r => r.Id)
        .Select(r => new RegistroImcResponse(
            r.Id,
            r.NomePaciente,
            r.Peso,
            r.Altura,
            r.Imc,
            r.Classificacao,
            r.DataCalculoUtc))
        .ToListAsync();

    return Results.Ok(registros);
});

app.MapGet("/api/registros/{id:int}", async (int id, ImcDbContext db) =>
{
    var registro = await db.RegistrosImc
        .AsNoTracking()
        .FirstOrDefaultAsync(r => r.Id == id);

    if (registro is null)
    {
        return Results.NotFound(new ErroResponse(
            $"Registro de IMC com ID {id} não foi encontrado.",
            nameof(id),
            "KeyNotFoundException"));
    }

    return Results.Ok(ToResponse(registro));
});

app.MapPut("/api/registros/{id:int}", async (int id, AtualizarRegistroImcRequest request, CalculadoraIMC calculadora, ImcDbContext db) =>
{
    var registro = await db.RegistrosImc.FindAsync(id);
    if (registro is null)
    {
        return Results.NotFound(new ErroResponse(
            $"Registro de IMC com ID {id} não foi encontrado.",
            nameof(id),
            "KeyNotFoundException"));
    }

    try
    {
        string? nomeNormalizado = NormalizarNomePaciente(request.NomePaciente);
        var (imc, classificacao) = calculadora.ObterResultadoCompleto(request.Peso, request.Altura);

        registro.NomePaciente = nomeNormalizado;
        registro.Peso = request.Peso;
        registro.Altura = request.Altura;
        registro.Imc = imc;
        registro.Classificacao = classificacao;

        await db.SaveChangesAsync();

        return Results.Ok(ToResponse(registro));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new ErroResponse(
            ex.Message,
            ex.ParamName ?? "desconhecido",
            nameof(ArgumentException)));
    }
});

app.MapDelete("/api/registros/{id:int}", async (int id, ImcDbContext db) =>
{
    var registro = await db.RegistrosImc.FindAsync(id);
    if (registro is null)
    {
        return Results.NotFound(new ErroResponse(
            $"Registro de IMC com ID {id} não foi encontrado.",
            nameof(id),
            "KeyNotFoundException"));
    }

    db.RegistrosImc.Remove(registro);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapGet("/api/registros/resumo", async (ImcDbContext db) =>
{
    var total = await db.RegistrosImc.CountAsync();
    if (total == 0)
    {
        return Results.Ok(new ResumoRegistrosResponse(0, 0.0, new Dictionary<string, int>()));
    }

    var mediaBruta = await db.RegistrosImc.AverageAsync(r => r.Imc);
    var mediaImc = Math.Round(mediaBruta, 2, MidpointRounding.AwayFromZero);

    var porClassificacao = await db.RegistrosImc
        .GroupBy(r => r.Classificacao)
        .Select(g => new { Classificacao = g.Key, Total = g.Count() })
        .ToDictionaryAsync(x => x.Classificacao, x => x.Total);

    return Results.Ok(new ResumoRegistrosResponse(total, mediaImc, porClassificacao));
});

app.Run();

static string? NormalizarNomePaciente(string? nomePaciente)
{
    if (string.IsNullOrWhiteSpace(nomePaciente))
        return null;

    string nome = nomePaciente.Trim();
    if (nome.Length > 100)
        throw new ArgumentException("O nome do paciente deve ter no máximo 100 caracteres.", "nomePaciente");

    return nome;
}

static RegistroImcResponse ToResponse(RegistroImc registro) =>
    new(
        registro.Id,
        registro.NomePaciente,
        registro.Peso,
        registro.Altura,
        registro.Imc,
        registro.Classificacao,
        registro.DataCalculoUtc);

public record ImcRequest(double Peso, double Altura);
public record ClassificarRequest(double Imc);
public record ImcResponse(double Peso, double Altura, double Imc, string Classificacao);
public record ClassificarResponse(double Imc, string Classificacao);
public record CriarRegistroImcRequest(double Peso, double Altura, string? NomePaciente = null);
public record AtualizarRegistroImcRequest(double Peso, double Altura, string? NomePaciente = null);
public record RegistroImcResponse(
    int Id,
    string? NomePaciente,
    double Peso,
    double Altura,
    double Imc,
    string Classificacao,
    DateTime DataCalculoUtc);
public record ResumoRegistrosResponse(
    int TotalRegistros,
    double MediaImc,
    Dictionary<string, int> PorClassificacao);
public record ErroResponse(string Erro, string Parametro, string TipoExcecao);

public partial class Program { }

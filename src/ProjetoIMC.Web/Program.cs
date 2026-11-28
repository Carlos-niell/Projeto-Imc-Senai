using System.Text.Json.Serialization;
using ProjetoIMC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<CalculadoraIMC>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals;
});

var app = builder.Build();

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
        return Results.Ok(new { imc = request.Imc, classificacao });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new ErroResponse(
            ex.Message,
            ex.ParamName ?? "imc",
            nameof(ArgumentException)));
    }
});

app.Run();

public record ImcRequest(double Peso, double Altura);
public record ClassificarRequest(double Imc);
public record ImcResponse(double Peso, double Altura, double Imc, string Classificacao);
public record ErroResponse(string Erro, string Parametro, string TipoExcecao);

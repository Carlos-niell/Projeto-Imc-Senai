using System;

namespace ProjetoIMC.Web.Models;

/// <summary>
/// Entidade persistida via Entity Framework Core representando um cálculo de IMC realizado.
/// </summary>
public class RegistroImc
{
    public int Id { get; set; }

    public string? NomePaciente { get; set; }

    public double Peso { get; set; }

    public double Altura { get; set; }

    public double Imc { get; set; }

    public string Classificacao { get; set; } = string.Empty;

    public DateTime DataCalculoUtc { get; set; } = DateTime.UtcNow;
}

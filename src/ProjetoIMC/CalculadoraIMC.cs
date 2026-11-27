using System;

namespace ProjetoIMC;

/// <summary>
/// Responsável pelo cálculo do Índice de Massa Corporal (IMC) e sua classificação
/// conforme a tabela oficial da ABESO (Associação Brasileira para o Estudo da Obesidade
/// e da Síndrome Metabólica).
/// </summary>
public class CalculadoraIMC
{
    /// <summary>
    /// Calcula o IMC a partir do peso (em kg) e da altura (em metros),
    /// retornando o resultado arredondado para duas casas decimais.
    /// </summary>
    public double CalcularIMC(double peso, double altura)
    {
        if (!double.IsFinite(peso) || peso <= 0)
            throw new ArgumentException("O peso deve ser um número finito maior que zero.", nameof(peso));

        if (!double.IsFinite(altura) || altura <= 0)
            throw new ArgumentException("A altura deve ser um número finito maior que zero.", nameof(altura));

        double imc = peso / (altura * altura);
        return Math.Round(imc, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Classifica um valor numérico de IMC segundo as seis faixas da tabela da ABESO.
    /// </summary>
    public string ClassificarIMC(double imc)
    {
        if (!double.IsFinite(imc) || imc <= 0)
            throw new ArgumentException("O valor do IMC deve ser um número finito maior que zero.", nameof(imc));

        if (imc < 18.5)
            return "Abaixo do peso";

        if (imc < 25.0)
            return "Peso normal";

        if (imc < 30.0)
            return "Sobrepeso";

        if (imc < 35.0)
            return "Obesidade grau I";

        if (imc < 40.0)
            return "Obesidade grau II";

        return "Obesidade grau III";
    }

    /// <summary>
    /// Executa o cálculo do IMC e retorna simultaneamente o valor numérico e a classificação ABESO.
    /// </summary>
    public (double Imc, string Classificacao) ObterResultadoCompleto(double peso, double altura)
    {
        double imc = CalcularIMC(peso, altura);
        string classificacao = ClassificarIMC(imc);
        return (imc, classificacao);
    }
}

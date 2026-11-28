using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjetoIMC;

namespace ProjetoIMC.Tests;

[TestClass]
public class CalculadoraIMCTests
{
    private CalculadoraIMC _calculadora = null!;

    [TestInitialize]
    public void Setup()
    {
        _calculadora = new CalculadoraIMC();
    }

    // CT01 - Fluxo Básico: Cálculo do IMC com diferentes dados válidos
    [TestMethod]
    [DataRow(50.0, 1.70, 17.30, DisplayName = "CT01.1 - Abaixo do peso (50 kg, 1,70 m)")]
    [DataRow(70.0, 1.75, 22.86, DisplayName = "CT01.2 - Peso normal (70 kg, 1,75 m)")]
    [DataRow(64.0, 1.60, 25.00, DisplayName = "CT01.3 - Fronteira exata Sobrepeso (64 kg, 1,60 m)")]
    [DataRow(80.0, 1.75, 26.12, DisplayName = "CT01.4 - Sobrepeso (80 kg, 1,75 m)")]
    [DataRow(95.0, 1.70, 32.87, DisplayName = "CT01.5 - Obesidade grau I (95 kg, 1,70 m)")]
    [DataRow(110.0, 1.75, 35.92, DisplayName = "CT01.6 - Obesidade grau II (110 kg, 1,75 m)")]
    [DataRow(130.0, 1.70, 44.98, DisplayName = "CT01.7 - Obesidade grau III (130 kg, 1,70 m)")]
    [DataRow(90.5, 2.00, 22.63, DisplayName = "CT01.8 - Arredondamento ponto médio AwayFromZero (22,625 -> 22,63)")]
    public void CalcularIMC_ComDadosValidos_DeveRetornarValorCorreto(double peso, double altura, double esperado)
    {
        // Act
        double resultado = _calculadora.CalcularIMC(peso, altura);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }

    // CT02 - Fluxo Alternativo: Cálculo do IMC com peso ou altura inválidos
    [TestMethod]
    [DataRow(0.0, 1.70, "peso", DisplayName = "CT02.1 - Peso igual a zero")]
    [DataRow(-60.0, 1.70, "peso", DisplayName = "CT02.2 - Peso negativo")]
    [DataRow(double.NaN, 1.70, "peso", DisplayName = "CT02.3 - Peso NaN")]
    [DataRow(double.PositiveInfinity, 1.70, "peso", DisplayName = "CT02.4 - Peso infinito positivo")]
    [DataRow(double.NegativeInfinity, 1.70, "peso", DisplayName = "CT02.5 - Peso infinito negativo")]
    [DataRow(70.0, 0.0, "altura", DisplayName = "CT02.6 - Altura igual a zero")]
    [DataRow(70.0, -1.70, "altura", DisplayName = "CT02.7 - Altura negativa")]
    [DataRow(70.0, double.NaN, "altura", DisplayName = "CT02.8 - Altura NaN")]
    [DataRow(70.0, double.PositiveInfinity, "altura", DisplayName = "CT02.9 - Altura infinita positiva")]
    [DataRow(70.0, double.NegativeInfinity, "altura", DisplayName = "CT02.10 - Altura infinita negativa")]
    [DataRow(double.MaxValue, 0.1, "altura", DisplayName = "CT02.11 - Overflow para infinito no cálculo")]
    [DataRow(0.001, 10.0, "peso", DisplayName = "CT02.12 - Underflow para zero após arredondamento")]
    public void CalcularIMC_ComEntradasInvalidas_DeveLancarArgumentException(
        double peso,
        double altura,
        string parametroEsperado)
    {
        // Act & Assert
        var excecao = Assert.ThrowsExactly<ArgumentException>(
            () => _calculadora.CalcularIMC(peso, altura));

        Assert.AreEqual(parametroEsperado, excecao.ParamName);
        Assert.IsFalse(string.IsNullOrWhiteSpace(excecao.Message));
    }

    // CT03 - Fluxo Básico e Análise de Valor Limite: Classificação conforme a tabela da ABESO
    [TestMethod]
    [DataRow(17.50, "Abaixo do peso", DisplayName = "CT03.1 - Abaixo do peso (17,50)")]
    [DataRow(18.49, "Abaixo do peso", DisplayName = "CT03.2 - Limite superior Abaixo do peso (18,49)")]
    [DataRow(18.50, "Peso normal", DisplayName = "CT03.3 - Limite inferior Peso normal (18,50)")]
    [DataRow(22.00, "Peso normal", DisplayName = "CT03.4 - Peso normal (22,00)")]
    [DataRow(24.99, "Peso normal", DisplayName = "CT03.5 - Limite superior Peso normal (24,99)")]
    [DataRow(25.00, "Sobrepeso", DisplayName = "CT03.6 - Limite inferior Sobrepeso (25,00)")]
    [DataRow(27.50, "Sobrepeso", DisplayName = "CT03.7 - Sobrepeso (27,50)")]
    [DataRow(29.99, "Sobrepeso", DisplayName = "CT03.8 - Limite superior Sobrepeso (29,99)")]
    [DataRow(30.00, "Obesidade grau I", DisplayName = "CT03.9 - Limite inferior Obesidade grau I (30,00)")]
    [DataRow(32.50, "Obesidade grau I", DisplayName = "CT03.10 - Obesidade grau I (32,50)")]
    [DataRow(34.99, "Obesidade grau I", DisplayName = "CT03.11 - Limite superior Obesidade grau I (34,99)")]
    [DataRow(35.00, "Obesidade grau II", DisplayName = "CT03.12 - Limite inferior Obesidade grau II (35,00)")]
    [DataRow(37.50, "Obesidade grau II", DisplayName = "CT03.13 - Obesidade grau II (37,50)")]
    [DataRow(39.99, "Obesidade grau II", DisplayName = "CT03.14 - Limite superior Obesidade grau II (39,99)")]
    [DataRow(40.00, "Obesidade grau III", DisplayName = "CT03.15 - Limite inferior Obesidade grau III (40,00)")]
    [DataRow(45.50, "Obesidade grau III", DisplayName = "CT03.16 - Obesidade grau III (45,50)")]
    public void ClassificarIMC_ComValoresValidos_DeveRetornarClassificacaoAbeso(
        double imc,
        string classificacaoEsperada)
    {
        // Act
        string resultado = _calculadora.ClassificarIMC(imc);

        // Assert
        Assert.AreEqual(classificacaoEsperada, resultado);
    }

    // CT04 - Fluxo Alternativo: Classificação com IMC inválido
    [TestMethod]
    [DataRow(0.0, DisplayName = "CT04.1 - IMC igual a zero")]
    [DataRow(-5.0, DisplayName = "CT04.2 - IMC negativo")]
    [DataRow(double.NaN, DisplayName = "CT04.3 - IMC NaN")]
    [DataRow(double.PositiveInfinity, DisplayName = "CT04.4 - IMC infinito positivo")]
    [DataRow(double.NegativeInfinity, DisplayName = "CT04.5 - IMC infinito negativo")]
    public void ClassificarIMC_ComValorInvalido_DeveLancarArgumentException(double imcInvalido)
    {
        // Act & Assert
        var excecao = Assert.ThrowsExactly<ArgumentException>(
            () => _calculadora.ClassificarIMC(imcInvalido));

        Assert.AreEqual("imc", excecao.ParamName);
        Assert.IsFalse(string.IsNullOrWhiteSpace(excecao.Message));
    }

    // CT05 - Fluxo Integrado: Cálculo e Classificação combinados
    [TestMethod]
    [DataRow(50.0, 1.70, 17.30, "Abaixo do peso", DisplayName = "CT05.1 - Fluxo completo Abaixo do peso")]
    [DataRow(70.0, 1.75, 22.86, "Peso normal", DisplayName = "CT05.2 - Fluxo completo Peso normal")]
    [DataRow(80.0, 1.75, 26.12, "Sobrepeso", DisplayName = "CT05.3 - Fluxo completo Sobrepeso")]
    [DataRow(95.0, 1.70, 32.87, "Obesidade grau I", DisplayName = "CT05.4 - Fluxo completo Obesidade grau I")]
    [DataRow(110.0, 1.75, 35.92, "Obesidade grau II", DisplayName = "CT05.5 - Fluxo completo Obesidade grau II")]
    [DataRow(130.0, 1.70, 44.98, "Obesidade grau III", DisplayName = "CT05.6 - Fluxo completo Obesidade grau III")]
    public void ObterResultadoCompleto_ComDadosValidos_DeveRetornarImcEClassificacaoCorretos(
        double peso,
        double altura,
        double imcEsperado,
        string classificacaoEsperada)
    {
        // Act
        var (imc, classificacao) = _calculadora.ObterResultadoCompleto(peso, altura);

        // Assert
        Assert.AreEqual(imcEsperado, imc);
        Assert.AreEqual(classificacaoEsperada, classificacao);
    }

    // CT05 (Fluxo Alternativo) - Propagação de exceção em ObterResultadoCompleto
    [TestMethod]
    [DataRow(0.0, 1.75, "peso", DisplayName = "CT05.7 - ObterResultadoCompleto com peso zero")]
    [DataRow(70.0, -1.75, "altura", DisplayName = "CT05.8 - ObterResultadoCompleto com altura negativa")]
    public void ObterResultadoCompleto_ComEntradasInvalidas_DevePropagarArgumentException(
        double peso,
        double altura,
        string parametroEsperado)
    {
        // Act & Assert
        var excecao = Assert.ThrowsExactly<ArgumentException>(
            () => _calculadora.ObterResultadoCompleto(peso, altura));

        Assert.AreEqual(parametroEsperado, excecao.ParamName);
    }
}

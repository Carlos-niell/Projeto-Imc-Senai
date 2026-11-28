using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ProjetoIMC.IntegrationTests;

/// <summary>
/// Testes de integração para os endpoints de cálculo, classificação e interface estática da API Web.
/// </summary>
[TestClass]
public class ImcEndpointsIntegrationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    private CustomWebApplicationFactory _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    [DataRow(50.0, 1.70, 17.30, "Abaixo do peso", DisplayName = "API01.1 - POST /api/imc/calcular Abaixo do peso")]
    [DataRow(70.0, 1.75, 22.86, "Peso normal", DisplayName = "API01.2 - POST /api/imc/calcular Peso normal")]
    [DataRow(64.0, 1.60, 25.00, "Sobrepeso", DisplayName = "API01.3 - POST /api/imc/calcular Fronteira Sobrepeso (25,00)")]
    [DataRow(95.0, 1.70, 32.87, "Obesidade grau I", DisplayName = "API01.4 - POST /api/imc/calcular Obesidade grau I")]
    [DataRow(110.0, 1.75, 35.92, "Obesidade grau II", DisplayName = "API01.5 - POST /api/imc/calcular Obesidade grau II")]
    [DataRow(130.0, 1.70, 44.98, "Obesidade grau III", DisplayName = "API01.6 - POST /api/imc/calcular Obesidade grau III")]
    public async Task PostCalcular_ComDadosValidos_DeveRetornar200OkComResultadoCorreto(
        double peso,
        double altura,
        double imcEsperado,
        string classificacaoEsperada)
    {
        // Arrange
        var payload = new ImcRequest(peso, altura);

        // Act
        var response = await _client.PostAsJsonAsync("/api/imc/calcular", payload, JsonOptions);
        var body = await response.Content.ReadFromJsonAsync<ImcResponse>(JsonOptions);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.IsNotNull(body);
        Assert.AreEqual(peso, body.Peso);
        Assert.AreEqual(altura, body.Altura);
        Assert.AreEqual(imcEsperado, body.Imc);
        Assert.AreEqual(classificacaoEsperada, body.Classificacao);
    }

    [TestMethod]
    [DataRow(0.0, 1.75, "peso", DisplayName = "API02.1 - POST /api/imc/calcular com peso zero")]
    [DataRow(-70.0, 1.75, "peso", DisplayName = "API02.2 - POST /api/imc/calcular com peso negativo")]
    [DataRow(double.NaN, 1.75, "peso", DisplayName = "API02.3 - POST /api/imc/calcular com peso NaN")]
    [DataRow(double.PositiveInfinity, 1.75, "peso", DisplayName = "API02.4 - POST /api/imc/calcular com peso Infinity")]
    [DataRow(70.0, 0.0, "altura", DisplayName = "API02.5 - POST /api/imc/calcular com altura zero")]
    [DataRow(70.0, -1.75, "altura", DisplayName = "API02.6 - POST /api/imc/calcular com altura negativa")]
    public async Task PostCalcular_ComDadosInvalidos_DeveRetornar400BadRequestComErroEstruturado(
        double peso,
        double altura,
        string parametroEsperado)
    {
        // Arrange
        var payload = new ImcRequest(peso, altura);

        // Act
        var response = await _client.PostAsJsonAsync("/api/imc/calcular", payload, JsonOptions);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>(JsonOptions);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual(parametroEsperado, erro.Parametro);
        Assert.AreEqual("ArgumentException", erro.TipoExcecao);
        Assert.IsFalse(string.IsNullOrWhiteSpace(erro.Erro));
    }

    [TestMethod(DisplayName = "API02.7 - POST /api/imc/calcular com JSON malformado retorna 400 com ErroResponse")]
    public async Task PostCalcular_ComJsonMalformado_DeveRetornar400BadRequestComErroJson()
    {
        // Arrange
        using var content = new StringContent("""{"peso": "invalido", "altura": 1.75}""", Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/imc/calcular", content);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>(JsonOptions);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual("body", erro.Parametro);
        Assert.IsFalse(string.IsNullOrWhiteSpace(erro.Erro));
    }

    [TestMethod]
    [DataRow(18.49, "Abaixo do peso", DisplayName = "API03.1 - POST /api/imc/classificar limite 18,49")]
    [DataRow(18.50, "Peso normal", DisplayName = "API03.2 - POST /api/imc/classificar limite 18,50")]
    [DataRow(24.99, "Peso normal", DisplayName = "API03.3 - POST /api/imc/classificar limite 24,99")]
    [DataRow(25.00, "Sobrepeso", DisplayName = "API03.4 - POST /api/imc/classificar limite 25,00")]
    [DataRow(39.99, "Obesidade grau II", DisplayName = "API03.5 - POST /api/imc/classificar limite 39,99")]
    [DataRow(40.00, "Obesidade grau III", DisplayName = "API03.6 - POST /api/imc/classificar limite 40,00")]
    public async Task PostClassificar_ComImcValido_DeveRetornar200OkComClassificacao(
        double imc,
        string classificacaoEsperada)
    {
        // Arrange
        var payload = new ClassificarRequest(imc);

        // Act
        var response = await _client.PostAsJsonAsync("/api/imc/classificar", payload, JsonOptions);
        var body = await response.Content.ReadFromJsonAsync<ClassificarResponse>(JsonOptions);

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.IsNotNull(body);
        Assert.AreEqual(imc, body.Imc);
        Assert.AreEqual(classificacaoEsperada, body.Classificacao);
    }

    [TestMethod(DisplayName = "API03.7 - POST /api/imc/classificar com IMC inválido retorna 400 BadRequest")]
    public async Task PostClassificar_ComImcInvalido_DeveRetornar400BadRequest()
    {
        // Arrange
        var payload = new ClassificarRequest(-10.0);

        // Act
        var response = await _client.PostAsJsonAsync("/api/imc/classificar", payload, JsonOptions);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>(JsonOptions);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual("imc", erro.Parametro);
    }

    [TestMethod(DisplayName = "API04 - GET / deve servir a página HTML da calculadora web")]
    public async Task GetRaiz_DeveServirPaginaWebHtml()
    {
        // Act
        var response = await _client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Calculadora de IMC", html);
    }
}

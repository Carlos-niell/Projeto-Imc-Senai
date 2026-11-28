using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProjetoIMC.IntegrationTests;

/// <summary>
/// Testes de integração ponta a ponta entre a API Web ASP.NET Core e o Entity Framework Core (SQLite).
/// Valida operações CRUD completas, persistência real no banco de dados, consultas filtradas,
/// agregações e respostas HTTP para cenários de sucesso e erro.
/// </summary>
[TestClass]
public class RegistrosImcIntegrationTests
{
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

    [TestMethod(DisplayName = "CTI01 - POST /api/registros cria registro, retorna 201 Created e persiste via EF Core")]
    public async Task PostRegistro_ComDadosValidos_DeveRetornar201EPersistirNoBanco()
    {
        // Arrange
        var request = new CriarRegistroImcRequest(70.0, 1.75, "  Maria Silva  ");

        // Act
        var response = await _client.PostAsJsonAsync("/api/registros", request);
        var criado = await response.Content.ReadFromJsonAsync<RegistroImcResponse>();

        // Assert (Contrato HTTP)
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        Assert.IsNotNull(criado);
        Assert.IsGreaterThan(0, criado.Id);
        Assert.AreEqual($"/api/registros/{criado.Id}", response.Headers.Location?.OriginalString);
        Assert.AreEqual("Maria Silva", criado.NomePaciente);
        Assert.AreEqual(70.0, criado.Peso);
        Assert.AreEqual(1.75, criado.Altura);
        Assert.AreEqual(22.86, criado.Imc);
        Assert.AreEqual("Peso normal", criado.Classificacao);

        // Assert (Persistência real no Entity Framework Core)
        var entidadeNoBanco = await _factory.ConsultarBancoAsync(db =>
            db.RegistrosImc.AsNoTracking().FirstOrDefaultAsync(r => r.Id == criado.Id));

        Assert.IsNotNull(entidadeNoBanco);
        Assert.AreEqual("Maria Silva", entidadeNoBanco.NomePaciente);
        Assert.AreEqual(22.86, entidadeNoBanco.Imc);
        Assert.AreEqual("Peso normal", entidadeNoBanco.Classificacao);
    }

    [TestMethod(DisplayName = "CTI02 - POST /api/registros com nome em branco normaliza NomePaciente para null")]
    public async Task PostRegistro_ComNomeEmBranco_DevePersistirNomeComoNull()
    {
        // Arrange
        var request = new CriarRegistroImcRequest(80.0, 1.75, "   ");

        // Act
        var response = await _client.PostAsJsonAsync("/api/registros", request);
        var criado = await response.Content.ReadFromJsonAsync<RegistroImcResponse>();

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        Assert.IsNotNull(criado);
        Assert.IsNull(criado.NomePaciente);
        Assert.AreEqual(26.12, criado.Imc);
        Assert.AreEqual("Sobrepeso", criado.Classificacao);
    }

    [TestMethod]
    [DataRow(0.0, 1.75, "João", "peso", DisplayName = "CTI03.1 - POST /api/registros rejeita peso zero sem gravar")]
    [DataRow(-55.0, 1.75, "João", "peso", DisplayName = "CTI03.2 - POST /api/registros rejeita peso negativo sem gravar")]
    [DataRow(70.0, 0.0, "João", "altura", DisplayName = "CTI03.3 - POST /api/registros rejeita altura zero sem gravar")]
    [DataRow(70.0, -1.70, "João", "altura", DisplayName = "CTI03.4 - POST /api/registros rejeita altura negativa sem gravar")]
    public async Task PostRegistro_ComMedidasInvalidas_DeveRetornar400ENaoPersistir(
        double peso,
        double altura,
        string nome,
        string parametroEsperado)
    {
        // Arrange
        var request = new CriarRegistroImcRequest(peso, altura, nome);

        // Act
        var response = await _client.PostAsJsonAsync("/api/registros", request);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>();

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual(parametroEsperado, erro.Parametro);

        int totalNoBanco = await _factory.ConsultarBancoAsync(db => db.RegistrosImc.CountAsync());
        Assert.AreEqual(0, totalNoBanco);
    }

    [TestMethod(DisplayName = "CTI03.5 - POST /api/registros rejeita NomePaciente com mais de 100 caracteres")]
    public async Task PostRegistro_ComNomeAcimaDoLimite_DeveRetornar400ENaoPersistir()
    {
        // Arrange
        string nomeGrande = new string('A', 101);
        var request = new CriarRegistroImcRequest(70.0, 1.75, nomeGrande);

        // Act
        var response = await _client.PostAsJsonAsync("/api/registros", request);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>();

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual("nomePaciente", erro.Parametro);

        int totalNoBanco = await _factory.ConsultarBancoAsync(db => db.RegistrosImc.CountAsync());
        Assert.AreEqual(0, totalNoBanco);
    }

    [TestMethod(DisplayName = "CTI03.6 - POST /api/registros com JSON malformado retorna 400 estruturado")]
    public async Task PostRegistro_ComJsonMalformado_DeveRetornar400BadRequest()
    {
        // Arrange
        using var content = new StringContent("""{"peso": null, "altura": 1.75}""", Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/registros", content);
        var erro = await response.Content.ReadFromJsonAsync<ErroResponse>();

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.IsNotNull(erro);
        Assert.AreEqual("body", erro.Parametro);
    }

    [TestMethod(DisplayName = "CTI04.1 - GET /api/registros retorna lista vazia quando não há registros")]
    public async Task GetRegistros_QuandoBancoVazio_DeveRetornarListaVazia()
    {
        // Act
        var response = await _client.GetAsync("/api/registros");
        var registros = await response.Content.ReadFromJsonAsync<List<RegistroImcResponse>>();

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.IsNotNull(registros);
        Assert.HasCount(0, registros);
    }

    [TestMethod(DisplayName = "CTI04.2 - GET /api/registros retorna registros ordenados e suporta filtro por classificação")]
    public async Task GetRegistros_ComMultiplosRegistros_DeveListarOrdenadosEFiltrarPorClassificacao()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(50.0, 1.70, "Ana"));     // Abaixo do peso
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(70.0, 1.75, "Bruno"));   // Peso normal
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(68.0, 1.72, "Carla"));   // Peso normal

        // Act (todos)
        var todosResponse = await _client.GetAsync("/api/registros");
        var todos = await todosResponse.Content.ReadFromJsonAsync<List<RegistroImcResponse>>();

        // Act (filtrado case-insensitive)
        var filtradosResponse = await _client.GetAsync("/api/registros?classificacao=peso%20normal");
        var filtrados = await filtradosResponse.Content.ReadFromJsonAsync<List<RegistroImcResponse>>();

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, todosResponse.StatusCode);
        Assert.IsNotNull(todos);
        Assert.HasCount(3, todos);
        Assert.AreEqual("Carla", todos[0].NomePaciente);
        Assert.AreEqual("Bruno", todos[1].NomePaciente);
        Assert.AreEqual("Ana", todos[2].NomePaciente);

        Assert.AreEqual(HttpStatusCode.OK, filtradosResponse.StatusCode);
        Assert.IsNotNull(filtrados);
        Assert.HasCount(2, filtrados);
        Assert.IsTrue(filtrados.TrueForAll(r => r.Classificacao == "Peso normal"));
    }

    [TestMethod(DisplayName = "CTI05 - GET /api/registros/{id} retorna 200 para existente e 404 para inexistente")]
    public async Task GetRegistroPorId_DeveRetornar200QuandoExisteE404QuandoNaoExiste()
    {
        // Arrange
        var postResponse = await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(95.0, 1.70, "Diego"));
        var criado = await postResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(criado);

        // Act
        var encontradoResponse = await _client.GetAsync($"/api/registros/{criado.Id}");
        var encontrado = await encontradoResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();
        var naoEncontradoResponse = await _client.GetAsync("/api/registros/99999");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, encontradoResponse.StatusCode);
        Assert.IsNotNull(encontrado);
        Assert.AreEqual(criado.Id, encontrado.Id);
        Assert.AreEqual("Diego", encontrado.NomePaciente);
        Assert.AreEqual("Obesidade grau I", encontrado.Classificacao);

        Assert.AreEqual(HttpStatusCode.NotFound, naoEncontradoResponse.StatusCode);
    }

    [TestMethod(DisplayName = "CTI06.1 - PUT /api/registros/{id} atualiza medidas, recalcula IMC e persiste via EF Core")]
    public async Task PutRegistro_ComDadosValidos_DeveAtualizarERecalcularNoBanco()
    {
        // Arrange
        var postResponse = await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(95.0, 1.70, "Lucas"));
        var criado = await postResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(criado);
        Assert.AreEqual("Obesidade grau I", criado.Classificacao);

        var atualizacao = new AtualizarRegistroImcRequest(70.0, 1.75, "Lucas Atualizado");

        // Act
        var putResponse = await _client.PutAsJsonAsync($"/api/registros/{criado.Id}", atualizacao);
        var atualizado = await putResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();

        // Assert (HTTP)
        Assert.AreEqual(HttpStatusCode.OK, putResponse.StatusCode);
        Assert.IsNotNull(atualizado);
        Assert.AreEqual(criado.Id, atualizado.Id);
        Assert.AreEqual("Lucas Atualizado", atualizado.NomePaciente);
        Assert.AreEqual(22.86, atualizado.Imc);
        Assert.AreEqual("Peso normal", atualizado.Classificacao);

        // Assert (Banco EF Core)
        var noBanco = await _factory.ConsultarBancoAsync(db =>
            db.RegistrosImc.AsNoTracking().FirstAsync(r => r.Id == criado.Id));

        Assert.AreEqual("Lucas Atualizado", noBanco.NomePaciente);
        Assert.AreEqual(70.0, noBanco.Peso);
        Assert.AreEqual(1.75, noBanco.Altura);
        Assert.AreEqual(22.86, noBanco.Imc);
        Assert.AreEqual("Peso normal", noBanco.Classificacao);
    }

    [TestMethod(DisplayName = "CTI06.2 - PUT /api/registros/{id} com dados inválidos retorna 400 sem corromper o banco")]
    public async Task PutRegistro_ComDadosInvalidos_DeveRetornar400EPreservarEstadoAnterior()
    {
        // Arrange
        var postResponse = await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(70.0, 1.75, "Paula"));
        var criado = await postResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(criado);

        // Act
        var putResponse = await _client.PutAsJsonAsync(
            $"/api/registros/{criado.Id}",
            new AtualizarRegistroImcRequest(-10.0, 1.75, "Paula Alterada"));

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, putResponse.StatusCode);

        var noBanco = await _factory.ConsultarBancoAsync(db =>
            db.RegistrosImc.AsNoTracking().FirstAsync(r => r.Id == criado.Id));

        Assert.AreEqual("Paula", noBanco.NomePaciente);
        Assert.AreEqual(70.0, noBanco.Peso);
        Assert.AreEqual(22.86, noBanco.Imc);
    }

    [TestMethod(DisplayName = "CTI06.3 - PUT /api/registros/{id} para ID inexistente retorna 404 NotFound")]
    public async Task PutRegistro_ComIdInexistente_DeveRetornar404NotFound()
    {
        // Act
        var response = await _client.PutAsJsonAsync(
            "/api/registros/99999",
            new AtualizarRegistroImcRequest(70.0, 1.75, "Inexistente"));

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod(DisplayName = "CTI07 - DELETE /api/registros/{id} remove entidade do banco e retorna 204/404")]
    public async Task DeleteRegistro_DeveRemoverDoBancoERetornar204EDepois404()
    {
        // Arrange
        var postResponse = await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(110.0, 1.75, "Rafael"));
        var criado = await postResponse.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(criado);

        // Act
        var deleteResponse = await _client.DeleteAsync($"/api/registros/{criado.Id}");
        var deleteNovamenteResponse = await _client.DeleteAsync($"/api/registros/{criado.Id}");
        var getAposDelete = await _client.GetAsync($"/api/registros/{criado.Id}");

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, deleteNovamenteResponse.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, getAposDelete.StatusCode);

        bool existeNoBanco = await _factory.ConsultarBancoAsync(db =>
            db.RegistrosImc.AnyAsync(r => r.Id == criado.Id));
        Assert.IsFalse(existeNoBanco);
    }

    [TestMethod(DisplayName = "CTI08 - GET /api/registros/resumo calcula total, média e contagem por faixa via EF Core")]
    public async Task GetResumo_DeveRetornarEstatisticasCorretasParaBancoVazioEPopulado()
    {
        // Act (vazio)
        var resumoVazio = await _client.GetFromJsonAsync<ResumoRegistrosResponse>("/api/registros/resumo");

        // Assert (vazio)
        Assert.IsNotNull(resumoVazio);
        Assert.AreEqual(0, resumoVazio.TotalRegistros);
        Assert.AreEqual(0.0, resumoVazio.MediaImc);
        Assert.IsEmpty(resumoVazio.PorClassificacao);

        // Arrange (populado)
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(70.0, 1.75, "P1")); // 22.86 - Peso normal
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(64.0, 1.60, "P2")); // 25.00 - Sobrepeso
        await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(80.0, 1.75, "P3")); // 26.12 - Sobrepeso

        // Act (populado)
        var resumoPopulado = await _client.GetFromJsonAsync<ResumoRegistrosResponse>("/api/registros/resumo");

        // Assert (populado): média de (22.86 + 25.00 + 26.12) / 3 = 24.66
        Assert.IsNotNull(resumoPopulado);
        Assert.AreEqual(3, resumoPopulado.TotalRegistros);
        Assert.AreEqual(24.66, resumoPopulado.MediaImc);
        Assert.AreEqual(1, resumoPopulado.PorClassificacao["Peso normal"]);
        Assert.AreEqual(2, resumoPopulado.PorClassificacao["Sobrepeso"]);
    }

    [TestMethod(DisplayName = "CTI09 - Ciclo completo CRUD ponta a ponta (POST -> GET -> PUT -> GET -> DELETE -> GET 404)")]
    public async Task CicloCompletoCrud_DeveIntegrarApiEEntityFrameworkCoreSemFalhas()
    {
        // 1. CREATE
        var postResp = await _client.PostAsJsonAsync("/api/registros", new CriarRegistroImcRequest(130.0, 1.70, "Ciclo E2E"));
        Assert.AreEqual(HttpStatusCode.Created, postResp.StatusCode);
        var criado = await postResp.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(criado);
        Assert.AreEqual(44.98, criado.Imc);
        Assert.AreEqual("Obesidade grau III", criado.Classificacao);

        // 2. READ
        var getResp = await _client.GetAsync($"/api/registros/{criado.Id}");
        Assert.AreEqual(HttpStatusCode.OK, getResp.StatusCode);

        // 3. UPDATE
        var putResp = await _client.PutAsJsonAsync(
            $"/api/registros/{criado.Id}",
            new AtualizarRegistroImcRequest(72.0, 1.75, "Ciclo E2E Atualizado"));
        Assert.AreEqual(HttpStatusCode.OK, putResp.StatusCode);
        var atualizado = await putResp.Content.ReadFromJsonAsync<RegistroImcResponse>();
        Assert.IsNotNull(atualizado);
        Assert.AreEqual(23.51, atualizado.Imc);
        Assert.AreEqual("Peso normal", atualizado.Classificacao);

        // 4. DELETE
        var delResp = await _client.DeleteAsync($"/api/registros/{criado.Id}");
        Assert.AreEqual(HttpStatusCode.NoContent, delResp.StatusCode);

        // 5. CONFIRM DELETION
        var getAposDelete = await _client.GetAsync($"/api/registros/{criado.Id}");
        Assert.AreEqual(HttpStatusCode.NotFound, getAposDelete.StatusCode);
    }
}

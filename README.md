<div align="center">

# ⚖️ Projeto IMC – SENAI

### Calculadora de IMC com API ASP.NET Core, Entity Framework Core (SQLite) e Suítes de Testes Unitários e de Integração em C# / .NET 8

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core%208-SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![MSTest](https://img.shields.io/badge/MSTest%204-0078D4?style=for-the-badge&logo=visualstudio&logoColor=white)
![ABESO](https://img.shields.io/badge/Tabela-ABESO-2EA44F?style=for-the-badge)
![Testes](https://img.shields.io/badge/Testes-87%20Cen%C3%A1rios-brightgreen?style=for-the-badge&logo=checkmarx&logoColor=white)

</div>

---

## 📋 Sobre o Projeto

Este repositório implementa a lógica de negócio em **Back-End (C# / .NET 8)** para o cálculo do **Índice de Massa Corporal (IMC)** e sua classificação conforme a **tabela oficial da ABESO** (*Associação Brasileira para o Estudo da Obesidade e da Síndrome Metabólica*), agora integrada a uma **API Web ASP.NET Core com Entity Framework Core (SQLite)** e duas suítes automatizadas com **MSTest 4**:

- **Desafio 1 — Testes de Unidade (`ProjetoIMC.Tests`):** 49 cenários validando regras de domínio, limites ABESO, arredondamento `MidpointRounding.AwayFromZero` e exceções.
- **Desafio 2 — Testes de Integração (`ProjetoIMC.IntegrationTests`):** 38 cenários validando o pipeline real da API ASP.NET Core integrada ao **Entity Framework Core** (`WebApplicationFactory<Program>` + SQLite relacional em memória), com verificação direta de persistência no banco e correções aplicadas a partir dos resultados obtidos.

O projeto segue o planejamento formal documentado segundo as referências **IEEE 829-2008**, **Modelo IBM** e boas práticas de qualidade de software (padrão **AAA – Arrange, Act, Assert**).

---

## 🖥️ Demonstração da Aplicação Web

<div align="center">
  <img src="docs/images/painel-web-imc.jpg" alt="Tela Web da Calculadora de IMC em funcionamento exibindo cálculo 22,86 (Peso normal), tabela ABESO destacada e resposta JSON da API C#" width="900" />
  <p><em>Painel web interativo integrado à classe C# <code>CalculadoraIMC</code> e persistido via Entity Framework Core (ASP.NET Core / .NET 8), exibindo cálculo em tempo real, escala ABESO proporcional, cenários rápidos (CT01–CT05), histórico salvo no banco e resposta JSON da API.</em></p>
</div>

---

## 🛠️ Tecnologias e Ferramentas Utilizadas

| Ícone | Tecnologia / Padrão | Finalidade no Projeto |
| :---: | --- | --- |
| 🟣 | **C# (.NET 8.0)** | Linguagem e runtime utilizados na biblioteca de regras de negócio (`ProjetoIMC`). |
| 🌐 | **ASP.NET Core Minimal API + HTML/CSS/JS** | API REST e interface web interativa (`ProjetoIMC.Web`) conectadas diretamente à classe `CalculadoraIMC`. |
| 🗄️ | **Entity Framework Core 8 (SQLite)** | ORM responsável pelo mapeamento objeto-relacional (`ImcDbContext` / `RegistroImc`) e persistência do histórico de cálculos. |
| 🧪 | **MSTest 4 (`Microsoft.VisualStudio.TestTools.UnitTesting`)** | Framework oficial da Microsoft para escrita, parametrização (`[DataRow]`) e execução paralela das suítes de teste. |
| 🔗 | **Microsoft.AspNetCore.Mvc.Testing (`WebApplicationFactory`)** | Execução dos testes de integração contra o pipeline HTTP real da API com banco SQLite isolado em memória. |
| 📐 | **Padrão AAA (Arrange, Act, Assert)** | Organização clara e legível de cada teste unitário e de integração. |
| 📊 | **Tabela ABESO** | Referência clínica oficial para as 6 faixas de classificação do IMC. |
| 🤖 | **GitHub Actions** | Pipeline de CI para compilação e execução automática de todos os testes. |

---

## 📁 Estrutura do Projeto

```text
Projeto-Imc-Senai/
├── 📄 README.md                                          # Documentação principal do projeto
├── 🚫 .gitignore                                         # Arquivos ignorados pelo Git (bin/, obj/, *.db, etc.)
├── 🤖 .github/workflows/dotnet.yml                       # Pipeline CI (build + testes unitários e de integração)
├── 🧩 ProjetoIMC.sln                                     # Solução .NET reunindo aplicação e suítes de teste
├── 📦 src/
│   ├── ProjetoIMC/
│   │   ├── ⚙️ ProjetoIMC.csproj                          # Biblioteca de classes (.NET 8.0)
│   │   └── 🧮 CalculadoraIMC.cs                          # Cálculo, validações e classificação ABESO
│   └── ProjetoIMC.Web/
│       ├── ⚙️ ProjetoIMC.Web.csproj                      # Aplicação Web ASP.NET Core + EF Core SQLite (.NET 8.0)
│       ├── 🔌 appsettings.json                           # String de conexão SQLite
│       ├── 🚀 Program.cs                                 # Endpoints REST (/api/imc/* e CRUD /api/registros)
│       ├── 🧱 Models/RegistroImc.cs                      # Entidade mapeada pelo Entity Framework Core
│       ├── 🗄️ Data/ImcDbContext.cs                       # DbContext com mapeamento Fluent API
│       ├── ⚙️ Properties/launchSettings.json             # Perfil de execução local (porta 5050)
│       └── 🌐 wwwroot/index.html                         # Tela web interativa integrada ao EF Core
├── 🧪 tests/
│   ├── ProjetoIMC.Tests/
│   │   ├── ⚙️ ProjetoIMC.Tests.csproj                    # Testes de unidade (MSTest 4)
│   │   ├── ⚡ MSTestSettings.cs                          # Paralelização em nível de método
│   │   └── ✅ CalculadoraIMCTests.cs                     # 49 cenários unitários (CT01–CT05)
│   └── ProjetoIMC.IntegrationTests/
│       ├── ⚙️ ProjetoIMC.IntegrationTests.csproj         # Testes de integração (WebApplicationFactory + EF Core)
│       ├── ⚡ MSTestSettings.cs                          # Paralelização em nível de método
│       ├── 🏭 CustomWebApplicationFactory.cs             # Banco SQLite em memória isolado por teste
│       ├── 🌐 ImcEndpointsIntegrationTests.cs            # 21 cenários de integração dos endpoints /api/imc/*
│       └── 🗄️ RegistrosImcIntegrationTests.cs            # 17 cenários CRUD ponta a ponta com EF Core (CTI01–CTI09)
└── 📚 docs/
    ├── 📝 Planejamento_Desenho_Testes_IMC.docx           # Plano de testes e especificação formal (Desafio 1)
    ├── 🖼️ images/painel-web-imc.jpg                      # Captura de tela da aplicação web
    └── 🎓 exemplos-aula/                                 # Snippets originais de referência (MSTest / xUnit)
```

---

## 📊 Tabela de Classificação do IMC (ABESO)

Fórmula aplicada:

$$\text{IMC} = \frac{\text{peso (kg)}}{\text{altura (m)}^2}$$

O resultado é arredondado para **2 casas decimais** (`MidpointRounding.AwayFromZero`) e classificado nas seguintes faixas:

| Indicador | Faixa de IMC | Classificação (ABESO) |
| :---: | :---: | --- |
| 🔵 | `< 18,5` | Abaixo do peso |
| 🟢 | `18,5` a `24,99` (`< 25,0`) | Peso normal |
| 🟡 | `25,0` a `29,99` (`< 30,0`) | Sobrepeso |
| 🟠 | `30,0` a `34,99` (`< 35,0`) | Obesidade grau I |
| 🔴 | `35,0` a `39,99` (`< 40,0`) | Obesidade grau II |
| 🟣 | `>= 40,0` | Obesidade grau III |

---

## 🌐 Endpoints da API Web (ASP.NET Core + EF Core)

| Método | Rota | Descrição | Códigos HTTP |
| :---: | --- | --- | :---: |
| `POST` | `/api/imc/calcular` | Calcula IMC e retorna classificação ABESO sem persistir | `200`, `400` |
| `POST` | `/api/imc/classificar` | Classifica um valor de IMC na tabela ABESO | `200`, `400` |
| `POST` | `/api/registros` | Calcula IMC e persiste `RegistroImc` no banco via EF Core | `201`, `400` |
| `GET` | `/api/registros` | Lista registros salvos (suporta filtro `?classificacao=...`) | `200` |
| `GET` | `/api/registros/{id}` | Busca um registro específico por ID | `200`, `404` |
| `PUT` | `/api/registros/{id}` | Atualiza dados, recalcula IMC/classificação e salva no banco | `200`, `400`, `404` |
| `DELETE` | `/api/registros/{id}` | Remove um registro persistido do banco | `204`, `404` |
| `GET` | `/api/registros/resumo` | Retorna total, média de IMC e contagem por faixa ABESO via EF Core | `200` |

---

## 🧪 Estratégia e Cobertura dos Testes (`87` cenários)

### 1. Testes de Unidade — `ProjetoIMC.Tests` (`49` cenários)

| ID | Unidade Testada | Cenários | O que valida |
| :---: | --- | :---: | --- |
| **CT01** | `CalcularIMC(peso, altura)` | **8** | Cálculo matemático em todas as faixas, fronteira `25,00` e arredondamento explícito `MidpointRounding.AwayFromZero`. |
| **CT02** | `CalcularIMC(peso, altura)` | **12** | Rejeição de `0`, negativos, `NaN`, `+Infinity`, `-Infinity`, overflow para infinito e underflow para zero. |
| **CT03** | `ClassificarIMC(imc)` | **16** | Classificação nas 6 faixas da ABESO e nos 10 valores-limite exatos entre faixas. |
| **CT04** | `ClassificarIMC(imc)` | **5** | Rejeição de IMC inválido (`0`, negativo, `NaN`, `+Infinity`, `-Infinity`). |
| **CT05** | `ObterResultadoCompleto(peso, altura)` | **8** | Integração entre cálculo e classificação nas 6 faixas válidas + propagação de `ArgumentException` em entradas inválidas. |

### 2. Testes de Integração — `ProjetoIMC.IntegrationTests` (`38` cenários)

| ID | Escopo Testado | Cenários | O que valida |
| :---: | --- | :---: | --- |
| **API01–API04** | `/api/imc/calcular`, `/api/imc/classificar` e `/` | **21** | Respostas HTTP `200`/`400`, serialização JSON (`NaN`/`Infinity`), JSON malformado com `ErroResponse` padronizado e entrega do HTML. |
| **CTI01–CTI03** | `POST /api/registros` (EF Core) | **8** | Criação (`201 Created`), header `Location`, normalização de nome, verificação direta no `ImcDbContext` e bloqueio de persistência em dados/JSON inválidos (`400`). |
| **CTI04–CTI05** | `GET /api/registros` e `GET /api/registros/{id}` | **3** | Listagem vazia/populada ordenada, filtro case-insensitive por classificação, busca por ID (`200`) e inexistente (`404`). |
| **CTI06** | `PUT /api/registros/{id}` | **3** | Atualização e recálculo persistidos no banco, preservação do estado anterior em erro (`400`) e ID inexistente (`404`). |
| **CTI07** | `DELETE /api/registros/{id}` | **1** | Remoção real no banco (`204 No Content`) e retorno `404` em chamadas subsequentes. |
| **CTI08–CTI09** | `GET /api/registros/resumo` e Fluxo E2E CRUD | **2** | Agregações EF Core (total, média, distribuição por faixa) e ciclo completo `POST -> GET -> PUT -> DELETE -> GET 404`. |

---

## 🔧 Correções Aplicadas a Partir dos Testes (Desafio 2)

Durante a execução e ampliação dos testes de unidade e integração, foram identificadas e corrigidas as seguintes falhas:

1. **Overflow e underflow no cálculo de IMC (`CalculadoraIMC.cs`):** valores extremos finitos podiam resultar em `Infinity` ou arredondar para `0.0`; agora lançam `ArgumentException` descritiva.
2. **Contrato de erro em JSON malformado (`Program.cs`):** requisições com JSON inválido retornavam `400` sem payload estruturado; configurado `ThrowOnBadRequest = true` com middleware retornando `ErroResponse` em JSON.
3. **Contrato tipado em `/api/imc/classificar` (`Program.cs`):** substituído objeto anônimo pelo record tipado `ClassificarResponse`.
4. **Validação de `Infinity` no front-end (`index.html`):** corrigido uso de `Number.isNaN` para `!Number.isFinite` (evitando envio de `null` no JSON).
5. **Alinhamento da escala visual e segurança DOM (`index.html`):** alinhados os rótulos da escala com os percentuais reais da barra ABESO (`0%`, `37%`, `50%`, `60%`, `70%`, `80%`, `100%`) e substituído `innerHTML` por manipulação segura via `textContent`.

---

## 🚀 Como Executar o Projeto e os Testes

### ✅ Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (ou superior) instalado.

### ▶️ Comandos via terminal

1. **Restaurar dependências e compilar a solução completa:**
   ```bash
   dotnet build ProjetoIMC.sln
   ```

2. **Executar todas as suítes (unitários + integração):**
   ```bash
   dotnet test ProjetoIMC.sln --verbosity normal
   ```

3. **Executar apenas os testes de integração (API + Entity Framework Core):**
   ```bash
   dotnet test tests/ProjetoIMC.IntegrationTests/ProjetoIMC.IntegrationTests.csproj --verbosity normal
   ```

4. **Executar apenas os testes de unidade:**
   ```bash
   dotnet test tests/ProjetoIMC.Tests/ProjetoIMC.Tests.csproj --verbosity normal
   ```

5. **Executar a API Web + interface interativa:**
   ```bash
   dotnet run --project src/ProjetoIMC.Web
   ```
   Em seguida, acesse no navegador: `http://localhost:5050` 🌐

---

## 📚 Documentação Complementar

- 📮 **Collection do Postman (v2.1 com scripts de teste):** [`docs/postman/ProjetoIMC.postman_collection.json`](docs/postman/ProjetoIMC.postman_collection.json)
- 📝 **Plano e Desenho de Testes (Word):** [`docs/Planejamento_Desenho_Testes_IMC.docx`](docs/Planejamento_Desenho_Testes_IMC.docx)
- 🎓 **Exemplos de Aula (MSTest e xUnit):** [`docs/exemplos-aula/`](docs/exemplos-aula/)

---

## 👤 Autor

**Carlos Daniel**  
Projeto desenvolvido para o curso do **SENAI** — Atividades de Planejamento, Testes de Unidade e Testes de Integração em API Web com Entity Framework Core (C# / .NET).

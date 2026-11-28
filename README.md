<div align="center">

# ⚖️ Projeto IMC – SENAI

### Calculadora de Índice de Massa Corporal (IMC) com Suíte Completa de Testes de Unidade em C# / .NET

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MSTest](https://img.shields.io/badge/MSTest%204-0078D4?style=for-the-badge&logo=visualstudio&logoColor=white)
![ABESO](https://img.shields.io/badge/Tabela-ABESO-2EA44F?style=for-the-badge)
![Testes](https://img.shields.io/badge/Testes-42%20Cen%C3%A1rios-brightgreen?style=for-the-badge&logo=checkmarx&logoColor=white)

</div>

---

## 📋 Sobre o Projeto

Este repositório implementa a lógica de negócio em **Back-End (C# / .NET 8)** para o cálculo do **Índice de Massa Corporal (IMC)** e sua classificação conforme a **tabela oficial da ABESO** (*Associação Brasileira para o Estudo da Obesidade e da Síndrome Metabólica*), acompanhada de uma suíte automatizada de **testes de unidade** com **MSTest**.

O projeto segue o planejamento formal documentado segundo as referências **IEEE 829-2008**, **Modelo IBM** e boas práticas de qualidade de software (padrão **AAA – Arrange, Act, Assert**).

---

## 🖥️ Demonstração da Aplicação Web

<div align="center">
  <img src="docs/images/painel-web-imc.jpg" alt="Tela Web da Calculadora de IMC em funcionamento exibindo cálculo 22,86 (Peso normal), tabela ABESO destacada e resposta JSON da API C#" width="900" />
  <p><em>Painel web interativo integrado à classe C# <code>CalculadoraIMC</code> (ASP.NET Core / .NET 8), exibindo cálculo em tempo real, escala ABESO, cenários rápidos (CT01–CT05), histórico e resposta JSON da API.</em></p>
</div>

---

## 🛠️ Tecnologias e Ferramentas Utilizadas

| Ícone | Tecnologia / Padrão | Finalidade no Projeto |
| :---: | --- | --- |
| 🟣 | **C# (.NET 8.0)** | Linguagem e runtime utilizados na biblioteca de regras de negócio (`ProjetoIMC`). |
| 🌐 | **ASP.NET Core Minimal API + HTML/CSS/JS** | Interface web interativa (`ProjetoIMC.Web`) integrada diretamente à classe C# `CalculadoraIMC` para testes manuais e visuais. |
| 🧪 | **MSTest 4 (`Microsoft.VisualStudio.TestTools.UnitTesting`)** | Framework oficial da Microsoft para escrita, parametrização (`[DataRow]`) e execução dos testes unitários. |
| 📐 | **Padrão AAA (Arrange, Act, Assert)** | Organização clara e legível de cada teste de unidade. |
| 📊 | **Tabela ABESO** | Referência clínica oficial para as 6 faixas de classificação do IMC. |
| 📄 | **IEEE 829-2008 / Modelo IBM** | Base metodológica para o plano de testes e especificação dos casos de teste. |
| 🧰 | **Visual Studio / VS Code + .NET CLI** | Desenvolvimento, compilação (`dotnet build`) e execução da suíte (`dotnet test`). |
| 🔀 | **Git & GitHub** | Controle de versão do código-fonte, testes e documentação. |

---

## 📁 Estrutura do Projeto

```text
Projeto_imc-Senai/
├── 📄 README.md                                     # Documentação principal do projeto
├── 🚫 .gitignore                                    # Arquivos ignorados pelo Git (bin/, obj/, etc.)
├── 🧩 ProjetoIMC.sln                                # Solução .NET reunindo código e testes
├── 📦 src/
│   ├── ProjetoIMC/
│   │   ├── ⚙️ ProjetoIMC.csproj                     # Biblioteca de classes (.NET 8.0)
│   │   └── 🧮 CalculadoraIMC.cs                     # Cálculo, validações e classificação ABESO
│   └── ProjetoIMC.Web/
│       ├── ⚙️ ProjetoIMC.Web.csproj                 # Aplicação Web ASP.NET Core (.NET 8.0)
│       ├── 🚀 Program.cs                            # Endpoints REST (/api/imc/calcular)
│       └── 🌐 wwwroot/index.html                    # Tela web interativa com escala ABESO e presets
├── 🧪 tests/
│   └── ProjetoIMC.Tests/
│       ├── ⚙️ ProjetoIMC.Tests.csproj               # Projeto de testes MSTest (.NET 8.0)
│       └── ✅ CalculadoraIMCTests.cs                # Suíte com 42 cenários de teste automatizados
└── 📚 docs/
    ├── 📝 Planejamento_Desenho_Testes_IMC.docx      # Plano de testes e especificação formal (Desafio 1)
    ├── 🖼️ images/
    │   └── painel-web-imc.jpg                       # Captura de tela da aplicação web em funcionamento
    └── 🎓 exemplos-aula/                            # Snippets originais de referência (MSTest / xUnit)
        ├── Operacoes.cs
        ├── Teste (1).cs
        ├── Teste_Multi_MSTest.cs
        └── Teste_Multi_xUnit.cs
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

## 🧪 Estratégia e Cobertura dos Testes de Unidade

A suíte [CalculadoraIMCTests.cs](tests/ProjetoIMC.Tests/CalculadoraIMCTests.cs) combina técnicas de **Caixa Preta** e **Caixa Branca**:

- 🎯 **Particionamento de Equivalência:** seleção de valores representativos para cada uma das 6 faixas válidas da ABESO e classes inválidas (zero, negativos, `NaN` e `Infinity`).
- 📏 **Análise de Valor Limite:** validação rigorosa das fronteiras exatas entre classificações (`18,49`/`18,50`, `24,99`/`25,00`, `29,99`/`30,00`, `34,99`/`35,00` e `39,99`/`40,00`) para prevenir erros de operadores relacionais (`<` vs `<=`).
- 🔁 **Testes Parametrizados (`[DataRow]`):** reutilização da mesma lógica de teste para múltiplos conjuntos de entrada com nomes descritivos (`DisplayName`).
- 🛡️ **Validação de Exceções:** verificação do tipo exato (`ArgumentException`), do parâmetro inválido (`ParamName`) e da presença de mensagem informativa.

### 📑 Resumo dos Casos de Teste (`42` cenários executáveis)

| ID | Unidade Testada | Cenários | O que valida |
| :---: | --- | :---: | --- |
| **CT01** | `CalcularIMC(peso, altura)` | **7** | Cálculo matemático correto com arredondamento para 2 casas decimais em pesos/alturas de todas as faixas, incluindo fronteira exata (`25,00`). |
| **CT02** | `CalcularIMC(peso, altura)` | **8** | Rejeição de `peso` ou `altura` inválidos (`0`, negativos, `NaN`, `Infinity`) lançando `ArgumentException` com `ParamName` e mensagem informativa. |
| **CT03** | `ClassificarIMC(imc)` | **16** | Classificação correta em todas as **6 faixas da ABESO** e em todos os **10 valores-limite** entre faixas. |
| **CT04** | `ClassificarIMC(imc)` | **5** | Rejeição de IMC inválido (`0`, negativo, `NaN`, `+Infinity`, `-Infinity`) com lançamento de `ArgumentException`. |
| **CT05** | `ObterResultadoCompleto(peso, altura)` | **6** | Integração entre cálculo e classificação para todas as 6 faixas da tabela ABESO, garantindo ausência de perda de precisão. |

---

## 🚀 Como Executar o Projeto e os Testes

### ✅ Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (ou superior, como .NET 10 SDK) instalado.

### ▶️ Comandos via terminal

1. **Restaurar dependências e compilar a solução:**
   ```bash
   dotnet build ProjetoIMC.sln
   ```

2. **Executar toda a suíte de testes unitários com saída detalhada:**
   ```bash
   dotnet test ProjetoIMC.sln --verbosity normal
   ```

3. **Executar com filtro por caso de teste (exemplo: apenas classificação ABESO):**
   ```bash
   dotnet test ProjetoIMC.sln --filter "ClassificarIMC" --verbosity normal
   ```

4. **Abrir a tela web interativa para testar visualmente:**
   ```bash
   dotnet run --project src/ProjetoIMC.Web
   ```
   Em seguida, acesse no navegador: `http://localhost:5050` 🌐

   > 💡 **Recursos da tela web:** cálculo em tempo real usando a classe C# `CalculadoraIMC`, barra visual das 6 faixas ABESO, botões rápidos com os cenários de teste (`CT01`–`CT05`, incluindo entradas inválidas), histórico da sessão e visualizador da resposta JSON da API.

---

## 📚 Documentação Complementar

- 📝 **Plano e Desenho de Testes (Word):** [`docs/Planejamento_Desenho_Testes_IMC.docx`](docs/Planejamento_Desenho_Testes_IMC.docx)
- 🎓 **Exemplos de Aula (MSTest e xUnit):** [`docs/exemplos-aula/`](docs/exemplos-aula/)

---

## 👤 Autor

**Carlos Daniel**  
Projeto desenvolvido para o curso do **SENAI** — Atividade de Planejamento, Casos de Teste e Testes de Unidade em C# / .NET.

# Guia de Contribuição e Setup do Ambiente 🛠️

Este documento consolida o fluxo de desenvolvimento do ecossistema `Payroll.Engine` utilizando o .NET CLI e PowerShell. Siga os blocos abaixo para reproduzir a estrutura arquitetural e dependências.

---

## 1. Estrutura de Pastas e Solução (Clean Architecture)

Comandos utilizados para inicializar o arquivo de solução unificado, criar os quatro projetos core da arquitetura limpa e estabelecer as referências de dependência de projetos entre as camadas.

```bash
# 1.1. Criar e entrar na pasta raiz do projeto: `Payroll.Engine`
mkdir Payroll.Engine
cd Payroll.Engine

# 1.2. Inicializar o arquivo de solução unificado: `Payroll.Engine.slnx`
dotnet new sln -n Payroll.Engine

# 1.3. Criar os projetos concretos dentro da pasta 'src/'
dotnet new classlib -n Payroll.Engine.Domain -o src/Payroll.Engine.Domain
dotnet new classlib -n Payroll.Engine.Application -o src/Payroll.Engine.Application
dotnet new classlib -n Payroll.Engine.Infrastructure -o src/Payroll.Engine.Infrastructure
dotnet new webapi -n Payroll.Engine.API -o src/Payroll.Engine.API

# 1.4. Criar o projeto de Testes Unitários na pasta 'tests/'
dotnet new xunit -n Payroll.Engine.Tests -o tests/Payroll.Engine.Tests

# 1.5. Adicionar todos os projetos à solução (.sln)
dotnet sln add src/Payroll.Engine.Domain/Payroll.Engine.Domain.csproj
dotnet sln add src/Payroll.Engine.Application/Payroll.Engine.Application.csproj
dotnet sln add src/Payroll.Engine.Infrastructure/Payroll.Engine.Infrastructure.csproj
dotnet sln add src/Payroll.Engine.API/Payroll.Engine.API.csproj
dotnet sln add tests/Payroll.Engine.Tests/Payroll.Engine.Tests.csproj

# 1.6. Configurar o mapeamento de referências (Inversão de Dependência - Clean Architecture)
dotnet add src/Payroll.Engine.API/Payroll.Engine.API.csproj reference src/Payroll.Engine.Application/Payroll.Engine.Application.csproj
dotnet add src/Payroll.Engine.API/Payroll.Engine.API.csproj reference src/Payroll.Engine.Infrastructure/Payroll.Engine.Infrastructure.csproj
dotnet add src/Payroll.Engine.Application/Payroll.Engine.Application.csproj reference src/Payroll.Engine.Domain/Payroll.Engine.Domain.csproj
dotnet add src/Payroll.Engine.Infrastructure/Payroll.Engine.Infrastructure.csproj reference src/Payroll.Engine.Domain/Payroll.Engine.Domain.csproj
dotnet add src/Payroll.Engine.Infrastructure/Payroll.Engine.Infrastructure.csproj reference src/Payroll.Engine.Application/Payroll.Engine.Application.csproj

# 1.7. Referências do projeto de Testes Unitários
dotnet add tests/Payroll.Engine.Tests/Payroll.Engine.Tests.csproj reference src/Payroll.Engine.Domain/Payroll.Engine.Domain.csproj
dotnet add tests/Payroll.Engine.Tests/Payroll.Engine.Tests.csproj reference src/Payroll.Engine.Application/Payroll.Engine.Application.csproj
dotnet add tests/Payroll.Engine.Tests/Payroll.Engine.Tests.csproj reference src/Payroll.Engine.Infrastructure/Payroll.Engine.Infrastructure.csproj

# 1.8. Validar a árvore estrutural gerada (PowerShell)
Get-ChildItem -Filter *.csproj -Recurse | Select-Object FullName
```

---

## 2. Instalação de Dependências e Pacotes NuGet

Comandos executados para instalar as dependências de infraestrutura de dados (EF Core, SQL Server), validações do domínio, criptografia e motores de cálculo dinâmico.

```bash
# 2.1. Dependências do Domain (Validações e Abstrações de Dados)
cd src/Payroll.Engine.Domain
dotnet add package FluentValidation --version 12.2.0
dotnet add package NCalc.Core --version 7.6.0
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.14
dotnet add package System.Security.Cryptography.Pkcs --version 10.0.13


# 2.2. Dependências da Infrastructure (Provedor do Banco e Motor de Parsing)
cd ../Payroll.Engine.Infrastructure
dotnet add package NCalc.Core --version 7.6.0
dotnet add package System.Security.Cryptography.Pkcs --version 9.0.21
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 10.0.14
dotnet add package System.Security.Cryptography.Pkcs --version 10.0.13


# 2.3. Dependências de Testes e Simulações (Projeto de Testes)
cd ../../tests/Payroll.Engine.Tests
dotnet add package Moq --version 4.21.0
dotnet add package FluentAssertions --version 7.2.0
cd ../../
```

---

## 3. Carga Inicial de Dados (DataLoad & Seed)

Para manter a PoC 100% autocontida e executável diretamente via terminal sem necessidade de provisionar um banco de dados externo ou gerenciar migrações (`dotnet-ef`), a solução utiliza uma estratégia de **Seed em Memória (`DataLoad`)** na camada de infraestrutura.

### Como os Dados Mestre são Carregados

Na inicialização da aplicação (`Payroll.Engine.API`), o mecanismo de `DataLoad` popula automaticamente o contexto com os parâmetros base necessários para os cenários de cálculo e benchmark:

* **Constantes e Variáveis de Ambiente:** Jornada padrão (`220h`), dias comerciais (`30`), salário contratual e variáveis informadas na competência.
* **Eventos de Folha (Proventos e Descontos):** Rubricas pré-configuradas com fórmulas dinâmicas (`NCalc`) e regras compiladas, como:
  * `PR001` — **Base Salary** *(Fórmula dinâmica)*
  * `PR002` — **Overtime 50%** *(Fórmula dinâmica baseada em salário/hora)*
  * `DE001` — **Absences Deduction** *(Fórmula dinâmica proporcional a dias)*
  * `DE002` — **INSS** *(Regra compilada / Tabela progressiva)*

> **Nota Arquitetural:** Como o mapeamento de entidades e repositórios já está isolado na camada `Payroll.Engine.Infrastructure`, a migração futura para persistência relacional (SQL Server / PostgreSQL via EF Core Migrations) exige apenas a troca do provedor no container de Injeção de Dependência, sem impacto no `Domain` ou na `Application`.

### Comandos para Build, Testes e Execução

```bash
# 3.1. Limpar e reconstruir toda a solução
dotnet clean
dotnet build

# 3.2. Executar a suíte de testes unitários
dotnet test

# 3.3. Executar a aplicação e o benchmark de cálculo no terminal. Importante: `-c Release` garante que as medições de performance rodem com otimizações do JIT ativadas, sem o overhead do modo Debug.
dotnet run --project src/Payroll.Engine.API/Payroll.Engine.API.csproj -c Release

```

---

## 4. Manutenção, Execução e Testes

Rotinas úteis para expurgar artefatos temporários de compilação, executar suítes de testes ou rodar a aplicação e o benchmark no terminal.

```bash
# 4.1. Limpeza profunda física de pastas e caches binários (PowerShell)
Get-ChildItem -Include bin,obj -Recurse | Remove-Item -Recurse -Force

# 4.2. Executar toda a suíte de testes unitários
dotnet test

# 4.3. Executar a aplicação e o benchmark via terminal
dotnet run --project src/Payroll.Engine.API/Payroll.Engine.API.csproj -c Release
```

### Gramática Léxica e Validação de Tokens
* **Isolamento de Expressões:** Qualquer variável adicionada ao motor de cálculo deve, obrigatoriamente, obedecer à regra sintática validada por `UtilsPayroll.IsPayrollVariable` (prefixo `Var`).
* **Validações de Entrada:** Regras de formato de tokens devem ser expostas via `FluentValidation` na camada de domínio, mas a lógica booleana primitiva deve residir em utilitários de extensão compartilhados, assegurando a manutenibilidade contra mutações de regras de cálculo.

---

## 5. Ambiente de Build e Guia de Depuração (VS Code)

Para sustentar o isolamento de dependências e facilitar o debug local, o projeto centraliza os artefatos de compilação de todas as camadas (`Domain`, `Application`, `Infrastructure`, `API`) em um único diretório compartilhado por meio do arquivo `src/Directory.Build.props`:

```bash
# Comando utilizado para gerar o template nativo na pasta src/
dotnet new buildprops -o src/
```

```csharp
    // Adicionar esse conteúdo em "<PropertyGroup>" do arquivo "\src\Directory.Build.props"
    <BaseOutputPath>$(MSBuildThisFileDirectory)build\bin\</BaseOutputPath>
    <BaseIntermediateOutputPath>$(MSBuildThisFileDirectory)build\obj\$(MSBuildProjectName)\</BaseIntermediateOutputPath>
```

### 5.1. Estrutura de Destino dos Binários
```text
Payroll.Engine/
└── src/
    └── build/
        └── bin/
            └── Debug/
                └── net10.0/
                    ├── Payroll.Engine.API.dll  <-- Host Executável
                    ├── FluentValidation.dll
                    └── NCalc.Core.dll
```

### 5.2. Sincronização de Tasks e Launch (`.vscode/`)
Se você estiver desenvolvendo ou estendendo as classes de cálculo de eventos e variáveis, certifique-se de que os arquivos da pasta `.vscode/` estejam alinhados ao build centralizado:

* **Passo de Build (`tasks.json`):** Executa `dotnet build` apontando para a solução unificada (`Payroll.Engine.slnx`).
* **Passo de Execução (`launch.json`):** Mapeia o binário centralizado definido pelo `Directory.Build.props`: `src/build/bin/Debug/net10.0/Payroll.Engine.API.dll`.
* **Stop At Entry:** Utilize `"stopAtEntry": true` quando desejar inspecionar o estado inicial do `DataLoad` antes do início do loop de liquidação.

### 5.3. Resolução de Problemas Comuns (Troubleshooting de Debug)

#### Erro: `launch: program '...' does not exist`

Ocorre quando o cache de compilação local está desatualizado ou o caminho `"program"` no `launch.json` não aponta para o diretório centralizado `src/build/`.
* **Solução:** Execute a limpeza e recompilação via terminal e confirme o caminho da `.dll` na última linha do log de build:
  ```bash
  dotnet clean
  dotnet build
  ```

#### Sintoma: O programa executa mas fecha sem exibir a tabela de resultados

* **Causa:** Propriedade `"console"` configurada como `internalConsole`.
* **Solução:** Defina `"console": "integratedTerminal"` no `launch.json` para que o `Console.Clear()` e a renderização tabular do `ReportPaySlip` funcionem corretamente.

---

## 6. Regras de Arquitetura e Ciclo de Vida do Motor

Ao estender ou criar novas lógicas especializadas dentro de `EventCalculator` ou em classes derivadas de `BaseEventCalculator`, o desenvolvedor deve, obrigatoriamente, seguir as diretrizes abaixo:

### 6.1. Ciclo de Vida do Pipeline de Cálculo

1. **Garantia de Processamento (`IsProcessed`):** Toda rotina concreta ou interpretada que resolver com sucesso uma rubrica de folha deve explicitamente assinar a propriedade `ReturnEventCalculator.IsProcessed = true`. Caso contrário, o pipeline roteará o contracheque automaticamente para o painel de **Ocorrências e Inconsistências** no relatório final de consolidação.
2. **Respeito ao Escopo Contratual:** Ao calcular eventos do tipo `Hourly` (Horista), utilize o valor dinâmico resolvido de `ReturnEventCalculator.Reference` para multiplicar pelo salário-base. Evite o acoplamento com o campo estático `ContractualHours` do cadastro para não ignorar as variações de jornadas enviadas na folha de ponto da competência.

### 6.2. Regras de Arredondamento e Saída de Cálculo

1. **Proibido arredondar manualmente dentro de eventos ou variáveis:** Nunca invoque `Math.Round` ou `Math.Truncate` diretamente dentro de classes concretas (`PRxxxEvent`, `DExxxEvent`, `Var*`).
2. **Uso obrigatório dos métodos encapsulados da classe base:**
   * Em eventos compilados (`EventClassCompiled`), atribua resultados exclusivamente via `SetReference()`, `SetValue()` e `SetIsProcessed()`.
   * Em variáveis compiladas (`VariableClassCompiled`), atribua o resultado exclusivamente via `SetValue()`.
3. **Mapeamento de Eventos Tributários:** Ao cadastrar um novo evento de imposto ou encargo legal que exija truncamento fiscal, registre seu `TaxEventCode` no catálogo `TaxEventCodeCatalog`.

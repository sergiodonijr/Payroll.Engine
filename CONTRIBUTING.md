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
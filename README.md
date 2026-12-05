# Payroll.Engine

Uma Prova de Conceito (PoC) de um **Motor de Lançamentos e Cálculos de Eventos de Folha de Pagamento** de alta performance, projetado sob os princípios de Domain-Driven Design (DDD) e Clean Architecture no ecossistema **.NET**.

O objetivo deste projeto é simular um cenário real de alta volumetria e complexidade fiscal/trabalhista, demonstrando como padrões de projeto clássicos resolvem gargalos de performance e escalabilidade de software.

> 🌍 **Nota de Arquitetura (Internacionalização do Código):**
> Toda a topografia do ecossistema de código (classes, interfaces, assinaturas de métodos, variáveis e padrões de projeto) foi desenvolvida e refatorada intencionalmente no idioma inglês. Essa escolha estratégica visa alinhar a arquitetura da solução com as práticas e padrões corporativos de produtos *Enterprise* globais, demonstrando prontidão e facilidade de integração em ecossistemas de alta engenharia de software e times internacionais. Os documentos de suporte técnico mantêm-se em português para facilitar a validação e o escrutínio imediato de regras de negócio complexas.

## Arquitetura e Padrões de Projeto Aplicados

### 1. Extensibilidade com Strategy Pattern (`Events` e `Variables`)
O cálculo de folha de pagamento exige flexibilidade devido às constantes mudanças em regras sindicais, tributárias e contratuais. Cada rubrica compilada (`IEventClassCompiled`) e cada variável de sistema (`IVariableClassCompiled`) encapsula sua própria regra de cálculo, garantindo conformidade com o princípio **Open/Closed (SOLID)** e permitindo a adição de novas regras sem alterar o núcleo da engine.

### 2. Isolamento de Ciclo de Vida e Fábricas Polimórficas (`Factory Pattern`)
Processar folhas de pagamento para grandes volumes de colaboradores exige blindagem rigorosa contra vazamento de estado (*Dirty State*) entre contratos. Para resolver isso, o motor delega a criação de instâncias a fábricas dedicadas (`FactoryEventClassCompiled` e `FactoryVariableClassCompiled`) acopladas a orquestradores de ciclo de vida (`EventClassCompiledCalculator` e `VariableClassCompiledCalculator`), que higienizam os registradores (`ResetPropertiesValue()`) antes de cada cálculo.

### 3. Mecanismo Dinâmico de Fórmulas
Integração de um motor de avaliação de expressões matemáticas dinâmicas. Ele permite que parâmetros variáveis (regras customizadas, com fórmulas, condicionais e funções agregadas) sejam interpretados em tempo de execução sem a necessidade de novos deploys de código.

## Exemplos de uso
```csharp
// Exemplo conceitual de avaliação simples
public void BasicExpression()
{
    var expression = new NCalc.Expression("(5 * x - y) / 3");

    // Atribuição das variáveis no padrão de dicionário do NCalc
    expression.Parameters["x"] = 4;
    expression.Parameters["y"] = 2;
    
    // Execução e conversão segura para a regra de negócio financeira
    decimal result = Convert.ToDecimal(expression.Evaluate());
    Console.WriteLine($"Result: {result}"); //result: 6
}
```

```csharp
// Avaliação de expressões - Estrutura Condicional
public void ConditionalStructureExpression()
{
    // Exemplo de Expressão Condicional com Arredondamento (Padrão NCalc)
    var expression = new NCalc.Expression(
        "round(if(VarHourInDay > 8, (VarHourlySalary * 8) + (VarHourlySalary * 1.25 * (VarHourInDay - 8)), VarHourlySalary * VarHourInDay), 2)"
    );

    // Atribuição das variáveis no padrão de dicionário do NCalc
    expression.Parameters["VarHourlySalary"] = 25.17m;
    expression.Parameters["VarHourInDay"] = 10m;

    // Execução e conversão segura para a regra de negócio financeira
    decimal varSalary = Convert.ToDecimal(expression.Evaluate());
    Console.WriteLine($"Salary: {varSalary}"); // varSalary: 264.29
}
```

### 4. Processamento Assíncrono e Alta Volumetria *(Arquitetura Alvo / Roadmap)*
* **Execução In-Memory na PoC:** Para facilitar benchmarks imediatos e determinísticos sem dependência de infraestrutura externa, a PoC executa o pipeline completo em memória via `DataLoad` e `CalculatePayrollUseCase`.
* **Evolução Distribuída:** A arquitetura desacoplada prepara o motor para receber requisições de cálculo via filas de mensageria e processá-las em lote (*batch processing*) por meio de .NET Workers independentes.


## 🛠️ Stack Tecnológica
* **.NET 10 (C#)** — Console Runner / Benchmark Host
* **Clean Architecture** (`Domain`, `Application`, `Infrastructure`, `API`)
* **Mecanismo de Avaliação de Expressões (`NCalc`)**: Biblioteca utilizada para parsing sintático (AST) e computação de expressões matemáticas dinâmicas em tempo de execução, isolada por um *Wrapper* (`MathEval`) na camada de infraestrutura.
* **FluentValidation**: Regras de validação estrutural de entidades de domínio.

> 💡 **Nota de Decisão Arquitetural (Trade-offs):** 
> Durante o design original deste motor, soluções nativas legadas como `DataTable.Compute` foram descartadas devido a severas limitações de extensibilidade de fórmulas e alto overhead de alocação de memória no Heap em cenários de alta volumetria. Optou-se por isolar o mecanismo de avaliação através de um *Wrapper* na camada de infraestrutura, permitindo que a biblioteca de expressões (seja um motor customizado em C# puro ou pacotes de mercado como `NCalc`) possa ser substituída sem impactar nenhuma regra de negócio do Core/Domain.


## Design Arquitetural do Motor de Cálculos (Caso Real)

Para garantir extensibilidade, alta performance e isolamento de regras fiscais/trabalhistas complexas, o motor foi estruturado utilizando o casamento dos padrões **Strategy**, **Factory Pattern**, **Facade** e **Template Method**. Abaixo está a modelagem conceitual simplificada dessa engenharia:

### 1. Contrato Abstrato de Eventos (`IEventClassCompiled`) e Variáveis (`IVariableClassCompiled`)
Cada evento da folha (Salário Base, Férias, INSS, IRRF, Bases Fiscais) encapsula sua própria inteligência de validação e cálculo matemático, blindando o core da aplicação contra alterações em leis trabalhistas ou convenções coletivas. O mesmo contrato simétrico é replicado para as variáveis de sistema (`IVariableClassCompiled`).

```csharp
public interface IEventClassCompiled
{
    void SetReference(decimal value);    
    void SetValue(decimal value);
    void SetIsProcessed(bool value);
    ReturnEventCalculatorDto Calculate();
    void ResetPropertiesValue();
    decimal GetEventValue();
    ReturnEventCalculatorDto GetEventCalculatorResult();
}
```

```csharp
public interface IVariableClassCompiled
{
    void SetValue(decimal value);
    ReturnVariableCalculatorDto Calculate();
    void ResetPropertiesValue();
    decimal GetVariableValue();
    ReturnVariableCalculatorDto GetVariableCalculatorResult();    
}
```

### 2. Gerenciamento e Ciclo de Vida de Instâncias (FactoryEventClassCompiled & FactoryVariableClassCompiled)
A criação das instâncias de cálculo ocorre de forma dinâmica através de uma Factory que interpreta as demandas por meio de chaves fortes (`Enum`), garantindo o isolamento de estado e a tipagem forte em tempo de compilação em cenários de processamento em lote.

```csharp
namespace Payroll.Engine.Infrastructure.Evaluation.Events.CompiledEvents.Classes;

public class FactoryEventClassCompiled(EPayrollEventCode eventCode, PayrollCalculationDataDto payrollCalculationData) 
    : BaseFactoryEventClassCompiled(eventCode, payrollCalculationData)
{
    public override IEventClassCompiled CreaterInstanceEventClassCompiled()
    {
        IEventClassCompiled eventClassCompiled;

        switch (_eventCode)
        {
            #region Earnings  
            case EPayrollEventCode.PR001:
                eventClassCompiled = new PR001Event(_eventCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollEventCode.PR030:
                eventClassCompiled = new PR030Event(_eventCode.ToString(), _payrollCalculationData);                
                break;                
            #endregion    
            
            #region Deduction
            case EPayrollEventCode.DE015:
                eventClassCompiled = new DE015Event(_eventCode.ToString(), _payrollCalculationData);                
                break;
            case EPayrollEventCode.DE018:              
                eventClassCompiled = new DE018Event(_eventCode.ToString(), _payrollCalculationData);                
                break;

            #endregion  

            #region Informative
            case EPayrollEventCode.IN001:
                eventClassCompiled = new IN001Event(_eventCode.ToString(), _payrollCalculationData);                
                break;  
            #endregion  

            default:
                throw new ArgumentOutOfRangeException(nameof(_eventCode), _eventCode, "Unsupported payroll event code.");
        }

        return eventClassCompiled;
    }
}
```

```csharp
namespace Payroll.Engine.Infrastructure.Evaluation.Variables.CompiledVariables.Classes;

public class FactoryVariableClassCompiled(EPayrollVariableCode variableCode, PayrollCalculationDataDto payrollCalculationData) 
    : BaseFactoryVariableClassCompiled(variableCode, payrollCalculationData)
{
    public override IVariableClassCompiled CreaterInstanceVariableClassCompiled()
    {
        IVariableClassCompiled variableClassCompiled;

        switch (_variableCode)
        {
             case EPayrollVariableCode.VarBaseSalary:
                 variableClassCompiled = new VarBaseSalary(_variableCode.ToString(), _payrollCalculationData);                
                 break;            
             case EPayrollVariableCode.VarCurrentSalary:
                 variableClassCompiled = new VarCurrentSalary(_variableCode.ToString(), _payrollCalculationData);                
                 break;
            case EPayrollVariableCode.VarContractualHours:
                variableClassCompiled = new VarContractualHours(_variableCode.ToString(), _payrollCalculationData);                
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(_variableCode), _variableCode, "Unsupported payroll variable code.");
        }

        return variableClassCompiled;
    }
}    
```

### 3. Orquestração e Execução Polimórfica (PayrollCalculator & EventCalculator)

O orquestrador do motor recebe qualquer implementação que que implemente o contrato `IPayrollCalculator` (ou descrever que `PayrollCalculator` delega cada rubrica ao roteador polimórfico `EventCalculator`). Ele realiza o processamento de forma agnóstica, garantindo baixo acoplamento e altíssima testabilidade (fácil isolamento com mocks em testes unitários).

```csharp
namespace Payroll.Engine.Infrastructure.Evaluation;

public class PayrollCalculator(
    PayrollEnterpriseDto enterprise, 
    List<PayrollEmployeeDto> listEmployee, 
    List<EmployeePaySlipDto> listPaySlip) : IPayrollCalculator
{
    private readonly PayrollEnterpriseDto _enterprise = enterprise ?? throw new ArgumentNullException(nameof(enterprise));
    private readonly List<PayrollEmployeeDto> _listEmployee = listEmployee ?? throw new ArgumentNullException(nameof(listEmployee));  
    private readonly List<EmployeePaySlipDto> _listPaySlip = listPaySlip ?? throw new ArgumentNullException(nameof(listPaySlip));

    public List<EmployeePaySlipDto> Calculate()
    {        
        // Código omitido ...

        foreach (var employee in _listEmployee)
        {
            // Código omitido ...
        
            PayrollCalculationDataDto payrollCalculationDataDto = new()
            {
                Enterprise = _enterprise,
                Employee = employee,                
                ListEmployeePaySlip = currentPaySlips
            };

            foreach (var paySlip in currentPaySlips)
            {
                // Código omitido ...

                var returnEventCalculated = new EventCalculator(paySlip.EventCode, paySlip, payrollCalculationDataDto)
                    .Calculate();

                // Código omitido ...

                paySlip.EventValue = returnEventCalculated.Value;
                paySlip.IsProcessed = returnEventCalculated.IsProcessed;

                calculatedPaySlips.Add(paySlip);
            }
        }

        return calculatedPaySlips;
    }
}
```

## Mecanismo Avançado de Parsing e Resiliência (`MathEval`)

A avaliação de fórmulas adota o padrão **Template Method** através de uma classe abstrata base, permitindo o isolamento da cultura de execução da thread e delegando a resolução de variáveis dinâmicas para as implementações especializadas.

Um dos maiores desafios em motores de cálculo dinâmicos é a resolução de fórmulas encadeadas (fórmulas que dependem de outras fórmulas) e o risco iminente de **referências cíclicas** (loop infinito), o que derrubaria o serviço em ambientes de alta volumetria.

### 1. Resolução de Fórmulas Encadeadas com Circuit Breaker por Timeout

Para garantir a estabilidade do ecossistema, o método de expansão de fórmulas adota um algoritmo iterativo controlado por um limitador de tempo (`Stopwatch`). Caso o tempo de resolução ultrapasse o limiar seguro devido a uma configuração errônea de dependência cíclica, o motor aborta a operação imediatamente disparando uma `TimeoutException`.

```csharp
public override string GetFormula(string formula)
{
    if (string.IsNullOrEmpty(formula))
    {
        throw new ArgumentException($"{nameof(MathEvalPayrollEvent)}: Invalid formula identifier.");
    }

    string formulaTemp = string.Empty;
    string formulaResult = string.Empty;

    var stopwatch = Stopwatch.StartNew();

    try
    {
        do
        {
            if (stopwatch.ElapsedMilliseconds > TimeoutMilissegundos)
            {
                throw new TimeoutException($"{nameof(MathEval)}: Circuit Breaker triggered: ({TimeoutMilissegundos / 1000.0}s) timeout when evaluating the expression due to possible cyclic reference.: {formula}");
            }

            if (string.IsNullOrEmpty(formulaTemp))
            {
                formulaTemp = formula;
            }
            else
            {
                formulaTemp = formulaResult;
            }

            formulaResult = GetInternalFormula(formulaTemp);

        } while (formulaResult != formulaTemp);

        if (!string.IsNullOrEmpty(formulaTemp))
        {
            formula = formulaTemp;
        }
    }
    finally
    {
        stopwatch.Stop();
    }

    return formula;
}

public override string GetInternalFormula(string formula)
{
    try
    {
        var expressionMathEval = new Expression(formula, ExpressionOptions.DecimalAsDefault)
        {
            CultureInfo = TargetCulture,
        };

        if (expressionMathEval.HasErrors()) 
        {
            string errorFormula = expressionMathEval.Error?.Message ?? "Unknown syntax error";                
            throw new InvalidOperationException($"{nameof(MathEval)}: There are syntax errors in the formula: {formula} - error(s): {errorFormula}");
        }

        var listVariablesName = expressionMathEval.GetParameterNames();

        foreach (string item in listVariablesName)
        {
            if (UtilsPayroll.IsPayrollEvent(item))
            {
                  // Código omitido ...
            }
        }
    }
    catch (Exception ex) when (ex is not InvalidOperationException)
    {
        throw new InvalidOperationException($"{ex.Message}: {formula}", ex);
    }     

    return formula;
}
```

### 2. Governança de Cultura e Isolamento Thread-Safe

Como motores de expressões matemáticas operam sob o padrão de formatação decimal americano (`en-US`), cada instância de `NCalc.Expression` é inicializada de forma isolada com `CultureInfo = TargetCulture` e `ExpressionOptions.DecimalAsDefault`. Essa abordagem elimina mutações globais na `Thread.CurrentThread`, garantindo execução 100% *thread-safe* sem efeitos colaterais entre requisições concorrentes.

### 3. Mecanismo Dinâmico de Avaliação (Engine de Fórmulas)

Para a resolução de expressões matemáticas complexas e fórmulas dinâmicas de eventos (ex: cálculo de médias, adicionais e reflexos), a camada de **Infrastructure** foi blindada contra acoplamentos prematuros utilizando padrões comportamentais:

* **Template Method Pattern (`MathEval`):** Centraliza o fluxo crítico de execução, garantindo o isolamento cultural por instância do `NCalc`, validação sintática prévia da AST e extração automática de identificadores (`GetParameterNames()`).
* **Hook Method (`PreProcessExpression`):** Permite que extensões específicas de negócio (como `MathEvalPayrollEvent`) interceptem, expandam subfórmulas encadeadas e resolvam tokens inline (como variáveis `Var*` e referências quantitativas com sufixo `R`, ex: `PR001R`) sem violar o **Princípio Aberto/Fechado (OCP)**.
* **Mecanismo de Resiliência (Circuit Breaker Preventivo):** Implementação de monitoramento de tempo via `Stopwatch`. Caso a expansão dinâmica de fórmulas ultrapasse o teto configurado, a execução é abortada imediatamente com uma `TimeoutException`, prevenindo travamentos causados por referências cíclicas infinitas.

### Decisões de Otimização de Memória e I/O

* **Internalização de Metadados e Indexação $O(1)$:** Variáveis corporativas (`PayrollVariable`) e regras de eventos (`PayrollEvent`) foram internalizadas diretamente no ciclo de vida do `PayrollEnterpriseDto`. No loop de liquidação, o motor utiliza `ToLookup` e `Dictionary` para buscas em tempo constante $O(1)$, evitando varreduras lineares $O(N^2)$ e reduzindo alocações desnecessárias no Heap.

### 🛡️ State Tracking e Resiliência contra Input Humano

* **Blindagem de Entrada Manual (State Tracking):** O motor de cálculo implementa o padrão *State Tracking* através das propriedades `IsReferenceChanged` e `IsValueChanged`. Isso elimina a técnica frágil de checagem bi-direcional baseada em valores nulos ou zerados (`> 0`). Se o usuário fixar manualmente um valor (inclusive R$ 0,00), o motor detecta a intenção de alteração através de guarda antecipada (Short-Circuit Evaluation) e preserva o input humano intacto, abortando recomputações desnecessárias.
* **Eliminação de Strings Mágicas com Tipagem Forte compilada:** Os metadados de identificação como rubricas e variáveis de sistema foram convertidos em `Enums` centralizados (`EPayrollEventCode` e `EPayrollVariableCode`). No entanto, os metadados cadastrais e as strings de fórmulas retêm tipos primitivos (`string`) para viabilizar buscas textuais via Regex de alto desempenho. O acoplamento seguro é feito via operador `nameof()` em tempo de compilação, blindando o ecossistema e gerando erros explícitos de compilação caso algum identificador mude.
* **Normalização Estrita de DTOs de Domínio:** Removeu-se metadados estáticos de configuração (ex: `Formula`, `CalculationType`) do `EmployeePaySlipDto`. O holerite armazena puramente o *fato operacional*, e o motor cruza o `EventCode` com o cache corporativo hospedado centralmente no `PayrollEnterpriseDto.ListPayrollEvent` via buscas indexadas `O(1)`.

## 📊 Benchmark de Execução (Prova de Conceito)

Abaixo está o resultado real obtido na execução do pipeline de cálculo para múltiplos vínculos contratuais (Mensalista e Horista), validando a resolução simultânea de **fórmulas dinâmicas (`NCalc`)**, **classes compiladas (Eventos (`IEventClassCompiled`) e Variáveis (`IVariableClassCompiled`))**, **teto previdenciário** e **cadeia de dependências tributárias (`IN001` -> `DE015`; `IN002`  -> `DE018`)**:

## Como Executar Localmente

```bash
dotnet run --project src/Payroll.Engine.API
```

```text
=== STARTING EVENT ENGINE BENCHMARK (PoC) ===                                                                                                                                                             
=== INPUT DATA LOADED SUCCESSFULLY ===                                                                                                                                                                    
=== STARTING PAYROLL CALCULATION PIPELINE ===                                                                                                                                                             
=== PAYROLL CALCULATION PIPELINE EXECUTED SUCCESSFULLY ===                                                                                                                                                
=== PAYROLL CALCULATOR INSTANTIATED SUCCESSFULLY ===                                                                                                                                                      
|----------------------------------------------------------------------------------------------------|                                                                                                    
|                                       REPORT PAYROLL ENGINE                                        |                                                                                                    
| Generation Mode: Monthly                          Payment Date: 05/11/2026                         |                                                                                                    
|----------------------------------------------------------------------------------------------------|                                                                                                    
|                          Performing calculations for the company (No. 1)                           |                                                                                                    
|----------------------------------------------------------------------------------------------------|                                                                                                    
|                            Performing calculation for Employee (No. 1)                             |                                                                                                    
|----------------------------------------------------------------------------------------------------|                                                                                                    
|                                                |         Earning         |        Deduction        |                                                                                                    
| Event    | Description                         | Reference  | Value      | Reference  | Value      |                                                                                                    
|----------------------------------------------------------------------------------------------------|
| PR001    | Salary Base                         |      30,00 |   5.000,29 |            |            |
| PR002    | Overtime 50%                        |      10,15 |     349,42 |            |            |
| PR020    | Allowance                           |       1,00 |     800,00 |            |            |
| PR030    | Vacation                            |      20,00 |   3.333,53 |            |            |
| PR031    | Vacation OneThird                   |       0,00 |   1.111,18 |            |            |
| PR050    | Extra Bonus                         |       2,00 |     333,35 |            |            |
| DE001    | Absences Deduction                  |            |            |       3,00 |     151,92 |
| DE015    | INSS                                |            |            |      14,00 |     837,78 |
| DE018    | IRRF                                |            |            |      22,50 |     329,27 |
|----------------------------------------------------------------------------------------------------|
|  Base INSS |  Base IRRF |  Base FGTS |  Fund FGTS |       Earning |     Deduction |     Net Salary |
|  10.442,50 |   5.197,79 |   9.794,42 |     783,55 |     10.927,77 |      1.318,97 |       9.608,80 |
|----------------------------------------------------------------------------------------------------|
|                            Performing calculation for Employee (No. 2)                             |
|----------------------------------------------------------------------------------------------------|
|                                                |         Earning         |        Deduction        |
| Event    | Description                         | Reference  | Value      | Reference  | Value      |
|----------------------------------------------------------------------------------------------------|
| PR001    | Salary Base                         |     200,00 |  10.128,00 |            |            |
| PR003    | Overtime 75%                        |       5,30 |     487,41 |            |            |
| DE015    | INSS                                |            |            |      14,00 |     837,78 |
| DE018    | IRRF                                |            |            |      27,50 |   1.803,89 |
| IN020    | Test: No Incidence Base             |       0,00 |      15,85 |            |            |
| ID002    | Test: Heath Care                    |       1,00 |     526,67 |            |            |
|----------------------------------------------------------------------------------------------------|
|  Base INSS |  Base IRRF |  Base FGTS |  Fund FGTS |       Earning |     Deduction |     Net Salary |
|  10.615,41 |  10.615,41 |  10.615,41 |     849,23 |     10.615,41 |      2.641,67 |       7.973,74 |
|----------------------------------------------------------------------------------------------------|


|----------------------------------------------------------------------------------------------------|
|                                            Occurrences                                             |
|----------------------------------------------------------------------------------------------------|
| Enterprise | Employee   | Event    | Description                         | Message                 |
|----------------------------------------------------------------------------------------------------|
| 1          | 2          | ID001    | Test: Failure PayrollCalculation    | No processed            |
|----------------------------------------------------------------------------------------------------|
=== PIPELINE EXECUTED SUCCESSFULLY ===
```

### Precisão Contábil e Padronização de Arredondamento

Em motores de cálculo de folha de pagamento, a ausência de uma regra centralizada de arredondamento (misturando `MidpointRounding.ToEven`, `AwayFromZero`, truncamentos manuais ou valores não arredondados) gera divergências de centavos entre os eventos do holerite, as bases acumuladoras (`IN001`, `IN002`, `IN003`) e os encargos tributários.

Para eliminar essa classe de falha por design, a engine encapsula o arredondamento diretamente nos *Layer Supertypes* (`EventClassCompiled.SetValue` e `VariableClassCompiled.SetValue`) por meio do utilitário `HelperPayrollCalculation.PayrollRoundValue`:

* **`Standard` (`MidpointRounding.AwayFromZero`):** Padrão contábil aplicado automaticamente às rubricas gerais e variáveis de cálculo.
* **`Taxes` (Truncamento na 2ª casa decimal):** Aplicado automaticamente aos eventos mapeados no catálogo tributário (`TaxEventCodeCatalog`, como INSS `5102` e IRRF `5220`), assegurando conformidade fiscal.
* **`ZeroDecimalPlaces` / `NoRound`:** Suporte explícito para referências inteiras ou preservação de precisão intermediária.

---

## ✅ Testes Automatizados e Garantia de Qualidade

A solução conta com uma suíte de **19 testes unitários** (`xUnit`, `Moq` e `FluentAssertions`) em `tests/Payroll.Engine.Tests`, protegendo os invariantes críticos do motor contra regressões:

```bash
dotnet test
```

* **`PayrollRoundingTests` (Domain):** Valida o arredondamento padrão contábil (`AwayFromZero`), o truncamento tributário (`Taxes`) e a consulta `O(1)` no catálogo fiscal (`TaxEventCodeCatalog`).
* **`HourConversionTests` (Domain):** Valida a conversão bidirecional entre horas relógio (sexagesimal) e decimais (`10,15` -> `10,25`), virada de 60 minutos e bloqueio de formatos inválidos.
* **`MathEvalResilienceTests` (Infrastructure):** Valida fórmulas condicionais com sufixo de referência (`PR001R`) e o acionamento preventivo do **Circuit Breaker** contra loops infinitos e expansão excessiva de expressões.
* **`PayrollPipelineTests` (Application & Infrastructure):** Valida o contrato do caso de uso (`CalculatePayrollUseCase` via `Moq`) e a liquidação completa ponta a ponta (`DataLoad`), conferindo impostos, bases acumuladoras e o isolamento de ocorrências não processadas (`ID001`).

---

## 📂 Documentação Adicional
* Para guias de instalação, comandos do .NET CLI e setup do ambiente local, consulte o [CONTRIBUTING.md](./CONTRIBUTING.md).
* Para detalhes aprofundados sobre a engenharia de parsing matemático e tratamento de expressões, consulte o [Guia do Motor de Cálculos (docs/matheval-engine.md)](./docs/matheval-engine.md).
* Para visualizar o detalhamento completo dos cenários calculados e o relatório tabular gerado no terminal, consulte o [Demonstrativo de Execução (docs/BENCHMARK.md)](./docs/BENCHMARK.md).

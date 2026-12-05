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

# 📄 Guia do Motor de Cálculos (MathEval Engine)

Este documento detalha a engenharia por trás do motor de avaliação de expressões matemáticas dinâmicas e do ecossistema de cálculo compilado do `Payroll.Engine`. O motor é responsável por interpretar fórmulas complexas e regras fiscais de folha de pagamento em tempo de execução com foco em isolamento, resiliência, precisão contábil e alta performance.

---

## Design Arquitetural

O design foi projetado para respeitar os princípios **SOLID**, especificamente o **SRP** (Princípio de Responsabilidade Única) e o **OCP** (Princípio Aberto/Fechado), mitigando acoplamentos prematuros entre a infraestrutura de parsing e as regras mutáveis de negócio da Folha de Pagamento:

```text
┌────────────────────────┐
│       IMathEval        │ (Interface)
└───────────┬────────────┘
            │
            ▼
┌────────────────────────┐
│        MathEval        │ (Classe Abstrata / Core Infra)
└───────────┬────────────┘
            │
 ┌──────────┴────────────┐
 │      Hook Method      │
 │  PreProcessExpression │
 └──────────┬────────────┘
            │ (Override)
            ▼
┌────────────────────────┐
│  MathEvalPayrollEvent  │ (Classe Concreta / Regra de Negócio)
└────────────────────────┘
```

---

### 1. Template Method Pattern (`MathEval`)

A classe abstrata `MathEval` dita o esqueleto algorítmico do fluxo de cálculo no método `Calculate(string expression)`. Ela gerencia centralizadamente:
* **Validação Fast-Fail:** Verificação inicial de nulidade ou expressão vazia.
* **Isolamento Cultural Thread-Safe:** Configura `ExpressionOptions.DecimalAsDefault` e `CultureInfo = TargetCulture` (`en-US`) diretamente na instância de `NCalc.Expression`, eliminando mutações globais na `Thread.CurrentThread` e garantindo execução 100% *thread-safe* em ambientes concorrentes.
* **Descoberta Automática de Parâmetros (AST):** Extrai dinamicamente os identificadores da Árvore de Sintaxe Abstrata via `GetParameterNames()` e delega sua resolução ao método polimórfico `GetFormulaVariableValue(string variableName)`.
* **Preservação de Stack Trace:** Captura e relança exceções enriquecidas sem perda da pilha original (`throw;` em conformidade com a regra CA2200 do .NET).

### 2. Hook Method (`PreProcessExpression`)
Para eliminar *workarounds* e manter a infraestrutura base 100% agnóstica ao domínio de RH, foi introduzido o método protegido:

```csharp
protected virtual string PreProcessExpression(string expression)
```

Por padrão, o core de infraestrutura não altera a string. A classe concreta `MathEvalPayrollEvent` estende este método via `override` para interceptar, expandir subfórmulas encadeadas e resolver tokens inline (como variáveis `Var*` e referências quantitativas com sufixo `R`, ex: `PR001R`) antes de submetê-las ao interpretador.

---

## 🛡️ Mecanismo de Resiliência & Circuit Breaker

Processamentos de folha de pagamento lidam com volumetria massiva e fórmulas criadas dinamicamente por usuários. O maior risco neste cenário é a criação de **referências cíclicas infinitas** (Exemplo: Evento A depende do Evento B, que por sua vez aciona o Evento A).

Para mitigar ataques de negação de serviço internos (DoS) e travamento de threads, o método `GetFormula` implementa um **Circuit Breaker Preventivo por Timeout**:
* **Monitoramento Ativo:** Um `Stopwatch` monitora o loop iterativo de expansão de subfórmulas dinâmicas.
* **Teto Limite:** Se o tempo gasto na expansão ultrapassar o limite configurado (**10.000 milissegundos / 10 segundos**), o circuito abre.
* **Abortagem Segura:** Uma `TimeoutException` é disparada imediatamente, interrompendo o loop infinito e protegendo os recursos computacionais do servidor.

---

## ⚡ Robustez e Governança de Dados no C# .NET

* **Tipagem Segura:** Retorno estrito em `decimal` (`ExpressionOptions.DecimalAsDefault`) para evitar os clássicos erros de arredondamento de ponto flutuante binário (`double`) em sistemas financeiros.
* **Refatoração Segura com `nameof()`:** Mensagens de exceção e mapeamentos de tokens utilizam `nameof(...)` em tempo de compilação, eliminando strings literais engessadas (*magic strings*).
* **Imutabilidade e Tipagem Estrita:** Os DTOs de geração (`EmployeePaySlipDto`, `PayrollCalculationDataDto`, etc.) são hospedados na camada de Domínio para consumo seguro pela Infraestrutura.
* **Abolição de Nulls para Flags:** O campo `EventValue` é definido como `decimal` puro (não-nulável), eliminando *workarounds* que utilizavam nulidade como flag de controle. A intenção de edição manual é controlada explicitamente pelas flags `IsReferenceChanged` e `IsValueChanged` (*State Tracking*).
* **Coesão por Contexto:** Os enums de controle são segregados em contextos isolados (`PayrollEventEnum`, `PayrollGenerationEnum` e `PayrollVariableEnum`), centralizando metadados fiscais e operacionais nos seus respectivos escopos.

---

## 🔄 Isolamento de Escopo e Polimorfismo via `IEventClassCompiled`

Para suportar o crescimento orgânico de regras de negócio complexas (como Salário Base, Férias, INSS, IRRF e Bases Fiscais) sem inflar o orquestrador principal, o motor adota o padrão **Strategy polimórfico** encapsulado na interface `IEventClassCompiled`:

* **Imunidade a Estados Residuais (`ResetPropertiesValue`):** Como o motor opera em loops de alta volumetria reaproveitando estruturas na memória, cada classe especialista limpa seus registradores internos antes de computar o contrato atual do funcionário.
* **Inteligência Léxica Inline (`GetEventValue`):** Permite que o motor de expressões matemáticas intercepte tokens de rubricas (incluindo o sufixo `R`, como `PR001R`) e resolva polimorficamente se a fórmula solicita a dimensão quantitativa (`Reference`) ou financeira (`Value`) do evento.

### 🧬 Descentralização Léxica via Classes Especialistas (`[EventCode]Event`)
Seguindo o princípio de Responsabilidade Única (SRP), o motor extingue o acúmulo de `if`/`switch` de negócio dentro do orquestrador principal, delegando a computação para componentes especializados que seguem a convenção estrita `[EventCode]Event` (ex: `PR001Event`, `PR030Event`, `DE015Event`, `DE018Event`, `IN001Event`..`IN003Event`).
* **Isolamento de Domínio:** Cada classe especialista encapsula exclusivamente as variáveis e regras necessárias para a sua própria resolução financeira.
* **Extensibilidade Aditiva:** A introdução de novas rubricas compiladas passa a ser puramente aditiva, eliminando o risco de regressão nas regras existentes.

### 🏭 Desacoplamento de Catálogo via `BaseFactoryEventClassCompiled` e `FactoryEventClassCompiled`
* **Blindagem do Motor Principal (OCP):** O método `GetInstanceEventClassCompiled` atua como engrenagem central de validação e captura, delegando a instanciação concreta para `CreaterInstanceEventClassCompiled` e a validação sintática para `IsValidEventClassCompiled`.
* **Isolamento de Erros de Escopo:** O uso de `ArgumentOutOfRangeException` no `switch` garante que qualquer rubrica habilitada no catálogo tenha sua implementação física obrigatoriamente mapeada.
* **Evolução Incremental Segura:** A arquitetura permite evoluir regras via stubs temporários ou migrar fórmulas dinâmicas para classes compiladas (`ClassCompiled`) de forma gradual e sem impacto no pipeline.

### 🧳 Contexto Unificado via Parameter Object (`PayrollCalculationDataDto`)
* **Resolução de Precedências e Bases Inter-Eventos:** Encapsula a projeção completa do holerite (`List<EmployeePaySlipDto>`), permitindo que eventos de desconto ou informativos (como INSS e IRRF) consultem em memória o resultado de rubricas de provento já calculadas.
* **Estabilidade de Assinaturas:** Evita o antipadrão de *Long Parameter List* nos construtores das fábricas e das classes especialistas.

### 🏛️ Fachada Autônoma e Auto-Roteamento (`EventClassCompiled` Self-Proxy)
* **Abstração Total de Acoplamento:** O `EventCalculator` interage exclusivamente com a fachada `EventClassCompiled`, desconhecendo detalhes de instanciação das fábricas.
* **Parsing Léxico de Sufixos (`GetEventValue`):** Isola o código raiz de 5 caracteres (`UtilsPayroll.IsPayrollEventRoot`) de marcadores como o sufixo `R`, automatizando a leitura de referências quantitativas dentro de fórmulas.
* **Ponte de Escopo Selada (`AccessibleFactoryEventClassCompiled`):** Classe aninhada privada e selada dentro da supertipo que atua como adaptador de acesso cirúrgico à fábrica protegida, impedindo instanciações desordenadas fora da fachada.

### 🛡️ Barreira de Estado e Ciclo de Vida via `EventClassCompiledCalculator`
* **Inversão de Controle Sequencial:** Garante que `ResetPropertiesValue()` seja executado obrigatoriamente antes de `Calculate()`, prevenindo contaminação de estado (*Dirty State*) entre colaboradores.
* **Ponto Único de Telemetria e Auditoria:** Centraliza o disparo polimórfico para futuras métricas de desempenho ou logs fiscais.

### 🔑 Compartilhamento de Escopo via Estados Protegidos (`protected`)
* **Redução de Boilerplate:** As subclasses herdeiras acessam diretamente `_enterprise`, `_employee`, `_paySlip` e `_listPaySlipEmployee` na supertipo de camada (`EventClassCompiled` e `VariableClassCompiled`), mantendo os métodos privados de cálculo (`MonthlyCalculate`, `HourlyCalculate`, `GetValueVacation`) limpos e de baixa complexidade ciclomática.
* **Encapsulamento de Saída e Arredondamento:** Toda mutação de saída passa obrigatoriamente por `SetReference`, `SetValue` e `SetIsProcessed`, aplicando automaticamente o padrão contábil ou fiscal via `HelperPayrollCalculation.PayrollRoundValue`.

### 🎯 Otimização de Resolução Léxica via Ponteiros de Escopo Contextuais

Para extinguir varreduras lineares (`O(N)`) redundantes por predicados de texto dentro de cada classe especialista herdeira, o motor evoluiu o objeto de parâmetros para adotar uma estratégia de **Ponteiro de Escopo Dinâmico** através da propriedade `EmployeePaySlip`.

* **Acesso em Tempo Constante (`O(1)`):** O orquestrador da folha assume a responsabilidade de alternar a referência do contracheque atual no DTO de contexto milissegundos antes de acionar a fachada. Como resultado, subclasses concretas (como `PR001Event`) passam a ler metadados como `IsReferenceChanged` e `IsValueChanged` de forma direta e sem latência de busca em coleções na Heap.
* **Legibilidade via Clean Code Dividido:** A segregação das regras contábeis em métodos privados especializados de grão fino (`MonthlyCalculate` e `HourlyCalculate`) isola os fluxos de exceção da legislação trabalhista, blindando o ecossistema contra complexidade ciclomática.

### ⚡ Indexação em Memória e Complexidade Algorítmica (`ToLookup` vs. `ToDictionary`)

Em cenários de alta volumetria (milhares de colaboradores e dezenas de eventos por competência), realizar buscas lineares (`.Where()` ou `.FirstOrDefault()`) dentro do loop principal de liquidação degrada o desempenho para complexidade quadrática `O(N*M)`. Para garantir escalabilidade no `PayrollCalculator`, o motor paga um custo único inicial de indexação `O(N)` construindo tabelas hash na memória antes do processamento:

* **Agrupamento 1:N Imutável com `ToLookup` (`paySlipsLookup`):** Indexa os lançamentos do holerite pela chave composta `{ EnterpriseId, EmployeeId }`. Além de garantir acesso em tempo constante `O(1)` para coleções de eventos por colaborador, o `ToLookup` oferece **resiliência silenciosa (*Null-Safety*)** — caso um colaborador ativo não possua eventos lançados na competência, a consulta retorna uma coleção vazia sem lançar exceções ou exigir verificações prévias.
* **Catálogo 1:1 com Invariante de Integridade via `ToDictionary` (`enterpriseEventsMap`):** Indexa as definições corporativas das rubricas (`PayrollEvent`) por `EventCode`. Como cada código de rubrica deve ser estritamente único na empresa, o `ToDictionary` atua também como uma **barreira de integridade (*Fast-Fail*)**, disparando erro imediato caso existam configurações duplicadas antes de iniciar qualquer cálculo financeiro.
* **Materialização Contígua por Colaborador (`ToList`):** Dentro do laço individual do colaborador, o subconjunto recuperado do `ToLookup` é materializado uma única vez em um vetor contíguo (`currentPaySlips`). Isso permite aplicar a ordenação de precedência contábil (`PR`, `DE`, `IN`, `ID`) e realizar múltiplas leituras cruzadas (bases de INSS, IRRF e FGTS) sem reavaliar filtros LINQ.

---

## 🧩 Simetria de Infraestrutura: Motor de Variáveis (`IVariableClassCompiled`)

Para evitar duplicação de lógica nas fórmulas dinâmicas (como cálculo de salário proporcional, horas contratuais, referência apontada e dias comerciais), a arquitetura replica exatamente o mesmo padrão fabril e de fachada dos eventos para o ecossistema de variáveis de sistema:

* **Fábrica Abstrata e Concreta (`BaseFactoryVariableClassCompiled` / `FactoryVariableClassCompiled`):** Instancia sob demanda as 6 variáveis nativas (`VarBaseSalary`, `VarCurrentSalary`, `VarContractualHours`, `VarReportedReference`, `VarReportedValue`, `VarStandardDaysInMonth`) em tempo constante `O(1)`.
* **Orquestrador de Ciclo de Vida (`VariableClassCompiledCalculator`):** Garante a higienização de registradores (`ResetPropertiesValue`) antes de invocar o cálculo polimórfico da variável.
* **Composição entre Variáveis:** Permite que uma variável utilize outra de forma encapsulada (ex: `VarCurrentSalary` delegando a base salarial inicial para `VarBaseSalary` enquanto mantém ciclo de vida independente para evoluções futuras).

---

## ⚖️ Engenharia Fiscal e Tributária do Domínio

### Tipagem Forte de Rubricas e Prefixos (`EPayrollEventCode` & `EPayrollEventType`)
Para eliminar *magic strings* e garantir segurança em tempo de compilação durante a orquestração e estratégias de cálculo, os códigos de eventos (`PR001`, `DE001`, `IN001`) e seus respectivos prefixos jurídicos (`PR`, `DE`, `IN`, `ID`) foram modelados como enums tipados em `: short`. O uso de `nameof()` sobre essas estruturas assegura extração textual em tempo de compilação com alocação zero no *Heap*.

### Conversão Segura e Performática de Enums (`PayrollEvent.ParseEventCode`)
Para evitar *Reflection* redundante e falhas de conversão em tempo de execução, a tradução de strings de rubricas (`"PR001"`) para chaves tipadas (`EPayrollEventCode`) foi centralizada na entidade de domínio utilizando `Enum.TryParse<T>` associado a `Enum.IsDefined(T)`. Essa abordagem elimina o duplo *parsing* (`IsDefined` + `Parse`) e garante *Fast Fail* com exceções semânticas (`ArgumentException`).

### Versionamento Histórico de Tabelas Tributárias (`InssTaxDto` & `IrrfTaxDto`)
As alíquotas progressivas e faixas de isenção (INSS e IRRF) são estruturadas com controle estrito de vigência temporal (`StartDate` e `FinishDate` anulável). Isso permite que o motor de cálculo processe folhas retroativas, complementares ou rescisões aplicando exatamente a legislação vigente na competência (`ReferenceDate`) solicitada, sem necessidade de alterar regras compiladas.

### Motor de Tributação Progressiva (`UtilsTaxCalculation`)
Implementação nativa das regras fiscais brasileiras de **INSS (Alíquotas Progressivas por Faixa com Teto)** e **IRRF (Alíquota Efetiva com Parcela a Deduzir)**. O algoritmo itera sobre as faixas ordenadas aplicando fatiamento matemático (`Math.Min`) sobre cada degrau salarial e arredondamento contábil estrito (`MidpointRounding.AwayFromZero` / truncamento fiscal via `TaxEventCodeCatalog`), garantindo precisão absoluta de centavos em auditorias fiscais.

### Encapsulamento de Regras Legais e Regimes Fiscais (`CompiledEvents`)
Para eventos sujeitos a legislações complexas e mutáveis, o motor delega o cálculo para classes compiladas especialistas (`PR001Event`, `PR030Event`, `DE015Event`, `DE018Event`). A arquitetura respeita estritamente os regimes tributários vigentes:
* **INSS (`DE015Event`):** Apurado sob o **Regime de Competência** (`ReferenceDate`) sobre a base acumuladora `IN001`.
* **IRRF (`DE018Event`):** Apurado sob o **Regime de Caixa** (`PaymentDate`), deduzindo automaticamente a contribuição previdenciária (`DE015`) da base tributável (`IN002`).

### Apuração Polimórfica de Bases Tributárias (`EventIncidenceCalculation`)
Para calcular as bases acumuladoras exigidas pela legislação trabalhista e previdenciária (**IN001** para INSS, **IN002** para IRRF e **IN003** para FGTS) sem duplicar algoritmos de varredura sobre os lançamentos do holerite, o motor adota uma abordagem funcional baseada em **Predicados Dinâmicos (`Func<EmployeePaySlipDto, bool>`)**.

* **Segregação de Natureza Contábil:** Antes da soma tributária, os eventos do holerite são particionados entre **Proventos (`PR`)** e **Descontos (`DE`)**, garantindo que rubricas redutoras (como faltas e atrasos) abatam automaticamente a base de incidência dos proventos tributáveis.
* **Desacoplamento por Predicado:** O algoritmo central (`EventCalculationByIncidence`) recebe a regra de incidência como um delegate (`x => x.HasINSS`, `x => x.HasIRRF`, `x => x.HasFGTS`), permitindo adicionar novos encargos fiscais no futuro sem alterar o núcleo de soma e subtração (Princípio Aberto/Fechado - **OCP**).
* **Cadeia de Dependência Fiscal:** A segregação explícita entre `IN001` (Base INSS) e `IN002` (Base IRRF) permite que o cálculo do Imposto de Renda (`DE018`) apure a base líquida exata subtraindo a contribuição previdenciária oficial (`DE015`) dos rendimentos tributáveis (`IN002`).

### 🔀 Roteamento Polimórfico e Consolidação Quantitativa (`EventCalculator`)

O `EventCalculator` atua como o núcleo de decisão de cada lançamento individual do holerite, unificando as três estratégias de cálculo do domínio em um fluxo determinístico:

* **Guarda Antecipada (*Short-Circuit* para Input Manual):** Antes de acionar qualquer motor de cálculo, verifica se a rubrica é do tipo `NoFormula` ou se ambas as dimensões (`IsReferenceChanged` e `IsValueChanged`) foram fixadas manualmente pelo operador. Nesse caso, aplica apenas a padronização de arredondamento e encerra a execução imediatamente.
* **Despacho Polimórfico (`ClassCompiled` vs. `Formula`):** Roteia regras fiscais complexas para a fachada compilada (`EventClassCompiled`) e expressões dinâmicas para o interpretador (`MathEvalPayrollEvent`). Caso uma rubrica não possua estratégia válida, o método `NoProcessedEvent` preserva os dados originais com `IsProcessed = false`, isolando a ocorrência para auditoria no relatório final sem interromper o cálculo dos demais colaboradores.
* **Multiplicação Automática por Bases Quantitativas (`EventCalculationBaseReferenceCatalog`):** Rubricas configuradas com base de cálculo em **Hora**, **Dia** ou **Unidade** (`ECalculationBase.Hour`, `Day`, `Unit`) têm suas fórmulas expressas estritamente em **valor unitário** (ex: valor de 1 hora extra ou 1 dia de falta). No fechamento do `EventCalculator`, o catálogo valida em tempo constante `O(1)` se a base exige multiplicação pela referência quantitativa (`Value *= Reference`) e aplica o arredondamento contábil final (`PayrollRoundValue`).

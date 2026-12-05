# 📊 Benchmark e Demonstrativo de Execução (`ReportPaySlip`)

Este documento apresenta a saída real gerada pela execução do pipeline de liquidação da `Payroll.Engine` (`dotnet run --project src/Payroll.Engine.API`), validando o processamento simultâneo de múltiplos regimes contratuais, fórmulas dinâmicas, regras tributárias progressivas e rastreabilidade de ocorrências.

---

## Como Executar Localmente

```bash
dotnet run --project src/Payroll.Engine.API
```

---

## Cenários Validados na Execução

### Colaborador No. 1 (Regime Mensalista — 30 dias comerciais)
* **`PR001` (Salary Base):** Cálculo compilado (`ClassCompiled`) de salário base mensal (`R$ 5.000,29`).
* **`PR002` (Overtime 50%):** Fórmula dinâmica `(VarBaseSalary / VarContractualHours) * 1.5` com entrada em **hora relógio (`10,15` = 10h15min)** convertida internamente para **hora decimal (`10,25`)** e exibida novamente como `10,15` no contracheque (`R$ 349,42`).
* **`PR020` (Allowance):** Lançamento manual (`NoFormula`) preservado via *State Tracking* (`R$ 800,00`).
* **`PR030` (Vacation) & `PR031` (Vacation OneThird):** Férias calculadas via classe compilada (`20` dias = `R$ 3.333,53`) e adicional de 1/3 calculado via fórmula referenciando a própria rubrica `PR030 / 3` (`R$ 1.111,18`).
* **`PR050` (Extra Bonus):** Fórmula condicional utilizando o **sufixo `R`** (`if(PR001R <> 0, VarCurrentSalary / PR001R, 0) * VarReportedReference`) para apurar 2 dias proporcionais (`R$ 333,35`).
* **`DE001` (Absences Deduction):** Desconto de 3 dias de faltas abatendo automaticamente as bases tributárias de INSS e IRRF (`R$ 151,92`).
* **`DE015` (INSS) (`R$ 837,78`) & `DE018` (IRRF) (`R$ 329,27`):** Apuração progressiva por faixas com teto previdenciário e truncamento fiscal (`TaxEventCodeCatalog`), respeitando Regime de Competência (`IN001`) e Regime de Caixa (`IN002`).
* **Consolidação Fiscal & Líquida:** Apuração automática de `Base INSS` (`10.442,50`), `Base IRRF` (`5.197,79`), `Base FGTS` (`9.794,42`), `Fund FGTS 8%` (`783,55`) e `Net Salary` (`9.608,80`).

### Colaborador No. 2 (Regime Horista — 200h contratuais + Ocorrências)
* **`PR001` (Salary Base):** Cálculo horário (`200,00h` = `R$ 10.128,00`).
* **`PR003` (Overtime 75%):** Hora extra 75% com apontamento sexagesimal (`5,30` = 5h30min → `5,50h` decimais = `R$ 487,41`).
* **`IN020` & `ID002` (Informativos Especiais):** Demonstração de rubricas informativas que não alteram as bases acumuladoras nem o salário líquido (`Net Salary: 7.973,74`).
* **`ID001` (Occurrences — `No processed`):** Rubrica sem regra configurada isolada automaticamente no painel de ocorrências sem interromper o cálculo do lote.

---

## Saída Real do Terminal

```text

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
| ID002    | Test: Health Care                   |       1,00 |     526,67 |            |            |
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

=== PIPELINE EXECUTADO COM SUCESSO ===
```

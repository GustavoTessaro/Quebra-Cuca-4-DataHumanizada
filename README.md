# Data Humanizada

Projeto desenvolvido em **C# com .NET 10** com o objetivo de converter o intervalo entre duas datas em uma descrição textual de fácil leitura em português.

O programa recebe uma data informada pelo usuário e calcula quanto tempo se passou até uma data de referência.

Para este exercício, a data de referência utilizada é:

```text
18/06/2026 00:00:00
```

## Exemplo

Entrada:

```text
17/06/2026 23:59:30
```

Saída:

```text
Há 30 segundos
```

Outro exemplo:

```text
11/05/2026
```

Saída:

```text
Um mês e uma semana atrás
```

---

## Tecnologias utilizadas

* C#
* .NET 10
* xUnit
* Microsoft.NET.Test.Sdk

Não foram utilizadas bibliotecas externas para realizar o cálculo das datas. O projeto utiliza os próprios recursos da classe `DateTime` do .NET.

---

## Estrutura do projeto

A solução é dividida em dois projetos principais:

```text
DataHumanizada
│
├── DataHumanizada
│   ├── Program.cs
│   ├── DataHumanizada.cs
│   └── DataHumanizada.csproj
│
├── DataHumanizada.Tests
│   ├── DataHumanizadaTests.cs
│   └── DataHumanizada.Tests.csproj
│
└── DataHumanizada.slnx
```

### `Program.cs`

É o ponto de entrada da aplicação.

Sua responsabilidade é:

* apresentar o programa ao usuário;
* informar a data de referência;
* receber uma data pelo console;
* validar o formato informado;
* chamar o método responsável pela humanização;
* apresentar o resultado;
* tratar entradas inválidas e datas futuras.

Exemplo de execução:

```text
=== Data Humanizada ===
Data de referência: 18/06/2026 00:00:00

Digite uma data (dd/MM/yyyy) ou data e hora (dd/MM/yyyy HH:mm:ss): 16/06/2026

Resultado: Dois dias atrás
```

A validação da entrada é realizada através de:

```csharp
DateTime.TryParseExact(...)
```

Dessa forma, somente datas nos formatos permitidos são aceitas.

---

## `DataHumanizada.cs`

Este arquivo contém a lógica principal da aplicação.

A classe é definida como:

```csharp
public static class DataHumanizada
```

e possui o método:

```csharp
public static string Humanizar(DateTime data, DateTime? referencia = null)
```

O método recebe:

* `data`: data que será analisada;
* `referencia`: data utilizada como momento atual.

Quando nenhuma referência é fornecida, utiliza-se a data definida pelo exercício:

```text
18/06/2026 00:00:00
```

---

## Validação de datas futuras

Antes de calcular a diferença entre as datas, o programa verifica se a data recebida está no futuro.

```csharp
if (data > agora)
{
    throw new ArgumentException(
        "A data informada não pode ser futura.",
        nameof(data)
    );
}
```

Portanto, uma entrada como:

```text
19/06/2026
```

é rejeitada.

---

## Períodos menores que um dia

Para intervalos inferiores a 24 horas é utilizado um `TimeSpan`.

O programa verifica inicialmente os segundos:

```csharp
int segundos = (int)diferenca.TotalSeconds;
```

Depois os minutos:

```csharp
int minutos = (int)diferenca.TotalMinutes;
```

e, por último, as horas:

```csharp
int horas = (int)diferenca.TotalHours;
```

Isso permite produzir resultados como:

```text
Há 30 segundos
Há 5 minutos
Há 4 horas
```

Não são realizados arredondamentos.

---

## Cálculo de anos

Para períodos maiores, primeiro são calculados os anos completos.

A diferença inicial é obtida através dos anos das duas datas.

Depois é utilizado:

```csharp
data.AddYears(anos)
```

para verificar se aquele número de anos realmente foi completado.

Isso é importante porque o cálculo não assume simplesmente que:

```text
1 ano = 365 dias
```

O próprio calendário do .NET é utilizado.

---

## Cálculo de meses

Os meses são calculados através de `AddMonths`.

A implementação sempre utiliza a mesma data-base:

```csharp
while (
    meses < 12 &&
    depoisDosAnos.AddMonths(meses + 1) <= agora
)
{
    meses++;
}
```

Depois é obtida a data correspondente à quantidade completa de meses:

```csharp
DateTime depoisDosMeses =
    depoisDosAnos.AddMonths(meses);
```

Essa abordagem evita erros ao atravessar meses que possuem diferentes quantidades de dias.

Por exemplo:

```text
31/01/2026 → 31/03/2026
```

é interpretado corretamente como:

```text
Dois meses atrás
```

---

## Meses com diferentes quantidades de dias

Não é considerado que um mês possua sempre 30 dias.

O cálculo utiliza:

```csharp
DateTime.AddMonths()
```

permitindo que o próprio .NET considere meses com:

* 28 dias;
* 29 dias;
* 30 dias;
* 31 dias.

Isso também evita arredondamentos incorretos.

---

## Anos bissextos

O projeto também considera anos bissextos.

Datas como:

```text
29/02/2024
```

são processadas utilizando as regras reais do calendário fornecidas pelo `DateTime`.

Existe também um teste específico envolvendo o dia 29 de fevereiro.

---

## Semanas e dias

Após calcular anos e meses completos, são calculados os dias restantes:

```csharp
int dias = (agora - depoisDosMeses).Days;
```

As semanas completas são obtidas através de:

```csharp
int semanas = dias / 7;
```

e os dias restantes:

```csharp
dias %= 7;
```

Por exemplo:

```text
11/05/2026
```

até:

```text
18/06/2026
```

resulta em:

```text
Um mês e uma semana atrás
```

---

## Limite de duas unidades

Um dos requisitos do exercício é apresentar no máximo duas unidades de tempo.

Por exemplo:

```text
Três anos e dois meses atrás
```

é válido.

Por outro lado, uma saída como:

```text
Três anos, dois meses, uma semana e quatro dias atrás
```

não deve ser gerada.

Para isso, a implementação utiliza uma lista:

```csharp
var partes = new List<string>(2);
```

e verifica:

```csharp
partes.Count < 2
```

antes de adicionar novas unidades.

A prioridade utilizada é:

```text
anos
↓
meses
↓
semanas
↓
dias
```

Assim, apenas as duas maiores unidades relevantes são apresentadas.

---

## Singular e plural

O projeto possui métodos auxiliares para gerar corretamente as palavras utilizadas na resposta.

Por exemplo:

```text
Um dia atrás
Dois dias atrás

Uma semana atrás
Duas semanas atrás

Um mês atrás
Dois meses atrás

Um ano atrás
Dois anos atrás
```

O plural de `mês` é tratado separadamente porque sua forma correta é:

```text
meses
```

Além disso, o projeto possui conversão de números para português nos valores utilizados nas respostas.

Exemplos:

```text
Um dia atrás
Dois dias atrás
Três semanas atrás
Dez anos atrás
```

---

## Testes automatizados

Os testes estão localizados no projeto:

```text
DataHumanizada.Tests
```

e utilizam o framework **xUnit**.

Atualmente a solução possui:

```text
29 testes
29 aprovados
0 falhas
```

Os testes verificam, entre outros cenários:

* segundos;
* minutos;
* horas;
* dias;
* semanas;
* meses;
* anos;
* singular e plural;
* data igual à referência;
* datas futuras;
* diferentes quantidades de dias por mês;
* final de mês;
* ano bissexto;
* combinação de anos e meses;
* combinação de meses e semanas;
* combinação de meses e dias;
* limite máximo de duas unidades.

Também são testados todos os exemplos principais fornecidos na especificação do exercício.

---

## Exemplos esperados

Considerando:

```text
Data de referência: 18/06/2026 00:00:00
```

alguns resultados são:

| Entrada               | Resultado                   |
| --------------------- | --------------------------- |
| `17/06/2026 23:59:30` | `Há 30 segundos`            |
| `17/06/2026 23:55:00` | `Há 5 minutos`              |
| `17/06/2026 20:00:00` | `Há 4 horas`                |
| `17/06/2026`          | `Um dia atrás`              |
| `16/06/2026`          | `Dois dias atrás`           |
| `11/06/2026`          | `Uma semana atrás`          |
| `04/06/2026`          | `Duas semanas atrás`        |
| `11/05/2026`          | `Um mês e uma semana atrás` |
| `16/05/2026`          | `Um mês e dois dias atrás`  |
| `18/06/2025`          | `Um ano atrás`              |
| `18/06/2016`          | `Dez anos atrás`            |

---

## Como executar

Primeiro, restaure e compile o projeto:

```bash
dotnet build
```

Depois execute:

```bash
dotnet run --project ./DataHumanizada/DataHumanizada.csproj
```

O programa solicitará uma data pelo terminal.

Exemplo:

```text
Digite uma data (dd/MM/yyyy) ou data e hora (dd/MM/yyyy HH:mm:ss): 04/06/2026
```

Resultado:

```text
Duas semanas atrás
```

---

## Como executar os testes

Na pasta raiz da solução, execute:

```bash
dotnet test
```

O .NET irá compilar o projeto e executar automaticamente os testes do xUnit.

Resultado esperado:

```text
Total: 29
Aprovados: 29
Falhas: 0
```

---

## Regras atendidas

A aplicação atende às seguintes regras do exercício:

* entrada de uma data/hora válida;
* resultado em linguagem natural em português;
* segundos, minutos e horas para períodos inferiores a um dia;
* dias, semanas, meses e anos para períodos maiores;
* consideração dos dias reais de cada mês;
* consideração de anos bissextos;
* ausência de arredondamentos;
* singular e plural;
* no máximo duas unidades na resposta;
* rejeição de datas futuras;
* testes automatizados para os cenários especificados.

---

Projeto desenvolvido como solução para o desafio **Data Humanizada** e como exercício de lógica de programação utilizando C# e .NET.

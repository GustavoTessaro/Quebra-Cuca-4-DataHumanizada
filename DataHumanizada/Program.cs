using System.Globalization;

DateTime referencia = new(2026, 6, 18, 0, 0, 0);

Console.WriteLine("=== Data Humanizada ===");
Console.WriteLine($"Data de referência: {referencia:dd/MM/yyyy HH:mm:ss}");
Console.WriteLine();
Console.Write("Digite uma data (dd/MM/yyyy) ou data e hora (dd/MM/yyyy HH:mm:ss): ");

string? entrada = Console.ReadLine();

if (string.IsNullOrWhiteSpace(entrada))
{
    Console.WriteLine("Entrada inválida.");
    return;
}

string[] formatos =
[
    "dd/MM/yyyy HH:mm:ss",
    "dd/MM/yyyy"
];

CultureInfo cultura = CultureInfo.GetCultureInfo("pt-BR");

if (!DateTime.TryParseExact(
        entrada,
        formatos,
        cultura,
        DateTimeStyles.None,
        out DateTime data))
{
    Console.WriteLine("Entrada inválida. Utilize dd/MM/yyyy ou dd/MM/yyyy HH:mm:ss.");
    return;
}

try
{
    string resultado = DataHumanizada.DataHumanizada.Humanizar(data, referencia);

    Console.WriteLine();
    Console.WriteLine($"Resultado: {resultado}");
}
catch (ArgumentException)
{
    Console.WriteLine();
    Console.WriteLine("Erro: a data informada não pode ser futura.");
}
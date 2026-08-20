namespace DataHumanizada;

public static class DataHumanizada
{
    public static string Humanizar(DateTime data, DateTime? referencia = null)
    {
        DateTime agora = referencia ?? new DateTime(2026, 6, 18, 0, 0, 0);

        if (data > agora)
        {
            throw new ArgumentException("A data informada não pode ser futura.", nameof(data));
        }

        if (data == agora)
        {
            return "Agora mesmo";
        }

        TimeSpan diferenca = agora - data;
        if (diferenca < TimeSpan.FromDays(1))
        {
            int segundos = (int)diferenca.TotalSeconds;
            if (segundos < 60)
            {
                return segundos == 0 ? "Agora mesmo" : $"Há {segundos} segundo{Plural(segundos)}";
            }

            int minutos = (int)diferenca.TotalMinutes;
            if (minutos < 60)
            {
                return $"Há {minutos} minuto{Plural(minutos)}";
            }

            int horas = (int)diferenca.TotalHours;
            return $"Há {horas} hora{Plural(horas)}";
        }

        int anos = agora.Year - data.Year;
        DateTime depoisDosAnos = data.AddYears(anos);
        if (depoisDosAnos > agora)
        {
            anos--;
            depoisDosAnos = data.AddYears(anos);
        }

        int meses = 0;
        while (meses < 12 && depoisDosAnos.AddMonths(meses + 1) <= agora)
        {
            meses++;
        }

        DateTime depoisDosMeses = depoisDosAnos.AddMonths(meses);
        int dias = (agora - depoisDosMeses).Days;
        int semanas = dias / 7;
        dias %= 7;

        var partes = new List<string>(2);
        if (anos > 0)
        {
            partes.Add($"{Numero(anos)} ano{Plural(anos)}");
        }

        if (meses > 0)
        {
            partes.Add($"{Numero(meses)} {Mes(meses)}");
        }

        if (partes.Count < 2 && semanas > 0)
        {
            partes.Add($"{Numero(semanas, feminino: true)} semana{Plural(semanas)}");
        }

        if (partes.Count < 2 && dias > 0)
        {
            partes.Add($"{Numero(dias)} dia{Plural(dias)}");
        }

        string resultado = string.Join(" e ", partes) + " atrás";
        return char.ToUpperInvariant(resultado[0]) + resultado[1..];
    }

    private static string Plural(int valor) => valor == 1 ? "" : "s";

    private static string Mes(int valor) => valor == 1 ? "mês" : "meses";

    private static string Numero(int valor, bool feminino = false)
    {
        if (feminino && valor == 1)
        {
            return "uma";
        }

        if (feminino && valor == 2)
        {
            return "duas";
        }

        return valor switch
        {
            1 => "um",
            2 => "dois",
            3 => "três",
            4 => "quatro",
            5 => "cinco",
            6 => "seis",
            7 => "sete",
            8 => "oito",
            9 => "nove",
            10 => "dez",
            11 => "onze",
            12 => "doze",
            13 => "treze",
            14 => "quatorze",
            15 => "quinze",
            16 => "dezesseis",
            17 => "dezessete",
            18 => "dezoito",
            19 => "dezenove",
            20 => "vinte",
            _ => valor.ToString()
        };
    }
}

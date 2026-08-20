using DataHumanizada;
using Xunit;

namespace DataHumanizada.Tests;

public class DataHumanizadaTests
{
    private static readonly DateTime Referencia = new(2026, 6, 18, 0, 0, 0);

    [Theory]
    [InlineData(2026, 6, 17, 23, 59, 30, "Há 30 segundos")]
    [InlineData(2026, 6, 17, 23, 55, 0, "Há 5 minutos")]
    [InlineData(2026, 6, 17, 20, 0, 0, "Há 4 horas")]
    [InlineData(2026, 6, 17, 0, 0, 0, "Um dia atrás")]
    [InlineData(2026, 6, 16, 0, 0, 0, "Dois dias atrás")]
    [InlineData(2026, 6, 11, 0, 0, 0, "Uma semana atrás")]
    [InlineData(2026, 6, 4, 0, 0, 0, "Duas semanas atrás")]
    [InlineData(2026, 5, 28, 0, 0, 0, "Três semanas atrás")]
    [InlineData(2026, 5, 21, 0, 0, 0, "Quatro semanas atrás")]
    [InlineData(2026, 5, 11, 0, 0, 0, "Um mês e uma semana atrás")]
    [InlineData(2026, 5, 16, 0, 0, 0, "Um mês e dois dias atrás")]
    [InlineData(2025, 6, 18, 0, 0, 0, "Um ano atrás")]
    [InlineData(2016, 6, 18, 0, 0, 0, "Dez anos atrás")]
    public void RetornaDescricaoEsperada(int ano, int mes, int dia, int hora, int minuto, int segundo, string esperado)
    {
        DateTime data = new(ano, mes, dia, hora, minuto, segundo);

        Assert.Equal(esperado, DataHumanizada.Humanizar(data));
    }

    [Fact]
    public void DataIgualAReferenciaRetornaAgoraMesmo()
    {
        Assert.Equal("Agora mesmo", DataHumanizada.Humanizar(Referencia));
    }

    [Theory]
    [InlineData(1, 0, 0, "Há 1 segundo")]
    [InlineData(0, 1, 0, "Há 1 minuto")]
    [InlineData(0, 0, 1, "Há 1 hora")]
    public void UsaSingularParaPeriodosMenoresQueUmDia(int segundos, int minutos, int horas, string esperado)
    {
        DateTime data = Referencia.AddHours(-horas).AddMinutes(-minutos).AddSeconds(-segundos);

        Assert.Equal(esperado, DataHumanizada.Humanizar(data));
    }

    [Fact]
    public void RejeitaDataFutura()
    {
        DateTime dataFutura = Referencia.AddSeconds(1);

        Assert.Throws<ArgumentException>(() => DataHumanizada.Humanizar(dataFutura));
    }

    [Fact]
    public void RespeitaMesesComQuantidadesDiferentesDeDias()
    {
        DateTime data = new(2026, 4, 30);

        Assert.Equal("Um mês e duas semanas atrás", DataHumanizada.Humanizar(data));
    }

    [Fact]
    public void RespeitaAnoBissexto()
    {
        DateTime data = new(2024, 2, 29);

        Assert.Equal("Dois anos e três meses atrás", DataHumanizada.Humanizar(data));
    }

    [Fact]
    public void ConsideraODia29DeFevereiroEmAnoBissexto()
    {
        DateTime data = new(2024, 2, 29);
        DateTime referencia = new(2024, 3, 1);

        Assert.Equal("Um dia atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void PreservaOFinalDoMesAoCalcularDoisMeses()
    {
        DateTime data = new(2026, 1, 31);
        DateTime referencia = new(2026, 3, 31);

        Assert.Equal("Dois meses atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void ConsideraFevereiroComoUmMesAposTrintaEUmDeJaneiro()
    {
        DateTime data = new(2026, 1, 31);
        DateTime referencia = new(2026, 2, 28);

        Assert.Equal("Um mês atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void CalculaDiaRestanteAposUmMesDeFinalDeJaneiro()
    {
        DateTime data = new(2026, 1, 31);
        DateTime referencia = new(2026, 3, 1);

        Assert.Equal("Um mês e um dia atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void CalculaMesAposVinteENoveDeFevereiroEmAnoBissexto()
    {
        DateTime data = new(2024, 2, 29);
        DateTime referencia = new(2024, 3, 31);

        Assert.Equal("Um mês e dois dias atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void ConsideraMesComTrintaDias()
    {
        DateTime data = new(2026, 3, 31);
        DateTime referencia = new(2026, 4, 30);

        Assert.Equal("Um mês atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void PreservaTrintaEUmDeMaioAoAtravessarJunho()
    {
        DateTime data = new(2026, 5, 31);
        DateTime referencia = new(2026, 7, 31);

        Assert.Equal("Dois meses atrás", DataHumanizada.Humanizar(data, referencia));
    }

    [Fact]
    public void RetornaCombinacaoDeAnoEMes()
    {
        DateTime data = new(2023, 12, 18);

        Assert.Equal("Dois anos e seis meses atrás", DataHumanizada.Humanizar(data));
    }

    [Fact]
    public void RetornaNoMaximoDuasUnidades()
    {
        DateTime data = new(2023, 10, 11, 0, 0, 0);

        Assert.Equal("Dois anos e oito meses atrás", DataHumanizada.Humanizar(data));
    }
}

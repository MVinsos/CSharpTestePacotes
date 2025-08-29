using System.Globalization;

namespace CSharpBasico2.Models;


public class Tempo
{
    public void DataHora()
    {
        DateTime dataAtual = DateTime.Now;
        Console.WriteLine(dataAtual.ToString("dd/MM/yyyy HH:mm"));

        DateTime dataNascimento = new DateTime(1993, 5, 25);
        Console.WriteLine(dataNascimento.ToString("dd/MM/yyyy"));

        TimeSpan tempoVida = DateTime.Now - dataNascimento;
        Console.WriteLine($"Dias desde o nascimento: {Math.Floor(tempoVida.TotalDays)} ({tempoVida.TotalDays / 365.25:F1} anos)");

        DateTime dataFutura = dataAtual.AddDays(30).AddHours(5);
        Console.WriteLine($"Data futura: {dataFutura.ToString("dd/MM/yyyy HH:mm")}");
    }

    public void DataCulturaFixada()
    {
        string dataString = "2021-03-15 11:30";

        bool sucesso = DateTime.TryParseExact(
            dataString,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dataConvertida);

            if (sucesso)
            {
                Console.WriteLine($"Data convertida com sucesso: {dataConvertida.ToString("dd/MM/yyyy HH:mm")}");
            }
            else
            {
                Console.WriteLine("Falha na conversão da data.");
            } 
    }
}
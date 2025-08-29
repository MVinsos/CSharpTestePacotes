namespace CSharpBasico2.Models;


public class Valores
{
    public void Moeda()
    {
        decimal valorMonetario = 1050.75m;
        Console.WriteLine($"{valorMonetario:C}");

        double porcentagem = .3421;
        // Console.WriteLine(porcentagem.ToString("P"));
        Console.WriteLine($"{porcentagem:P}");

        long telefone = 11987654321;
        Console.WriteLine(telefone.ToString("(##) #####-####"));

    }

}
namespace CSharpBasico2.Models;

public class Tuplas
{
    public (bool Sucesso, string[] Linhas, int QuantidadeLinhas) LerArquivo(string caminho)
    {
        try
        {
            string[] linhas = File.ReadAllLines(caminho);
            return (true, linhas, linhas.Count());
        }
        catch (Exception)
        {
            return (false, new string[0], 0);
        }
    }

    public void ProcessarArquivo()
    {
        Tuplas arquivo = new Tuplas();
        //É possivel adicionar um _ para ignorar um valor que não será utilizado
        //Ex: var (Sucesso, _, QuantidadeLinhas) = arquivo.LerArquivo("Arquivos/Texto.txt");
        var (Sucesso, Linhas, QuantidadeLinhas) = arquivo.LerArquivo("Arquivos/Texto.txt");

        if (Sucesso)
        {
            Console.WriteLine($"Quantidade de linhas: {QuantidadeLinhas}");
            foreach (var linha in Linhas)
            {
                Console.WriteLine(linha);
            }
        }
        else
        {
            Console.WriteLine("Não foi possível ler o arquivo.");
        }
    }
    
}
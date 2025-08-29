namespace CSharpBasico2.Models;


public class Leitor
{
    public void LerArquivo()
    {
        try
        {
            string[] linhas = File.ReadAllLines("Arquivos/Taexto.txt");

            foreach (var linha in linhas)
            {
                Console.WriteLine(linha);
            }

        }
        catch (Exception ex)
        {

            Console.WriteLine($"Ocorreu um erro ao ler o arquivo. {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Chegou no finally");
        }
    }
}
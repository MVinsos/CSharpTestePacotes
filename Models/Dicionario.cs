namespace CSharpBasico2.Models;


public class Dicionario
{
    public void Estados()
    {
        Dictionary<string, string> estados = new Dictionary<string, string>();

        estados.Add("SP", "São Paulo");
        estados.Add("RJ", "Rio de Janeiro");
        estados.Add("MG", "Minas Gerais");

        //foreach (keyValuePair<string, string> item in estados)
        //OU
        foreach (var item in estados)
        {
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        estados.Remove("BA");
        estados["MG"] = "Minas Gerais - Atualizado";
        Console.WriteLine($"Valor da chave MG: {estados["MG"]}");


        foreach (var item in estados)
        {
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        string chave = "SC";
        Console.WriteLine($"Verificando o elemento {chave}:");
        
        if (estados.ContainsKey(chave))
        {
            Console.WriteLine($"Valor existente para a chave {chave}: {estados[chave]}");
        }
        else
        {
            Console.WriteLine($"Chave {chave} não existe no dicionário");
        }
    }
}
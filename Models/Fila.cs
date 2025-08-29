namespace CSharpBasico2.Models;


public class Fila
{
    Queue<string> fila = new Queue<string>();

    public void FilaPessoas()
    {
        fila.Enqueue("Pessoa 1");
        fila.Enqueue("Pessoa 2");
        fila.Enqueue("Pessoa 3");
        fila.Enqueue("Pessoa 4");

        Console.WriteLine("Pessoas na fila: ");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }
        while (fila.Count > 0)
        {
            Console.WriteLine($"Atendendo {fila.Dequeue()}");
        }
        Console.WriteLine("Não há mais pessoas na fila.");

        fila.Enqueue("Pessoa 5");
        fila.Enqueue("Pessoa 6");
        fila.Enqueue("Pessoa 7");

        while (fila.Count > 0)
        {
            Console.WriteLine($"Atendendo {fila.Dequeue()}");
        }
        Console.WriteLine("Não há mais pessoas na fila.");

    }

    public void PilhaDeCaixas()
    {
        Stack<int> pilha = new Stack<int>();
        pilha.Push(1);
        pilha.Push(2);
        pilha.Push(3);
        pilha.Push(4);

        foreach (var item in pilha)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine($"Removendo a caixa {pilha.Pop()}");

        pilha.Push(5);
        Console.WriteLine($"Caixa n {pilha.Peek()} adicionada a pilha");

        while (pilha.Count > 0)
        {
            Console.WriteLine($"Removendo a caixa {pilha.Pop()}");
        }
    }
}
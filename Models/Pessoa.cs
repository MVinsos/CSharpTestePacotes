namespace CSharpBasico2.Models;

public class Pessoa
{
    public Pessoa(string nome, string sobrenome)
    {
        Nome = nome;
        Sobrenome = sobrenome;
    }

    // public void Deconstruct(out string nome, out string sobrenome)
    // {
    //     nome = Nome;
    //     sobrenome = Sobrenome;
    // }
    private string _nome = string.Empty;
    private int _idade;
    public string Nome
    {
        get => _nome.ToUpper();

        set
        {
            if (value == "")
            {
                throw new ArgumentException("O nome não pode ser vazio.");
            }

            _nome = value;
        }
    }
    
    public string Sobrenome { get; set; } = string.Empty;
    public string NomeCompleto => $"{Nome} {Sobrenome}".ToUpper();
    public int Idade
    {
        get => _idade;

        set
        {
            if (value < 0)
            {
                throw new ArgumentException("A idade não pode ser negativa.");
            }

            _idade = value;
        }
    }

    public void Apresentar()
    {
        Console.WriteLine($"Olá, meu nome é {NomeCompleto} e tenho {Idade} anos.");
    }
}
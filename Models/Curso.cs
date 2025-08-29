namespace CSharpBasico2.Models;

public class Curso
{
    public string Nome { get; set; } = string.Empty;
    public List<Pessoa> Alunos { get; set; } = new List<Pessoa>();

    public void AdicionarAluno(Pessoa aluno)
    {
        Alunos.Add(aluno);
    }

    public int obterQuantidadeAlunosMatriculados()
    {
        int quantidade = Alunos.Count;
        return quantidade;
    }

    public bool RemoverAluno(Pessoa aluno)
    {
        return Alunos.Remove(aluno);
    }
    public void ListarAlunos()
    {
        Console.WriteLine($"Alunos do curso de {Nome}:");

        for (int count = 0; count < Alunos.Count; count++)
        {
            // string texto = "Nº " + count + " - " + Alunos[count].NomeCompleto;
            string texto = $"Nº {count + 1} - {Alunos[count].NomeCompleto}";
            Console.WriteLine(texto);
        }

    }
}
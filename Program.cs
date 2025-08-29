using CSharpBasico2.Models;
using System.Globalization;
using Newtonsoft.Json;

// CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");


Pessoa pessoa1 = new Pessoa(nome: "João", sobrenome: "Silva");
pessoa1.Idade = 30;
pessoa1.Apresentar();

Pessoa pessoa2 = new Pessoa(nome: "Maria", sobrenome: "Oliveira");
pessoa2.Idade = 25;


Curso cursoIngles = new Curso();
cursoIngles.Nome = "Inglês";
cursoIngles.Alunos = new List<Pessoa>();

cursoIngles.AdicionarAluno(pessoa1);
cursoIngles.AdicionarAluno(pessoa2);
cursoIngles.ListarAlunos();

Valores valores = new Valores();
valores.Moeda();

Tempo tempo = new Tempo();
tempo.DataHora();
tempo.DataCulturaFixada();

Leitor leitor = new Leitor();
leitor.LerArquivo();

Fila fila = new Fila();
fila.FilaPessoas();
fila.PilhaDeCaixas();

Dicionario dicionario = new Dicionario();
dicionario.Estados();

Tuplas tuplas = new Tuplas();
tuplas.ProcessarArquivo();

DateTime dataAtual = DateTime.Now;
List<Vendas> listaVendas = new List<Vendas>();

Vendas v1 = new Vendas(1, "Notebook", 2500.00M, dataAtual);
Vendas v2 = new Vendas(2, "Mouse", 150.00M, dataAtual);
Vendas v3 = new Vendas(3, "Teclado", 350.00M, dataAtual);

listaVendas.Add(v1);
listaVendas.Add(v2);
listaVendas.Add(v3);

string serializado = JsonConvert.SerializeObject(listaVendas, formatting: Formatting.Indented);
File.WriteAllText("Arquivos/vendas.json", serializado);
Console.WriteLine(serializado);
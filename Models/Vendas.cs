namespace CSharpBasico2.Models;


public class Vendas
{

    public Vendas(int id, string produto, decimal preco, DateTime dataVenda)
    {
        ID = id;
        Produto = produto;
        Preco = preco;
        DataVenda = dataVenda;
    }

    public int ID { get; set; }
    public string Produto { get; set; }
    public decimal Preco { get; set; }
    public DateTime DataVenda { get; set; }
}
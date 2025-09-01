namespace Projeto_SAB;

public class HistoricoLivrosDevolvido
{
    public int IdAluguel { get; set; }
    public int IdPessoa { get; set; }
    public string NomePessoa { get; set; }
    public int IdLivro { get; set; }
    public string NomeLivro { get; set; }
    public DateTime DataAluguel { get; set; }
    public DateTime DataDevolucao { get; set; }
    public float ValorMulta { get; set; }
    public float ValorTotal { get; set; }

    public HistoricoLivrosDevolvido(int idAluguel, int idPessoa, string nomePessoa,int idLivro, string nomeLivro, DateTime dataAluguel, DateTime dataDevolução,float valorMulta ,float valorTotal)
    {
        IdAluguel = idAluguel;
        IdPessoa = idPessoa;
        NomePessoa = nomePessoa;
        IdLivro = idLivro;
        NomeLivro = nomeLivro;
        DataAluguel = dataAluguel;
        DataDevolucao = dataDevolução;
        ValorMulta = valorMulta;
        ValorTotal = valorTotal;
    }
}
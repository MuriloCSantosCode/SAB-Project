namespace Projeto_SAB;

public class PessoasCadastradas
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public DateTime DataNascimento { get; set; }
    public string Genero { get; set; }
    public string Cidade { get; set; }
    public string Contato { get; set; }

    public PessoasCadastradas(int id, string nome, DateTime dataNascimento, string genero, string cidade, string contato)
    {
        Id = id;
        Nome = nome;
        DataNascimento = dataNascimento;
        Genero = genero;
        Cidade = cidade;
        Contato = contato;
    }
}
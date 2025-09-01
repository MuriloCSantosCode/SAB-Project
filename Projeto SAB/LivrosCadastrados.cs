namespace Projeto_SAB;

public class LivrosCadastrados
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public int Ano { get; set; }
    public string Genero { get; set; }
    public int Copias { get; set; }
    public string Descricao { get; set; }
    public int Alugados { get; set; }

    public LivrosCadastrados(int id, string titulo, int ano, string genero, int copias, string descricao, int alugados)
    {
        Id = id;
        Titulo = titulo;
        Ano = ano;
        Genero = genero;
        Copias = copias;
        Descricao = descricao;
        Alugados = alugados;
    }

}
using Projeto_SAB;
Console.Clear();
Console.WriteLine("Programa iniciado...");
string caminho_livros_cadastrados = "livroscadastrados.txt";
string caminho_historico_livros_alugados = "historicolivrosalugados.txt";
string caminho_historico_livros_devolvido = "historicolivrosdevolvidos.txt";
string caminho_pessoas_cadastrados = "pessoascadastradas.txt";
List<LivrosCadastrados> livrosCadastrados = new List<LivrosCadastrados>();
List<PessoasCadastradas> PessoasCadastradas = new List<PessoasCadastradas>();
List<HistoricoLivrosAlugados> historicoLivrosAlugados = new List<HistoricoLivrosAlugados>();
List<HistoricoLivrosDevolvido> historicoLivrosDevolvidos = new List<HistoricoLivrosDevolvido>();
iniciar_bancos_de_dados();
menu();
Console.Clear();

void iniciar_bancos_de_dados()
{
    try
    {
        livrosCadastrados.Clear();
        string[] linhas = File.ReadAllLines(caminho_livros_cadastrados);

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha)) continue;

            string[] partes = linha.Split('|');
            if (partes.Length < 7) continue;

            int id = int.Parse(partes[0]);
            string nome = partes[1];
            int ano = int.Parse(partes[2]);
            string genero = partes[3];
            int copias = int.Parse(partes[4]);
            string descricao = partes[5];
            int alugados = int.Parse(partes[6]);

            livrosCadastrados.Add(new LivrosCadastrados(id, nome, ano, genero, copias, descricao, alugados));
        }
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Environment.Exit(1);
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Environment.Exit(1);
    }
    catch (FormatException)
    {
        Console.WriteLine("Erro: Dados mal formatados no banco de dados.");
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Environment.Exit(1);
    }
    
    try
    {
        PessoasCadastradas.Clear();
        string[] linhas = File.ReadAllLines(caminho_pessoas_cadastrados);

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha)) continue;

            string[] partes = linha.Split('|');
            if (partes.Length < 6) continue;

            int id = int.Parse(partes[0]);
            string nome = partes[1];
            DateTime dataNascimento = DateTime.ParseExact(partes[2], "dd/MM/yyyy", null);
            string genero = partes[3];
            string cidade = partes[4];
            string contato = partes[5];

            PessoasCadastradas.Add(new PessoasCadastradas(id, nome, dataNascimento, genero, cidade, contato));
        }
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Erro: O arquivo de pessoas não foi encontrado.");
        Environment.Exit(1);
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Erro: A pasta do arquivo de pessoas não foi encontrada.");
        Environment.Exit(1);
    }
    catch (FormatException)
    {
        Console.WriteLine("Erro: Dados mal formatados no banco de dados.");
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Environment.Exit(1);
    }
    
    try
    {
        string[] linhas = File.ReadAllLines(caminho_historico_livros_alugados);

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha)) continue;

            string[] partes = linha.Split('|');
            if (partes.Length < 8) continue;

            int idAluguel = int.Parse(partes[0]);
            int idPessoa = int.Parse(partes[1]);
            string nomePessoa = partes[2];
            int idLivro = int.Parse(partes[3]);
            string nomeLivro = partes[4];
            DateTime dataAluguel = DateTime.Parse(partes[5]);
            DateTime dataDevolução = DateTime.Parse(partes[6]);
            float valorTotal = float.Parse(partes[7]);

            historicoLivrosAlugados.Add(new HistoricoLivrosAlugados(
                idAluguel,idPessoa, nomePessoa, idLivro, nomeLivro, dataAluguel, dataDevolução, valorTotal
            ));
        }
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Erro: O arquivo de historico não foi encontrado.");
        Environment.Exit(1);
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Erro: A pasta do arquivo de historico não foi encontrada.");
        Environment.Exit(1);
    }
    catch (FormatException)
    {
        Console.WriteLine("Erro: Dados mal formatados no banco de dados.");
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Environment.Exit(1);
    }
    try
    {
        string[] linhas = File.ReadAllLines(caminho_historico_livros_devolvido);

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha)) continue;

            string[] partes = linha.Split('|');
            if (partes.Length < 8) continue;

            int idAluguel = int.Parse(partes[0]);
            int idPessoa = int.Parse(partes[1]);
            string nomePessoa = partes[2];
            int idLivro = int.Parse(partes[3]);
            string nomeLivro = partes[4];
            DateTime dataAluguel = DateTime.Parse(partes[5]);
            DateTime dataDevolução = DateTime.Parse(partes[6]);
            float valorMulta = float.Parse(partes[7]);
            float valorTotal = float.Parse(partes[8]);

            historicoLivrosDevolvidos.Add(new HistoricoLivrosDevolvido(
                idAluguel,idPessoa, nomePessoa, idLivro, nomeLivro, dataAluguel, dataDevolução,valorMulta , valorTotal
            ));
        }
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("Erro: O arquivo de historico não foi encontrado.");
        Environment.Exit(1);
    }
    catch (DirectoryNotFoundException)
    {
        Console.WriteLine("Erro: A pasta do arquivo de historico não foi encontrada.");
        Environment.Exit(1);
    }
    catch (FormatException)
    {
        Console.WriteLine("Erro: Dados mal formatados no banco de dados.");
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Environment.Exit(1);
    }
}
void menu()
{
    try
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Bem Vindo ao SAB (Sistema Avançado Bibliotecario)");
            Console.WriteLine("Feito por Murilo Cesar");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("1. Browser de Livros");
            Console.WriteLine("2. Cadastros");
            Console.WriteLine("3. Aluguel de Livro");
            Console.WriteLine("9. Ajuda");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            int escolhamenu = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (escolhamenu)
            {
                case 1:
                    Console.Clear();
                    browser_livros();
                    break;
                case 2:
                    Console.Clear();
                    menu_cadastro();
                    break;
                case 3:
                    Console.Clear();
                    aluguel_livro();
                    break;
                case 9:
                    Console.Clear();
                    ajuda();
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Error: Algo deu errado, tente novamente");
                    Console.ReadKey();
                    menu();
                    break;
            }
        }
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Error: Insira um Numero valido");
        Console.ReadKey();
        Console.Clear();
        menu();
    }
}
void menu_cadastro()
{
    try
    {
        Console.Clear();
        Console.WriteLine("Menu de Cadastro");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine("1. Cadastro de Livro");
        Console.WriteLine("2. Cadastro de Pessoa");
        Console.WriteLine("3. Voltar");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        int escolhamenu = int.Parse(Console.ReadLine());
        Console.Clear();
        switch (escolhamenu)
        {
            case 1:
                Console.Clear();
                Cadastro_de_Livro();
                break;
            case 2:
                Console.Clear();
                Cadastro_de_Pessoa();
                break;
            case 3:
                Console.Clear();
                menu();
                break;
            default:
                Console.Clear();
                Console.WriteLine("Error: Algo deu errado, tente novamente");
                Console.ReadKey();
                menu_cadastro();
                break;
        }
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Error: Insira um Numero valido");
        Console.ReadKey();
        Console.Clear();
        menu_cadastro();
    }
}
void ajuda()
{
    Console.Clear();
    Console.WriteLine("Bem Vindo a Central de Ajuda do SAB");
    Console.WriteLine("Pressione qualquer coisa para sair");
    Console.WriteLine(" ");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("SAB foi criado no dia 02/07/2025, por eu, Murilo Cesar de Almeida Santos");
    Console.WriteLine("Se você tiver problemas com o programa entre em contato comigo:");
    Console.WriteLine("99 99999999");
    Console.WriteLine("emailtotalmentereal@emails.com.uk");
    Console.WriteLine(" ");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.ReadLine();
    Console.Clear();
    menu();
}

void browser_livros()
{
    try
    {
        iniciar_bancos_de_dados();
        int paginaatual = 1;
        while (true)
        {
            Console.Clear();
            int quantidade = livrosCadastrados.Count;
            List<LivrosCadastrados> livrosPaginaAtual = new List<LivrosCadastrados>();
            int totalpaginas = (int)Math.Ceiling((double)quantidade / 10);
            Console.WriteLine("Sessão de Livros Cadastrados");
            Console.WriteLine("(Alugados ou Não)");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            foreach (var livro in livrosCadastrados.Skip((paginaatual - 1) * 10).Take(10))
            {
                Console.WriteLine($"{livro.Id}. {livro.Titulo} ({livro.Ano})");
            }
            Console.WriteLine(" ");
            Console.WriteLine($"Pagina {paginaatual} de {totalpaginas}");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite Next ou Back para mudar de Pagina");
            Console.WriteLine("Digite Menu para voltar para o Menu");
            Console.WriteLine("Digite o Id do Livro para Acessa-lo");
            Console.WriteLine("Digite Genero para entrar na busca por genero");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            bool id = int.TryParse(escolha, out int id_);
            if (escolha.ToLower() == "next")
            {
                if (paginaatual < totalpaginas) paginaatual++;
                Console.Clear();
            }
            else if (escolha.ToLower() == "back")
            {
                if (paginaatual > 1) paginaatual--;
                Console.Clear();
            }
            else if (escolha.ToLower() == "menu")
            {
                Console.Clear();
                menu();
            }else if (escolha.ToLower() == "genero")
            {
                Console.Clear();
                genero_search_browser(livrosCadastrados);
            }
            else if (id == true)
            {
                Console.Clear();

                var livro = livrosCadastrados.Find(l => l.Id == id_);
                if (livro != null)
                {
                    info_livros(livro);
                }
                else
                {
                    Console.WriteLine("Erro: ID de livro não encontrado.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de livros.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}

void genero_search_browser(List<LivrosCadastrados> livros)
{
    try
    {
        iniciar_bancos_de_dados();
        int paginaatual = 1;
        while (true)
        {
            int totalGenerosUnicos = livros.Select(l => l.Genero).Distinct().Count();
            List<string> generosUnicos = livros.Select(l => l.Genero).Distinct().ToList();
            var generosOrdenados = generosUnicos.Order().ToList();
            List<GeneroNumerado> generosNumerados = new List<GeneroNumerado>();
            int contador = 1;
            foreach (var genero in generosOrdenados)
            {
                generosNumerados.Add(new GeneroNumerado(contador, genero));
                contador++;
            }
            int totalpaginas = (int)Math.Ceiling((double)totalGenerosUnicos / 10);
            Console.Clear();
            Console.WriteLine("Busca Por Genero");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            foreach (var genero in generosNumerados.Skip((paginaatual - 1) * 10).Take(10))
            {
                Console.WriteLine($"{genero.Numero}. {genero.Nome}");
            }
            Console.WriteLine(" ");
            Console.WriteLine($"Pagina {paginaatual} de {totalpaginas}");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite numero do genero que deseja buscar.");
            Console.WriteLine("Digite Next ou Back para mudar de Pagina");
            Console.WriteLine("Digite Menu para voltar para o Menu");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            bool id = int.TryParse(escolha, out int id_);
            if (escolha.ToLower() == "next")
            {
                if (paginaatual < totalpaginas) paginaatual++;
                Console.Clear();
            }
            else if (escolha.ToLower() == "back")
            {
                if (paginaatual > 1) paginaatual--;
                Console.Clear();
            }
            else if (escolha.ToLower() == "menu")
            {
                Console.Clear();
                menu();
            }
            else if (id == true)
            {
                Console.Clear();

                if (id_ >= 1 && id_ <= generosNumerados.Count)
                {
                    var genero = generosNumerados[id_ - 1];
                    search_genero(livros, genero);
                }
                else
                {
                    Console.WriteLine("Erro: Gênero selecionado inválido.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de livros.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}
void search_genero(List<LivrosCadastrados> livros, GeneroNumerado genero)
{
    try
    {
        iniciar_bancos_de_dados();
        int paginaatual = 1;
        int totalComGenero = livros.Count(l => l.Genero == genero.Nome);
        List<LivrosCadastrados> livrosComGenero = livros
            .Where(l => l.Genero == genero.Nome)
            .ToList();
        int totalpaginas = (int)Math.Ceiling((double)totalComGenero / 10);
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Buscando livros de {genero.Nome}");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            foreach (var generos in livrosComGenero.Skip((paginaatual - 1) * 10).Take(10))
            {
                Console.WriteLine($"{generos.Id}. {generos.Titulo} ({generos.Ano})");
            }
            Console.WriteLine(" ");
            Console.WriteLine($"Pagina {paginaatual} de {totalpaginas}");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite numero do genero que deseja buscar.");
            Console.WriteLine("Digite Next ou Back para mudar de Pagina");
            Console.WriteLine("Digite Menu para voltar para o Menu");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            bool id = int.TryParse(escolha, out int id_);
            if (escolha.ToLower() == "next")
            {
                if (paginaatual < totalpaginas) paginaatual++;
                Console.Clear();
            }
            else if (escolha.ToLower() == "back")
            {
                if (paginaatual > 1) paginaatual--;
                Console.Clear();
            }
            else if (escolha.ToLower() == "menu")
            {
                Console.Clear();
                menu();
            }
            else if (id == true)
            {
                Console.Clear();

                var livro = livrosCadastrados.Find(l => l.Id == id_);
                if (livro != null)
                {
                    info_livros(livro);
                }
                else
                {
                    Console.WriteLine("Erro: ID de Genero não encontrado.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de livros.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}

void info_livros(LivrosCadastrados livro)
{
    iniciar_bancos_de_dados();
    Console.Clear();
    Console.WriteLine($"Informações do Livro de ID: {livro.Id}");
    Console.WriteLine(" ");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine($"Nome: {livro.Titulo}");
    Console.WriteLine($"Genero: {livro.Genero}");
    Console.WriteLine($"Data: {livro.Ano}");
    Console.WriteLine($"Total Copias: {livro.Copias}");
    Console.WriteLine($"Copias Alugadas: {livro.Alugados}");
    Console.WriteLine($"Descrição: {livro.Descricao}");
    Console.WriteLine(" ");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("Pressione qualquer coisa para voltar.");
    Console.WriteLine(" ");
    Console.ReadKey();
}

void Cadastro_de_Livro()
{
    try
    {
        Console.Clear();
        Console.WriteLine("Cadastro Livro");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine("1. Adicionar Livro");
        Console.WriteLine("2. Apagar Livro");
        Console.WriteLine("3. Voltar");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        int escolhamenu = int.Parse(Console.ReadLine());
        Console.Clear();
        switch (escolhamenu)
        {
            case 1:
                Console.Clear();
                adicionar_livro();
                break;
            case 2:
                Console.Clear();
                apagar_livro();
                break;
            case 3:
                Console.Clear();
                menu_cadastro();
                break;
            default:
                Console.Clear();
                Console.WriteLine("Error: Algo deu errado, tente novamente");
                Console.ReadKey();
                menu_cadastro();
                break;
        }
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Error: Insira um Numero valido");
        Console.ReadKey();
        Console.Clear();
        menu_cadastro();
    }
}
void Cadastro_de_Pessoa()
{
    try
    {
        Console.Clear();
        Console.WriteLine("Cadastro Pessoa");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine("1. Adicionar Pessoa");
        Console.WriteLine("2. Apagar Pessoa");
        Console.WriteLine("3. Voltar");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        int escolhamenu = int.Parse(Console.ReadLine());
        Console.Clear();
        switch (escolhamenu)
        {
            case 1:
                Console.Clear();
                adicionar_pessoa();
                break;
            case 2:
                Console.Clear();
                apagar_pessoa();
                break;
            case 3:
                Console.Clear();
                menu_cadastro();
                break;
            default:
                Console.Clear();
                Console.WriteLine("Error: Algo deu errado, tente novamente");
                Console.ReadKey();
                menu_cadastro();
                break;
        }
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Error: Insira um Numero valido");
        Console.ReadKey();
        Console.Clear();
        menu_cadastro();
    }
}
void adicionar_livro()
{
    try
    {
        int ano;
        int id;
        int total_copias;
        string novo_gen = null;
        List<GeneroNumerado> generos_ = new List<GeneroNumerado>();
        iniciar_bancos_de_dados();
        int paginaatual = 1;
        Console.Clear();
        Console.WriteLine("Digite o nome do livro:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string nome = Console.ReadLine();
        if (nome.ToLower() == "voltar")
        {
            Cadastro_de_Livro();
        }
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o Id que deseja dar:");
            Console.WriteLine("(Caso deseje voltar digite voltar)");
            Console.WriteLine(" ");
            List<int> ids = livrosCadastrados.Select(l => l.Id).Distinct().ToList();
            string id_digi = Console.ReadLine();
            if (id_digi.ToLower() == "voltar")
            {
                return;
            }

            bool id_bool = int.TryParse(id_digi, out int id_);
            if (id_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um ID valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else if (ids.Contains(id_))
            {
                Console.Clear();
                Console.WriteLine("Erro: Esse ID ja foi cadastrado, tente outro.");
                Console.ReadKey();
            }
            else
            {
                id = id_;
                Console.Clear();
                break;
            }
        }
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o ano que foi escrito:");
            Console.WriteLine("(Caso deseje voltar digite voltar)");
            Console.WriteLine(" ");
            string ano_digi = Console.ReadLine();
            if (ano_digi.ToLower() == "voltar")
            {
                return;
            }

            bool ano_bool = int.TryParse(ano_digi, out int ano_);
            if (ano_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um ano valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else
            {
                ano = ano_;
                break;
            }
        }
        while (true)
        {
            int totalGenerosUnicos = livrosCadastrados.Select(l => l.Genero).Distinct().Count();
            List<string> generosUnicos = livrosCadastrados.Select(l => l.Genero).Distinct().ToList();
            var generosOrdenados = generosUnicos.Order().ToList();
            List<GeneroNumerado> generosNumerados = new List<GeneroNumerado>();
            int contador = 1;
            foreach (var genero in generosOrdenados)
            {
                generosNumerados.Add(new GeneroNumerado(contador, genero));
                contador++;
            }

            int totalpaginas = (int)Math.Ceiling((double)totalGenerosUnicos / 10);
            Console.Clear();
            Console.WriteLine("Seleção de Genero");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            foreach (var genero in generosNumerados.Skip((paginaatual - 1) * 10).Take(10))
            {
                Console.WriteLine($"{genero.Numero}. {genero.Nome}");
            }

            Console.WriteLine(" ");
            Console.WriteLine($"Pagina {paginaatual} de {totalpaginas}");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite numero do genero que deseja Selecionar.");
            Console.WriteLine("Digite New para criar um novo genero.");
            Console.WriteLine("Digite Next ou Back para mudar de Pagina");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            bool num = int.TryParse(escolha, out int num_);
            if (escolha.ToLower() == "next")
            {
                if (paginaatual < totalpaginas) paginaatual++;
                Console.Clear();
            }
            else if (escolha.ToLower() == "back")
            {
                if (paginaatual > 1) paginaatual--;
                Console.Clear();
            }
            else if (escolha.ToLower() == "new")
            {
                Console.Clear();
                Console.WriteLine("Digite o Nome do Novo Genero:");
                Console.WriteLine(" ");
                novo_gen = Console.ReadLine();
                break;
            }
            else if (num == true)
            {
                Console.Clear();

                var livro = generosNumerados.Find(l => l.Numero == num_);
                if (livro != null)
                {
                    GeneroNumerado genero_ = generosNumerados[num_ - 1];
                    generos_.Add(genero_);
                    break;
                }
                else
                {
                    Console.WriteLine("Erro: Gênero selecionado inválido.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }
        }
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o Numero de Cópias:");
            Console.WriteLine("(Caso deseje voltar digite voltar)");
            Console.WriteLine(" ");
            string copias_digi = Console.ReadLine();
            if (copias_digi.ToLower() == "voltar")
            {
                return;
            }

            bool copias_bool = int.TryParse(copias_digi, out int copias_);
            if (copias_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um numero valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else
            {
                total_copias = copias_;
                Console.Clear();
                break;
            }
        }
        Console.Clear();
        Console.WriteLine("Digite a Descrição do livro:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string descrição = Console.ReadLine();
        if (descrição.ToLower() == "voltar")
        {
            Cadastro_de_Livro();
        }
        Console.Clear();
        if (novo_gen == null)
        {
            Console.WriteLine("Por favor, Confirme as informações a baixo: ");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Data: {ano}");
            Console.WriteLine($"Genero: {generos_[0].Nome}");
            Console.WriteLine($"Total Copias: {total_copias}");
            Console.WriteLine($"Descrição: {descrição}");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite Y para confirmar e N para cancelar e voltar.");
            Console.WriteLine(" ");
            string escolha2 = Console.ReadLine();
            if (escolha2.ToLower() == "y")
            {
                Console.Clear();
                try
                {
                    string novaLinha = $"{id}|{nome}|{ano}|{generos_[0].Nome}|{total_copias}|{descrição}|0";
                    File.AppendAllText(caminho_livros_cadastrados, novaLinha + Environment.NewLine);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Erro: Você não tem permissão para acessar ou escrever nesse arquivo.");
                }
                catch (DirectoryNotFoundException)
                {
                    Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
                }
                catch (IOException)
                {
                    Console.WriteLine("Erro: Ocorreu um erro de I/O ao tentar escrever no arquivo.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro inesperado: " + ex.Message);
                }
            }
            else if (escolha2.ToLower() == "n")
            {
                Console.Clear();
                Cadastro_de_Livro();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }

        }
        if(novo_gen != null)
        {
            Console.WriteLine("Por favor, Confirme as informações a baixo: ");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Data: {ano}");
            Console.WriteLine($"Genero: {novo_gen}");
            Console.WriteLine($"Total Copias: {total_copias}");
            Console.WriteLine($"Descrição: {descrição}");
            Console.WriteLine(" ");
            Console.WriteLine("=================================================");
            Console.WriteLine(" ");
            Console.WriteLine("Digite Y para confirmar e N para cancelar e voltar.");
            Console.WriteLine(" ");
            string escolha2 = Console.ReadLine();
            if (escolha2.ToLower() == "y")
            {
                Console.Clear();
                try
                {
                    string novaLinha = $"{id}|{nome}|{ano}|{novo_gen}|{total_copias}|{descrição}|0";
                    File.AppendAllText(caminho_livros_cadastrados, novaLinha + Environment.NewLine);
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Erro: Você não tem permissão para acessar ou escrever nesse arquivo.");
                }
                catch (DirectoryNotFoundException)
                {
                    Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
                }
                catch (IOException)
                {
                    Console.WriteLine("Erro: Ocorreu um erro de I/O ao tentar escrever no arquivo.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro inesperado: " + ex.Message);
                }
            }
            else if (escolha2.ToLower() == "n")
            {
                Console.Clear();
                Cadastro_de_Livro();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
                Console.ReadKey();
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de livros.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}
void adicionar_pessoa()
{
    try
    {
        DateTime dataNascimento;
        int id;
        iniciar_bancos_de_dados();
        
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o Id que deseja dar:");
            Console.WriteLine("(Caso deseje voltar digite voltar)");
            Console.WriteLine(" ");
            List<int> ids = PessoasCadastradas.Select(l => l.Id).Distinct().ToList();
            string id_digi = Console.ReadLine();
            if (id_digi.ToLower() == "voltar")
            {
                return;
            }

            bool id_bool = int.TryParse(id_digi, out int id_);
            if (id_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um ID valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else if (ids.Contains(id_))
            {
                Console.Clear();
                Console.WriteLine("Erro: Esse ID ja foi cadastrado, tente outro.");
                Console.ReadKey();
            }
            else
            {
                id = id_;
                Console.Clear();
                break;
            }
        }
        
        Console.Clear();
        Console.WriteLine("Digite o nome da Pessoa:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string nome = Console.ReadLine();
        if (nome.ToLower() == "voltar")
        {
            Cadastro_de_Pessoa();
        }

        
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite a data de nascimento da pessoa:");
            Console.WriteLine("(Caso deseje voltar, digite 'voltar' em qualquer campo)");
            Console.WriteLine();

            Console.Write("Dia (1 a 31): ");
            string diaStr = Console.ReadLine();
            if (diaStr.ToLower() == "voltar") return;

            Console.Write("Mês (1 a 12): ");
            string mesStr = Console.ReadLine();
            if (mesStr.ToLower() == "voltar") return;

            Console.Write("Ano (ex: 2006): ");
            string anoStr = Console.ReadLine();
            if (anoStr.ToLower() == "voltar") return;
            
            bool diaOk = int.TryParse(diaStr, out int dia) && dia >= 1 && dia <= 31;
            bool mesOk = int.TryParse(mesStr, out int mes) && mes >= 1 && mes <= 12;
            bool anoOk = int.TryParse(anoStr, out int ano) && ano >= 1900 && ano <= DateTime.Now.Year;

            if (!diaOk || !mesOk || !anoOk)
            {
                Console.Clear();
                Console.WriteLine("Erro: Um ou mais valores estão fora dos limites esperados.");
                Console.ReadKey();
                continue;
            }

            string dataCompleta = $"{dia:D2}/{mes:D2}/{ano}";
            if (DateTime.TryParseExact(dataCompleta, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dataNascimento))
            {
                dataNascimento = DateTime.Parse(dataCompleta);
                break;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Erro: A data inserida não é válida. Verifique se o dia existe no mês.");
                Console.ReadKey();
            }
        }
        
        Console.Clear();
        Console.WriteLine("Digite o genero da pessoa:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string genero = Console.ReadLine();
        if (genero.ToLower() == "voltar")
        {
            Cadastro_de_Pessoa();
        }

        Console.Clear();
        Console.WriteLine("Digite a cidade da pessoa:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string cidade = Console.ReadLine();
        if (cidade.ToLower() == "voltar")
        {
            Cadastro_de_Pessoa();
        }
        Console.Clear();
        
        Console.WriteLine("Digite a contato da pessoa:");
        Console.WriteLine("(Caso deseje voltar digite voltar)");
        Console.WriteLine(" ");
        string contato = Console.ReadLine();
        if (contato.ToLower() == "voltar")
        {
            Cadastro_de_Pessoa();
        }
        
        Console.WriteLine("Por favor, Confirme as informações a baixo: ");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Idade: {dataNascimento.ToString("dd/MM/yyyy")}");
        Console.WriteLine($"Genero: {genero}");
        Console.WriteLine($"Cidade: {cidade}");
        Console.WriteLine($"Contato: {contato}");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine("Digite Y para confirmar e N para cancelar e voltar.");
        Console.WriteLine(" ");
        string escolha2 = Console.ReadLine();
        if (escolha2.ToLower() == "y")
        {
            Console.Clear();
            try
            {
                string novaLinha = $"{id}|{nome}|{dataNascimento.ToString("dd/MM/yyyy")}|{genero}|{cidade}|{contato}";
                File.AppendAllText(caminho_pessoas_cadastrados, novaLinha + Environment.NewLine);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Erro: Você não tem permissão para acessar ou escrever nesse arquivo.");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Erro: A pasta do arquivo de pessoas não foi encontrada.");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Erro: O arquivo de pessoas não foi encontrado.");
            }
            catch (IOException)
            {
                Console.WriteLine("Erro: Ocorreu um erro de I/O ao tentar escrever no arquivo.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro inesperado: " + ex.Message);
            }
        }
        else if (escolha2.ToLower() == "n")
        {
            Console.Clear();
            Cadastro_de_Pessoa();
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
            Console.ReadKey();
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de pessoas não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de pessoas não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de pessoas.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}
void apagar_livro()
{
    try
    {
        while (true)
        {
            iniciar_bancos_de_dados();
            Console.Clear();
            Console.WriteLine("Digite o ID do livro que deseja: ");
            Console.WriteLine("Digite voltar para retornar: ");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            if (escolha.ToLower() == "voltar")
            {
                return;
            }

            bool escolha_bool = int.TryParse(escolha, out int escolha_);
            if (escolha_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um ID valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else
            {
                Console.Clear();
                var livroEncontrado = livrosCadastrados.Find(l => l.Id == escolha_);
                if (livroEncontrado != null)
                {
                    Console.WriteLine("Você tem certeza que deseja deletar o livro: ");
                Console.WriteLine($"ID: {livroEncontrado.Id}");
                Console.WriteLine($"Nome: {livroEncontrado.Titulo}");
                Console.WriteLine(" ");
                Console.WriteLine("==============================================");
                Console.WriteLine(" ");
                Console.WriteLine("Digite Y para confirmar e N para voltar.");
                Console.WriteLine(" ");
                string escolha_2 = Console.ReadLine();
                if (escolha_2.ToLower() == "y")
                {
                    var livroParaRemover = livrosCadastrados.Find(l => l.Id == escolha_);
                    if (livroParaRemover != null)
                    {
                        livrosCadastrados.Remove(livroParaRemover);

                        // Atualiza o arquivo removendo o livro
                        using (StreamWriter writer = new StreamWriter(caminho_livros_cadastrados))
                        {
                            foreach (var livro in livrosCadastrados)
                            {
                                string linha =
                                    $"{livro.Id}|{livro.Titulo}|{livro.Ano}|{livro.Genero}|{livro.Copias}|{livro.Descricao}|{livro.Alugados}";
                                writer.WriteLine(linha);
                            }
                        }

                        Console.Clear();
                        Console.WriteLine("Livro deletado com sucesso!");
                        Console.ReadKey();
                        return;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Erro: Livro com o ID informado não foi encontrado.");
                        Console.ReadKey();
                    }
                }
                else if (escolha_2.ToLower() == "n")
                {
                    return;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Erro: Digite um valor valido, Y ou N apenas, tente novamente.");
                    Console.ReadKey();
                } 
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Erro: Nenhum livro com esse ID foi encontrado.");
                    Console.ReadKey();
                }
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de livros não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de livros.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}
void apagar_pessoa()
{
    try
    {
        while (true)
        {
            iniciar_bancos_de_dados();
            Console.Clear();
            Console.WriteLine("Digite o ID da pessoa que deseja: ");
            Console.WriteLine("Digite voltar para retornar: ");
            Console.WriteLine(" ");
            string escolha = Console.ReadLine();
            if (escolha.ToLower() == "voltar")
            {
                return;
            }

            bool escolha_bool = int.TryParse(escolha, out int escolha_);
            if (escolha_bool == false)
            {
                Console.Clear();
                Console.WriteLine("Erro: Digite um ID valido, numeros apenas, tente novamente.");
                Console.ReadKey();
            }
            else
            {
                Console.Clear();
                var pessoasCadastradas = PessoasCadastradas.Find(l => l.Id == escolha_);
                if (pessoasCadastradas != null)
                {
                    Console.WriteLine("Você tem certeza que deseja deletar a pessoa: ");
                Console.WriteLine($"ID: {pessoasCadastradas.Id}");
                Console.WriteLine($"Nome: {pessoasCadastradas.Nome}");
                Console.WriteLine(" ");
                Console.WriteLine("==============================================");
                Console.WriteLine(" ");
                Console.WriteLine("Digite Y para confirmar e N para voltar.");
                Console.WriteLine(" ");
                string escolha_2 = Console.ReadLine();
                if (escolha_2.ToLower() == "y")
                {
                    var pessoaParaRemover = PessoasCadastradas.Find(l => l.Id == escolha_);
                    if (pessoaParaRemover != null)
                    {
                        PessoasCadastradas.Remove(pessoaParaRemover);
                        
                        using (StreamWriter writer = new StreamWriter(caminho_pessoas_cadastrados))
                        {
                            foreach (var pessoa in PessoasCadastradas)
                            {
                                string linha =
                                    $"{pessoa.Id}|{pessoa.Nome}|{pessoa.DataNascimento.ToString("dd/MM/yyyy")}|{pessoa.Genero}|{pessoa.Cidade}|{pessoa.Contato}";
                                writer.WriteLine(linha);
                            }
                        }

                        Console.Clear();
                        Console.WriteLine("Pessoa deletada com sucesso!");
                        Console.ReadKey();
                        return;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Erro: Pessoa com o ID informado não foi encontrado.");
                        Console.ReadKey();
                    }
                }
                else if (escolha_2.ToLower() == "n")
                {
                    return;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Erro: Digite um valor valido, Y ou N apenas, tente novamente.");
                    Console.ReadKey();
                } 
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Erro: Nenhuma Pessoa com esse ID foi encontrado.");
                    Console.ReadKey();
                }
            }
        }
    }
    catch (FileNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: O arquivo de pessoas não foi encontrado.");
        Console.ReadKey();
        menu();
    }
    catch (DirectoryNotFoundException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A pasta do arquivo de pessoas não foi encontrada.");
        Console.ReadKey();
        menu();
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Os dados do arquivo estão em um formato inválido.");
        Console.ReadKey();
        menu();
    }
    catch (OverflowException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Um número no arquivo excede o limite permitido.");
        Console.ReadKey();
        menu();
    }
    catch (IndexOutOfRangeException)
    {
        Console.Clear();
        Console.WriteLine("Erro: A estrutura dos dados do arquivo está incorreta.");
        Console.ReadKey();
        menu();
    }
    catch (IOException)
    {
        Console.Clear();
        Console.WriteLine("Erro: Problema ao acessar o arquivo de Pessoas.");
        Console.ReadKey();
        menu();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro inesperado: " + ex.Message);
        Console.ReadKey();
        menu();
    }
}

void aluguel_livro()
{
    try
    {
        Console.Clear();
        Console.WriteLine("Menu de Aluguel de Livros");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        Console.WriteLine("1. Alugar");
        Console.WriteLine("2. Devolver");
        Console.WriteLine("3. Voltar");
        Console.WriteLine(" ");
        Console.WriteLine("=================================================");
        Console.WriteLine(" ");
        int escolhamenu = int.Parse(Console.ReadLine());
        Console.Clear();
        switch (escolhamenu)
        {
            case 1:
                Console.Clear();
                alugar_livro();
                break;
            case 2:
                Console.Clear();
                devolver_livro();
                break;
            case 3:
                Console.Clear();
                menu();
                break;
            default:
                Console.Clear();
                Console.WriteLine("Error: Algo deu errado, tente novamente");
                Console.ReadKey();
                menu_cadastro();
                break;
        }
    }
    catch (FormatException)
    {
        Console.Clear();
        Console.WriteLine("Error: Insira um Numero valido");
        Console.ReadKey();
        Console.Clear();
        aluguel_livro();
    }
}

void alugar_livro()
{
    iniciar_bancos_de_dados();
    Console.Clear();
    Console.WriteLine("Info sobre Aluguel");
    Console.WriteLine("Valor por dia alugado: 1 real");
    Console.WriteLine("Multa por dia não devolvido fora do prazo: valor atual + 2%");
    Console.WriteLine("");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("Digite o ID do livro a ser alugado");
    Console.WriteLine("Digite voltar para retornar");
    Console.WriteLine(" ");
    string escolha = Console.ReadLine();
    if (escolha.ToLower() == "voltar")
    {
        Console.Clear();
        aluguel_livro();
        return;
    }
    Console.Clear();
    Console.WriteLine("Digite o ID da pessoa que deseja alugar");
    Console.WriteLine("Digite voltar para retornar");
    string escolha2 = Console.ReadLine();
    if (escolha2.ToLower() == "voltar")
    {
        Console.Clear();
        aluguel_livro();
        return;
    }

    DateTime dataAluguel;
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Digite a data do aluguel (formato: dd/MM/yyyy)");
        Console.WriteLine("Digite voltar para retornar");
        string entrada = Console.ReadLine();

        if (entrada.ToLower() == "voltar")
        {
            Console.Clear();
            aluguel_livro();
            return;
        }

        bool valido = DateTime.TryParseExact(entrada, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dataAluguel);
        if (valido)
        {
            break;
        }

        Console.WriteLine("Erro: Data inválida. Use o formato dd/MM/yyyy.");
        Console.ReadKey();
    }

    DateTime previsaoEntrega;
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Digite a data prevista de entrega (formato: dd/MM/yyyy)");
        Console.WriteLine("Digite voltar para retornar");
        string entrada = Console.ReadLine();

        if (entrada.ToLower() == "voltar")
        {
            Console.Clear();
            aluguel_livro();
            return;
        }

        bool valido = DateTime.TryParseExact(entrada, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out previsaoEntrega);
        if (!valido)
        {
            Console.WriteLine("Erro: Data inválida. Use o formato dd/MM/yyyy.");
            Console.ReadKey();
            continue;
        }

        if (previsaoEntrega < dataAluguel)
        {
            Console.WriteLine("Erro: A data de entrega não pode ser antes da data de aluguel.");
            Console.ReadKey();
            continue;
        }

        break;
    }

    bool id1 = int.TryParse(escolha, out int id_1);
    bool id2 = int.TryParse(escolha2, out int id_2);

    if (id1 && id2)
    {
        var livro = livrosCadastrados.Find(l => l.Id == id_1);
        if (livro != null)
        {
            var pessoa = PessoasCadastradas.Find(p => p.Id == id_2);
            if (pessoa != null)
            {
                Console.Clear();
                alugar_livro_2(livro, pessoa, dataAluguel, previsaoEntrega); // <-- nova assinatura com as datas
            }
            else
            {
                Console.WriteLine("Erro: Pessoa não encontrada.");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Erro: Livro não encontrado.");
            Console.ReadKey();
        }
    }
    else
    {
        Console.WriteLine("Erro: IDs inválidos.");
        Console.ReadKey();
    }
}
void alugar_livro_2(LivrosCadastrados livro, PessoasCadastradas pessoa, DateTime DataAluguel, DateTime PrevisãoDevolução)
{
    iniciar_bancos_de_dados();
    Console.Clear();
    Console.WriteLine("Info sobre Aluguel");
    Console.WriteLine("Valor por dia alugado: 1 real");
    Console.WriteLine("Multa por dia não devolvido fora do prazo: valor atual + 2%");
    Console.WriteLine("");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("Cliente:");
    Console.WriteLine($"Id: {pessoa.Id}");
    Console.WriteLine($"Nome: {pessoa.Nome}");
    Console.WriteLine(" ");
    Console.WriteLine("Livro:");
    Console.WriteLine($"Id: {livro.Id}");
    Console.WriteLine($"Nome: {livro.Titulo} ({livro.Ano})");
    Console.WriteLine($"Genero: {livro.Genero}");
    Console.WriteLine($"Total Copias: {livro.Copias}");
    Console.WriteLine($"Copias Alugadas: {livro.Alugados}");
    Console.WriteLine(" ");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("Escreva alugar para alugar o livro");
    Console.WriteLine("Aviso, caso não tenha copias disponiveis, não será possivel aluga-lo");
    Console.WriteLine("Digite voltar para retornar");
    Console.WriteLine(" ");
    string escolha = Console.ReadLine();
    if (escolha.ToLower() == "voltar")
    {
        Console.Clear();
        aluguel_livro();
    }
    else if (escolha.ToLower() == "alugar")
    {
        Console.Clear();
        Console.WriteLine($"Certeza que deseja alugar o livro: {livro.Titulo} no nome de {pessoa.Nome}");
        Console.WriteLine("Valor por dia alugado: 1 real");
        Console.WriteLine("Multa por dia não devolvido fora do prazo: valor atual + 2%");
        Console.WriteLine(" ");
        Console.WriteLine("Digite Y para confirmar e N para cancelar");
        escolha = Console.ReadLine();
        if (escolha.ToLower() == "n")
        {
            Console.Clear();
            aluguel_livro();
        }
        else if (escolha.ToLower() == "y")
        {
            try
            {
                if (livro.Alugados >= livro.Copias)
                {
                    Console.Clear();
                    Console.WriteLine("Erro: Não há cópias disponíveis para aluguel.");
                    Console.ReadKey();
                    return;
                }

                livro.Alugados += 1;

                int novoId = 1;
                if (File.Exists(caminho_historico_livros_alugados))
                {
                    string[] historicoLinhas = File.ReadAllLines(caminho_historico_livros_alugados);
                    foreach (var linha in historicoLinhas)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        string[] partes = linha.Split('|');
                        if (int.TryParse(partes[0], out int idExistente))
                        {
                            if (idExistente >= novoId)
                                novoId = idExistente + 1;
                        }
                    }
                }
                float valorTotal = (float)(PrevisãoDevolução - DataAluguel).TotalDays;
                if (valorTotal < 0) valorTotal = 0;
                string novaLinha =
                    $"{novoId}|{pessoa.Id}|{pessoa.Nome}|{livro.Id}|{livro.Titulo}|{DataAluguel:dd/MM/yyyy}|{PrevisãoDevolução:dd/MM/yyyy}|{valorTotal:F2}";
                File.AppendAllText(caminho_historico_livros_alugados, novaLinha + Environment.NewLine);
                Console.Clear();
                Console.WriteLine("Livro alugado com sucesso!");
                Console.WriteLine($"ID do Aluguel: {novoId}");
                Console.ReadKey();
            }
            catch (FileNotFoundException)
            {
                Console.Clear();
                Console.WriteLine("Erro: O arquivo de livros não foi encontrado.");
                Console.ReadKey();
            }
            catch (DirectoryNotFoundException)
            {
                Console.Clear();
                Console.WriteLine("Erro: A pasta onde o arquivo deveria estar não foi encontrada.");
                Console.ReadKey();
            }
            catch (IOException)
            {
                Console.Clear();
                Console.WriteLine("Erro: Problema ao acessar ou modificar o arquivo de livros.");
                Console.ReadKey();
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Erro: O conteúdo do arquivo está mal formatado.");
                Console.ReadKey();
            }
            catch (IndexOutOfRangeException)
            {
                Console.Clear();
                Console.WriteLine("Erro: Os dados do arquivo estão em estrutura incorreta.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.Clear();
                Console.WriteLine("Erro inesperado: " + ex.Message);
                Console.ReadKey();
            }
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
            Console.ReadKey();
        }
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Erro: O conteudo digitado é inconsistente.");
        Console.ReadKey();
    }
}
void devolver_livro()
{
    iniciar_bancos_de_dados();
    Console.Clear();
    Console.WriteLine("Info sobre Aluguel");
    Console.WriteLine("Valor por dia alugado: 1 real");
    Console.WriteLine("Multa por dia não devolvido fora do prazo: valor atual + 2%");
    Console.WriteLine("");
    Console.WriteLine("=================================================");
    Console.WriteLine(" ");
    Console.WriteLine("Escreva o id do aluguel para devolver");
    Console.WriteLine("Aviso, caso tenha passado do prazo um novo valor com multa será calculado");
    Console.WriteLine("Digite voltar para retornar");
    Console.WriteLine(" ");

    string escolha = Console.ReadLine();
    if (escolha.ToLower() == "voltar")
    {
        Console.Clear();
        menu();
        return;
    }

    if (!int.TryParse(escolha, out int idAluguel))
    {
        Console.Clear();
        Console.WriteLine("Erro: ID inválido.");
        Console.ReadKey();
        return;
    }

    var aluguel = historicoLivrosAlugados.Find(a => a.IdAluguel == idAluguel);
    if (aluguel == null)
    {
        Console.Clear();
        Console.WriteLine("Erro: Aluguel não encontrado.");
        Console.ReadKey();
        return;
    }

    Console.Clear();
    Console.WriteLine("Confirme os dados do aluguel:");
    Console.WriteLine($"ID Aluguel: {aluguel.IdAluguel}");
    Console.WriteLine($"Pessoa: {aluguel.NomePessoa} (ID: {aluguel.IdPessoa})");
    Console.WriteLine($"Livro: {aluguel.NomeLivro} (ID: {aluguel.IdLivro})");
    Console.WriteLine($"Data do Aluguel: {aluguel.DataAluguel:dd/MM/yyyy}");
    Console.WriteLine($"Previsão de Devolução: {aluguel.DataDevolucao:dd/MM/yyyy}");
    Console.WriteLine($"Valor Base: R$ {aluguel.ValorTotal:F2}");
    Console.WriteLine(" ");
    Console.WriteLine("Digite Y para confirmar a devolução ou N para cancelar");
    Console.WriteLine(" ");

    string confirmacao = Console.ReadLine();
    if (confirmacao.ToLower() != "y")
    {
        Console.Clear();
        Console.WriteLine("Devolução cancelada.");
        Console.ReadKey();
        return;
    }


    DateTime dataDevolvida;
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Digite a data em que o livro foi devolvido (formato: dd/MM/yyyy):");
        string dataInput = Console.ReadLine();

        if (DateTime.TryParseExact(dataInput, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dataDevolvida))
        {
            break;
        }
        else
        {
            Console.WriteLine("Data inválida. Pressione qualquer tecla para tentar novamente.");
            Console.ReadKey();
        }
    }

    float diasAtraso = (float)(dataDevolvida - aluguel.DataDevolucao).TotalDays;
    float multa = diasAtraso > 0 ? aluguel.ValorTotal * 0.02f * diasAtraso : 0f;
    float totalFinal = aluguel.ValorTotal + multa;

    string novaLinha = $"{aluguel.IdAluguel}|{aluguel.IdPessoa}|{aluguel.NomePessoa}|{aluguel.IdLivro}|{aluguel.NomeLivro}|{aluguel.DataAluguel:dd/MM/yyyy}|{dataDevolvida:dd/MM/yyyy}|{multa:F2}|{totalFinal:F2}";

    try
    {
        File.AppendAllText(caminho_historico_livros_devolvido, novaLinha + Environment.NewLine);
        
        string[] linhas = File.ReadAllLines(caminho_livros_cadastrados);
        for (int i = 0; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split('|');
            if (int.Parse(partes[0]) == aluguel.IdLivro && partes.Length >= 7)
            {
                int alugadosAtual = int.Parse(partes[6]);
                alugadosAtual = Math.Max(0, alugadosAtual - 1);
                partes[6] = alugadosAtual.ToString();
                linhas[i] = string.Join("|", partes);
                break;
            }
        }
        File.WriteAllLines(caminho_livros_cadastrados, linhas);

        Console.Clear();
        Console.WriteLine("Livro devolvido com sucesso!");
        Console.WriteLine($"Valor da Multa: R$ {multa:F2}");
        Console.WriteLine($"Total Final: R$ {totalFinal:F2}");
        Console.ReadKey();
    }
    catch (Exception ex)
    {
        Console.Clear();
        Console.WriteLine("Erro ao registrar devolução: " + ex.Message);
        Console.ReadKey();
    }
}

Console.WriteLine("Programa finalizado. Pressione qualquer tecla para sair.");
Console.ReadKey();

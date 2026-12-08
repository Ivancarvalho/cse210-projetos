using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        string opcao = "";

        while (opcao != "6")
        {
            ExibirInfoJogador();

            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Criar Nova Meta");
            Console.WriteLine("  2. Listar Metas");
            Console.WriteLine("  3. Salvar Metas");
            Console.WriteLine("  4. Carregar Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");

            opcao = Console.ReadLine();
            Console.WriteLine();

            switch (opcao)
            {
                case "1":
                    CriarMeta();
                    break;

                case "2":
                    ListarDetalhesDasMetas();
                    break;

                case "3":
                    SalvarMetas();
                    break;

                case "4":
                    CarregarMetas();
                    break;

                case "5":
                    RegistrarEvento();
                    break;

                case "6":
                    Console.WriteLine("Até logo! Continue firme em suas metas eternas.");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }

    public void ExibirInfoJogador()
    {
        int nivel = (_pontos / 500) + 1;
        string tituloNivel = ObterTituloNivel(nivel);

        Console.WriteLine();
        Console.WriteLine($"==================================================");
        Console.WriteLine($" Pontuação Atual: {_pontos} pontos | Nível {nivel} ({tituloNivel})");
        Console.WriteLine($"==================================================");
        Console.WriteLine();
    }

    private string ObterTituloNivel(int nivel)
    {
        if (nivel <= 1) return "Aprendiz Iniciante";
        if (nivel == 2) return "Buscador Dedicado";
        if (nivel == 3) return "Guerreiro da Disciplina";
        if (nivel == 4) return "Guardião Constante";
        return "Mestre das Metas Eternas";
    }

    public void ListarNomesDasMetas()
    {
        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_metas[i].ObterNome()}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada ainda.");
            return;
        }

        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    public void CriarMeta()
    {
        Console.WriteLine("Os tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas");
        Console.WriteLine("  4. Meta Negativa (Mau hábito a evitar)");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        // O "|" separa os campos no arquivo salvo, por isso não pode ficar no texto.
        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine().Replace("|", "/");

        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine().Replace("|", "/");

        Console.Write("Qual é a quantidade de pontos associada a essa meta? ");
        string pontos = Console.ReadLine();

        if (!int.TryParse(pontos, out int pontosValidados) || pontosValidados < 0)
        {
            Console.WriteLine("Valor de pontos inválido. Meta não criada.");
            return;
        }

        switch (tipo)
        {
            case "1":
                _metas.Add(new MetaSimples(nome, descricao, pontos));
                break;

            case "2":
                _metas.Add(new MetaEterna(nome, descricao, pontos));
                break;

            case "3":
                Console.Write("Quantas vezes essa meta precisa ser realizada para ganhar o bônus? ");
                if (!int.TryParse(Console.ReadLine(), out int total) || total <= 0)
                {
                    Console.WriteLine("Quantidade inválida. Meta não criada.");
                    return;
                }

                Console.Write("Qual é o bônus ao concluir todas as etapas? ");
                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Bônus inválido. Meta não criada.");
                    return;
                }

                _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
                break;

            case "4":
                _metas.Add(new MetaNegativa(nome, descricao, pontos));
                break;

            default:
                Console.WriteLine("Tipo de meta inválido.");
                return;
        }

        Console.WriteLine("Meta criada com sucesso!");
    }

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Não há metas cadastradas para registrar eventos.");
            return;
        }

        ListarNomesDasMetas();
        Console.Write("Qual meta você realizou? ");

        if (!int.TryParse(Console.ReadLine(), out int escolha) || escolha < 1 || escolha > _metas.Count)
        {
            Console.WriteLine("Seleção inválida.");
            return;
        }

        Meta metaSelecionada = _metas[escolha - 1];

        if (metaSelecionada.EstaConcluida())
        {
            Console.WriteLine("Esta meta já foi concluída anteriormente!");
            return;
        }

        int nivelAnterior = (_pontos / 500) + 1;

        metaSelecionada.RegistrarEvento();
        int pontosAlterados = metaSelecionada.CalcularPontosGanhos();
        _pontos += pontosAlterados;

        if (_pontos < 0)
        {
            _pontos = 0;
        }

        if (pontosAlterados >= 0)
        {
            Console.WriteLine($"Parabéns! Você ganhou {pontosAlterados} pontos!");
        }
        else
        {
            Console.WriteLine($"Atenção! Você perdeu {Math.Abs(pontosAlterados)} pontos por esse deslize.");
        }

        int novoNivel = (_pontos / 500) + 1;
        if (novoNivel > nivelAnterior)
        {
            Console.WriteLine($"*** SUBIU DE NÍVEL! Você alcançou o Nível {novoNivel}: {ObterTituloNivel(novoNivel)}! ***");
        }

        Console.WriteLine($"Agora você tem {_pontos} pontos.");
    }

    public void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para salvar as metas (ex: metas.txt)? ");
        string nomeArquivo = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nomeArquivo))
        {
            Console.WriteLine("Nome de arquivo inválido. Nada foi salvo.");
            return;
        }

        using (StreamWriter arquivoSaida = new StreamWriter(nomeArquivo))
        {
            arquivoSaida.WriteLine(_pontos);

            foreach (Meta meta in _metas)
            {
                arquivoSaida.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine($"Metas salvas com sucesso em '{nomeArquivo}'!");
    }

    public void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para carregar as metas (ex: metas.txt)? ");
        string nomeArquivo = Console.ReadLine();

        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeArquivo);

        if (linhas.Length == 0)
        {
            Console.WriteLine("O arquivo está vazio.");
            return;
        }

        _metas.Clear();
        _pontos = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string linha = linhas[i];
            int indiceDoisPontos = linha.IndexOf(':');

            if (indiceDoisPontos == -1)
            {
                continue;
            }

            string tipo = linha.Substring(0, indiceDoisPontos);
            string dados = linha.Substring(indiceDoisPontos + 1);
            string[] partes = dados.Split('|');

            switch (tipo)
            {
                case "MetaSimples":
                    _metas.Add(new MetaSimples(partes[0], partes[1], partes[2], bool.Parse(partes[3])));
                    break;

                case "MetaEterna":
                    _metas.Add(new MetaEterna(partes[0], partes[1], partes[2]));
                    break;

                case "MetaDeListaDeTarefas":
                    _metas.Add(new MetaDeListaDeTarefas(
                        partes[0],
                        partes[1],
                        partes[2],
                        int.Parse(partes[3]),
                        int.Parse(partes[4]),
                        int.Parse(partes[5])
                    ));
                    break;

                case "MetaNegativa":
                    _metas.Add(new MetaNegativa(partes[0], partes[1], partes[2], int.Parse(partes[3])));
                    break;
            }
        }

        Console.WriteLine($"Metas carregadas com sucesso de '{nomeArquivo}'!");
    }
}
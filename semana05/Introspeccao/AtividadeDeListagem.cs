using System;
using System.Collections.Generic;

public class AtividadeDeListagem : Atividade
{
    private int _contador;
    private List<string> _perguntas;
    private List<string> _perguntasDisponiveis;
    private Random _random;

    public AtividadeDeListagem()
        : base(
            "Atividade de Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
        _contador = 0;
        _random = new Random();

        _perguntas = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu o Espírito Santo neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };

        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine("Liste o máximo de respostas que puder para a seguinte pergunta:");
        Console.WriteLine($" --- {ObterPerguntaAleatoria()} ---");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.WriteLine();

        List<string> respostasUsuario = ObterListaDoUsuario();
        _contador = respostasUsuario.Count;

        Console.WriteLine($"Você listou {_contador} itens!");

        ExibirMensagemFinal();
    }

    public string ObterPerguntaAleatoria()
    {
        if (_perguntasDisponiveis.Count == 0)
        {
            _perguntasDisponiveis = new List<string>(_perguntas);
        }

        int indice = _random.Next(_perguntasDisponiveis.Count);
        string perguntaEscolhida = _perguntasDisponiveis[indice];
        _perguntasDisponiveis.RemoveAt(indice);

        return perguntaEscolhida;
    }

    public List<string> ObterListaDoUsuario()
    {
        List<string> itens = new List<string>();
        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.Write("> ");
            string entrada = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(entrada))
            {
                itens.Add(entrada);
            }
        }

        return itens;
    }
}
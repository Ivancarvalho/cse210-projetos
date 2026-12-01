using System;
using System.Collections.Generic;

public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes;
    private List<string> _perguntas;
    private List<string> _reflexoesDisponiveis;
    private List<string> _perguntasDisponiveis;
    private Random _random;

    public AtividadeDeReflexao()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida."
        )
    {
        _random = new Random();

        _reflexoes = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência que se aplica a outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };

        _reflexoesDisponiveis = new List<string>(_reflexoes);
        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        ExibirReflexoes();
        ExibirPerguntas();
        ExibirMensagemFinal();
    }

    public string ObterReflexoesAleatorias()
    {
        if (_reflexoesDisponiveis.Count == 0)
        {
            _reflexoesDisponiveis = new List<string>(_reflexoes);
        }

        int indice = _random.Next(_reflexoesDisponiveis.Count);
        string reflexaoEscolhida = _reflexoesDisponiveis[indice];
        _reflexoesDisponiveis.RemoveAt(indice);

        return reflexaoEscolhida;
    }

    public string ObterPerguntasAleatorias()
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

    public void ExibirReflexoes()
    {
        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");
        Console.WriteLine();
        Console.WriteLine($" --- {ObterReflexoesAleatorias()} ---");
        Console.WriteLine();
        Console.WriteLine("Quando tiver algo em mente, pressione Enter para continuar.");
        Console.ReadLine();
    }

    public void ExibirPerguntas()
    {
        Console.WriteLine("Agora pondere sobre cada uma das seguintes perguntas relacionadas a essa experiência.");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.Clear();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            string pergunta = ObterPerguntasAleatorias();
            Console.Write($"> {pergunta} ");
            ExibirProgresso(8);
            Console.WriteLine();
        }
    }
}
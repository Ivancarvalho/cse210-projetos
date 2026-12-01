using System;
using System.Collections.Generic;
using System.Threading;

public class Atividade
{
    private string _nome;
    private string _descricao;
    protected int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public int ObterDuracao()
    {
        return _duracao;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo(a) à {_nome}.");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();

        int duracaoEscolhida = 0;
        while (duracaoEscolhida <= 0)
        {
            Console.Write("Por quantos segundos você gostaria de realizar esta atividade? ");
            string entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out duracaoEscolhida) || duracaoEscolhida <= 0)
            {
                Console.WriteLine("Por favor, digite um número inteiro positivo.");
            }
        }

        _duracao = duracaoEscolhida;

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirProgresso(5);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem!");
        ExibirProgresso(4);

        Console.WriteLine();
        Console.WriteLine($"Você concluiu mais {_duracao} segundos de {_nome}.");
        ExibirProgresso(5);
    }

    public void ExibirProgresso(int segundos)
    {
        List<string> caracteresSpinner = new List<string> { "|", "/", "-", "\\" };
        DateTime horaFinal = DateTime.Now.AddSeconds(segundos);
        int indice = 0;

        while (DateTime.Now < horaFinal)
        {
            string caractereAtual = caracteresSpinner[indice];
            Console.Write(caractereAtual);
            Thread.Sleep(250);
            Console.Write("\b \b");

            indice = (indice + 1) % caracteresSpinner.Count;
        }
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            string textoNumero = i.ToString();
            Console.Write(textoNumero);
            Thread.Sleep(1000);

            string apagar = new string('\b', textoNumero.Length)
                          + new string(' ', textoNumero.Length)
                          + new string('\b', textoNumero.Length);
            Console.Write(apagar);
        }
    }
}
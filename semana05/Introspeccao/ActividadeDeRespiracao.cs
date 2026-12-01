using System;

public class ActividadeDeRespiracao : Atividade
{
    public ActividadeDeRespiracao()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");
            ExibirContagemRegressiva(4);
            Console.WriteLine();

            if (DateTime.Now >= horaFinal)
            {
                break;
            }

            Console.Write("Expire... ");
            ExibirContagemRegressiva(6);
            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}
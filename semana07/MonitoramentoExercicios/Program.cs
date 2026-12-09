using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Atividade> atividades = new List<Atividade>
        {
            new Corrida("03 Nov 2026", 30, 4.8),
            new Ciclismo("05 Nov 2026", 45, 20.0),
            new Natacao("08 Nov 2026", 40, 40)
        };

        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.ObterResumo());
        }
    }
}
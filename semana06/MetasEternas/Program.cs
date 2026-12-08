using System;

// PARA EXCEDER OS REQUISITOS (100%):
// 1. Sistema de Níveis e Patentes (Gamificação): A classe GerenciadorDeMetas calcula e exibe
//    dinamicamente o nível e o título do jogador a cada 500 pontos acumulados, notificando
//    quando o usuário sobe de nível ao registrar eventos.
// 2. Novo Tipo de Meta Polimórfica (MetaNegativa): Criei a classe derivada MetaNegativa para
//    monitorar maus hábitos. Ao registrar um evento nessa meta, o polimorfismo sobrescreve o
//    cálculo de pontos para descontar pontos do total e contabilizar o número de deslizes.

class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}
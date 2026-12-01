using System;

// PARA EXCEDER OS REQUISITOS (100%):
// 1. Seleção aleatória sem repetição: Nas classes AtividadeDeReflexao e AtividadeDeListagem,
//    implementei listas de controle para garantir que nenhuma reflexão ou pergunta seja sorteada
//    novamente até que todas as opções disponíveis tenham sido apresentadas pelo menos uma vez.
// 2. Registro de estatísticas da sessão: O programa monitora e exibe no menu principal quantas
//    vezes cada atividade foi concluída e o tempo total acumulado (em segundos) de prática.

class Program
{
    static void Main(string[] args)
    {
        ActividadeDeRespiracao respiracao = new ActividadeDeRespiracao();
        AtividadeDeReflexao reflexao = new AtividadeDeReflexao();
        AtividadeDeListagem listagem = new AtividadeDeListagem();

        int contagemRespiracao = 0;
        int contagemReflexao = 0;
        int contagemListagem = 0;
        int tempoTotalSegundos = 0;

        string opcao = "";

        while (opcao != "4")
        {
            Console.Clear();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Sair");
            Console.WriteLine();
            Console.WriteLine($"Resumo da Sessão: Respiração ({contagemRespiracao}x) | Reflexão ({contagemReflexao}x) | Listagem ({contagemListagem}x) | Tempo Total: {tempoTotalSegundos}s");
            Console.WriteLine();
            Console.Write("Selecione uma opção do menu: ");

            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    respiracao.Executar();
                    contagemRespiracao++;
                    tempoTotalSegundos += respiracao.ObterDuracao();
                    break;

                case "2":
                    reflexao.Executar();
                    contagemReflexao++;
                    tempoTotalSegundos += reflexao.ObterDuracao();
                    break;

                case "3":
                    listagem.Executar();
                    contagemListagem++;
                    tempoTotalSegundos += listagem.ObterDuracao();
                    break;

                case "4":
                    Console.WriteLine("\nObrigado por reservar um tempo para sua introspecção. Até logo!");
                    break;

                default:
                    Console.WriteLine("\nOpção inválida. Pressione Enter para tentar novamente.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
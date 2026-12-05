// Requisitos Extra:
// 1. Adicionado contador de sessões concluídas por tipo de atividade durante a execução do programa.
// 2. Validação segura de entrada numérica para duração e opções do menu (evitando exceções por texto vazio ou inválido).
// 3. Limpeza de espaços em branco e contagem de itens válidos na atividade de listagem.

using System;

class Program
{
    static void Main(string[] args)
    {
        int totalRespiracao = 0;
        int totalReflexao = 0;
        int totalListagem = 0;

        bool executando = true;

        while (executando)
        {
            Console.Clear();
            Console.WriteLine("Menu de Opções:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Exibir resumo de sessões realizadas");
            Console.WriteLine("  5. Sair");
            Console.Write("Escolha uma opção no menu: ");

            string escolha = Console.ReadLine() ?? "";

            switch (escolha)
            {
                case "1":
                    AtividadeRespiracao respiracao = new AtividadeRespiracao();
                    respiracao.Executar();
                    totalRespiracao++;
                    break;

                case "2":
                    AtividadeReflexao reflexao = new AtividadeReflexao();
                    reflexao.Executar();
                    totalReflexao++;
                    break;

                case "3":
                    AtividadeListagem listagem = new AtividadeListagem();
                    listagem.Executar();
                    totalListagem++;
                    break;

                case "4":
                    Console.WriteLine("\n--- Resumo da Sessão Atual ---");
                    Console.WriteLine($"Respiração: {totalRespiracao}");
                    Console.WriteLine($"Reflexão:   {totalReflexao}");
                    Console.WriteLine($"Listagem:   {totalListagem}");
                    Console.WriteLine("\nPressione Enter para voltar ao menu...");
                    Console.ReadLine();
                    break;

                case "5":
                    executando = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    System.Threading.Thread.Sleep(1200);
                    break;
            }
        }
    }
}
using System;

// ============================================================================
// Adicionei dois recursos para apoiar a prática real de memorização:
// 1. Comando "dica": quando o usuário trava em uma palavra oculta, digitar
//    "dica" revela aleatoriamente uma das palavras já ocultas para destravar
//    a memória, contabilizando quantas dicas foram usadas no resumo final.
// 2. Barra de progresso e contador de palavras restantes no cabeçalho,
//    ajudando o usuário a acompanhar o avanço da memorização a cada rodada.
// ============================================================================

class Program
{
    static void Main()
    {
        Referencia referencia = new Referencia("Proverbios", 3, 5, 6);
        string textoPassagem = "Confie no Senhor de todo o coracao e nao se apoie no proprio entendimento";

        Escritura escritura = new Escritura(referencia, textoPassagem);
        int rodadas = 0;
        int dicasUsadas = 0;

        while (true)
        {
            Console.Clear();
            ExibirCabecalhoProgresso(escritura, rodadas, dicasUsadas);
            Console.WriteLine(escritura.ObterTextoCompleto());
            Console.WriteLine();

            if (escritura.TodasOcultas())
            {
                Console.WriteLine("Parabens! Todas as palavras foram ocultadas.");
                Console.WriteLine($"Total de rodadas: {rodadas} | Dicas utilizadas: {dicasUsadas}");
                break;
            }

            Console.Write("Pressione ENTER para ocultar palavras, digite \"dica\" para revelar uma, ou \"sair\": ");
            string entrada = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (entrada == "sair")
            {
                Console.WriteLine("Programa encerrado. Continue praticando!");
                break;
            }

            if (entrada == "dica")
            {
                if (escritura.RevelarPalavraOculta())
                {
                    dicasUsadas++;
                }
                continue;
            }

            escritura.OcultarPalavrasAleatorias(3);
            rodadas++;
        }
    }

    private static void ExibirCabecalhoProgresso(Escritura escritura, int rodadas, int dicasUsadas)
    {
        int total = escritura.TotalPalavras;
        int ocultas = escritura.PalavrasOcultas;
        int restantes = total - ocultas;
        int percentual = total == 0 ? 100 : (int)Math.Round((double)ocultas / total * 100);

        Console.WriteLine($"Progresso: {percentual}% oculto | Restantes visiveis: {restantes}/{total} | Rodadas: {rodadas} | Dicas: {dicasUsadas}");
        Console.WriteLine(new string('-', 72));
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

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

class Referencia
{
    private readonly string _livro;
    private readonly int _capitulo;
    private readonly int _versiculoInicial;
    private readonly int? _versiculoFinal;

    public Referencia(string livro, int capitulo, int versiculo)
    {
        _livro = livro;
        _capitulo = capitulo;
        _versiculoInicial = versiculo;
        _versiculoFinal = null;
    }

    public Referencia(string livro, int capitulo, int versiculoInicial, int versiculoFinal)
    {
        _livro = livro;
        _capitulo = capitulo;
        _versiculoInicial = versiculoInicial;
        _versiculoFinal = versiculoFinal;
    }

    public string FormatarReferencia()
    {
        if (_versiculoFinal.HasValue)
        {
            return $"{_livro} {_capitulo}:{_versiculoInicial}-{_versiculoFinal.Value}";
        }

        return $"{_livro} {_capitulo}:{_versiculoInicial}";
    }
}

class Palavra
{
    private readonly string _texto;
    private bool _estaOculta;

    public Palavra(string texto)
    {
        _texto = texto;
        _estaOculta = false;
    }

    public bool EstaOculta => _estaOculta;

    public void Ocultar()
    {
        _estaOculta = true;
    }

    public void Revelar()
    {
        _estaOculta = false;
    }

    public string ObterTextoExibicao()
    {
        if (!_estaOculta)
        {
            return _texto;
        }

        return new string('_', _texto.Length);
    }
}

class Escritura
{
    private readonly Referencia _referencia;
    private readonly List<Palavra> _palavras;
    private readonly Random _geradorAleatorio;

    public Escritura(Referencia referencia, string texto)
    {
        _referencia = referencia;
        _palavras = texto
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => new Palavra(p))
            .ToList();
        _geradorAleatorio = new Random();
    }

    public int TotalPalavras => _palavras.Count;

    public int PalavrasOcultas => _palavras.Count(p => p.EstaOculta);

    public void OcultarPalavrasAleatorias(int quantidade)
    {
        List<Palavra> palavrasVisiveis = _palavras.Where(p => !p.EstaOculta).ToList();
        int limite = Math.Min(quantidade, palavrasVisiveis.Count);

        for (int i = 0; i < limite; i++)
        {
            int indice = _geradorAleatorio.Next(palavrasVisiveis.Count);
            palavrasVisiveis[indice].Ocultar();
            palavrasVisiveis.RemoveAt(indice);
        }
    }

    public bool RevelarPalavraOculta()
    {
        List<Palavra> palavrasOcultas = _palavras.Where(p => p.EstaOculta).ToList();
        if (palavrasOcultas.Count == 0)
        {
            return false;
        }

        int indice = _geradorAleatorio.Next(palavrasOcultas.Count);
        palavrasOcultas[indice].Revelar();
        return true;
    }

    public bool TodasOcultas()
    {
        return _palavras.All(p => p.EstaOculta);
    }

    public string ObterTextoCompleto()
    {
        string corpoTexto = string.Join(" ", _palavras.Select(p => p.ObterTextoExibicao()));
        return $"{_referencia.FormatarReferencia()} — {corpoTexto}";
    }
}
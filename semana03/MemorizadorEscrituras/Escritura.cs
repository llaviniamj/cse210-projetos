using System;
using System.Collections.Generic;
using System.Linq;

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
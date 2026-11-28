using System;
using System.Collections.Generic;

public class Video
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int DuracaoSegundos { get; set; }
    private List<Comentario> _comentarios;

    public Video(string titulo, string autor, int duracaoSegundos)
    {
        Titulo = titulo;
        Autor = autor;
        DuracaoSegundos = duracaoSegundos;
        _comentarios = new List<Comentario>();
    }

    public void AdicionarComentario(Comentario comentario)
    {
        _comentarios.Add(comentario);
    }

    public int ObterQuantidadeComentarios()
    {
        return _comentarios.Count;
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Título: {Titulo}");
        Console.WriteLine($"Autor: {Autor}");
        Console.WriteLine($"Duração: {DuracaoSegundos} segundos");
        Console.WriteLine($"Número de comentários: {ObterQuantidadeComentarios()}");
        Console.WriteLine("Comentários:");
        foreach (Comentario comentario in _comentarios)
        {
            Console.WriteLine($"  - {comentario.ObterResumo()}");
        }
    }
}
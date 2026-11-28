using System;
using System.Collections.Generic;

public class Video
{
    private string _titulo;
    private string _autor;
    private int _duracaoSegundos;
    private List<Comentario> _comentarios;

    public Video(string titulo, string autor, int duracaoSegundos)
    {
        _titulo = titulo;
        _autor = autor;
        _duracaoSegundos = duracaoSegundos;
        _comentarios = new List<Comentario>();
    }

    public string Titulo
    {
        get { return _titulo; }
        set { _titulo = value; }
    }

    public string Autor
    {
        get { return _autor; }
        set { _autor = value; }
    }

    public int DuracaoSegundos
    {
        get { return _duracaoSegundos; }
        set { _duracaoSegundos = value; }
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
        Console.WriteLine($"Título: {_titulo}");
        Console.WriteLine($"Autor: {_autor}");
        Console.WriteLine($"Duração: {_duracaoSegundos} segundos");
        Console.WriteLine($"Número de comentários: {ObterQuantidadeComentarios()}");
        Console.WriteLine("Comentários:");
        foreach (Comentario comentario in _comentarios)
        {
            Console.WriteLine($"  - {comentario.ObterResumo()}");
        }
    }
}
using System;

public class Comentario
{
    private string _nomeAutor;
    private string _texto;

    public Comentario(string nomeAutor, string texto)
    {
        _nomeAutor = nomeAutor;
        _texto = texto;
    }

    public string NomeAutor
    {
        get { return _nomeAutor; }
        set { _nomeAutor = value; }
    }

    public string Texto
    {
        get { return _texto; }
        set { _texto = value; }
    }

    public string ObterResumo()
    {
        return $"{_nomeAutor}: {_texto}";
    }
}
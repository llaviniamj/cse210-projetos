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
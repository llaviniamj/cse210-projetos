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
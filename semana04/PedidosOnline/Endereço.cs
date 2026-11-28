using System;

public class Endereco
{
    private string _rua;
    private string _cidade;
    private string _estado;
    private string _pais;

    public Endereco(string rua, string cidade, string estado, string pais)
    {
        _rua = rua;
        _cidade = cidade;
        _estado = estado;
        _pais = pais;
    }

    public string Rua
    {
        get { return _rua; }
        set { _rua = value; }
    }

    public string Cidade
    {
        get { return _cidade; }
        set { _cidade = value; }
    }

    public string Estado
    {
        get { return _estado; }
        set { _estado = value; }
    }

    public string Pais
    {
        get { return _pais; }
        set { _pais = value; }
    }

    public bool EhNosEUA()
    {
        string paisLimpo = _pais.Trim().ToUpper();
        return paisLimpo == "USA" || paisLimpo == "EUA" || paisLimpo == "UNITED STATES" || paisLimpo == "ESTADOS UNIDOS";
    }

    public string ObterEnderecoFormatado()
    {
        return $"{_rua}\n{_cidade}, {_estado}\n{_pais}";
    }
}
using System;
using System.Collections.Generic;
using System.Text;

public class Pedido
{
    private List<Produto> _produtos;
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
        _produtos = new List<Produto>();
    }

    public Cliente Cliente
    {
        get { return _cliente; }
        set { _cliente = value; }
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    public double CalcularCustoTotal()
    {
        double subtotalProdutos = 0;
        foreach (Produto produto in _produtos)
        {
            subtotalProdutos += produto.CalcularCustoTotal();
        }

        double custoEnvio = _cliente.MoraNosEUA() ? 5.0 : 35.0;
        return subtotalProdutos + custoEnvio;
    }

    public string ObterEtiquetaEmbalagem()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Etiqueta de Embalagem:");
        foreach (Produto produto in _produtos)
        {
            sb.AppendLine($"- {produto.Nome} (ID: {produto.IdProduto})");
        }
        return sb.ToString().TrimEnd();
    }

    public string ObterEtiquetaEnvio()
    {
        return $"Etiqueta de Envio:\n{_cliente.Nome}\n{_cliente.Endereco.ObterEnderecoFormatado()}";
    }
}
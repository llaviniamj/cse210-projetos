using System;

class Program
{
    static void Main(string[] args)
    {
        Endereco endereco1 = new Endereco("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Cliente cliente1 = new Cliente("Lucas Almeida", endereco1);
        Pedido pedido1 = new Pedido(cliente1);
        pedido1.AdicionarProduto(new Produto("Teclado Mecânico", "PRD-101", 65.00, 1));
        pedido1.AdicionarProduto(new Produto("Mouse Sem Fio", "PRD-102", 25.00, 2));
        pedido1.AdicionarProduto(new Produto("Mousepad XL", "PRD-103", 15.00, 1));

        Console.WriteLine("--- Pedido 1 ---");
        Console.WriteLine(pedido1.ObterEtiquetaEmbalagem());
        Console.WriteLine();
        Console.WriteLine(pedido1.ObterEtiquetaEnvio());
        Console.WriteLine($"\nPreço Total: ${pedido1.CalcularCustoTotal():F2}");
        Console.WriteLine();

        Endereco endereco2 = new Endereco("Rua 14, 450", "Anápolis", "GO", "Brasil");
        Cliente cliente2 = new Cliente("Mariana Costa", endereco2);
        Pedido pedido2 = new Pedido(cliente2);
        pedido2.AdicionarProduto(new Produto("Fone de Ouvido", "PRD-201", 40.00, 1));
        pedido2.AdicionarProduto(new Produto("Cabo USB-C", "PRD-202", 10.00, 3));

        Console.WriteLine("--- Pedido 2 ---");
        Console.WriteLine(pedido2.ObterEtiquetaEmbalagem());
        Console.WriteLine();
        Console.WriteLine(pedido2.ObterEtiquetaEnvio());
        Console.WriteLine($"\nPreço Total: ${pedido2.CalcularCustoTotal():F2}");
    }
}
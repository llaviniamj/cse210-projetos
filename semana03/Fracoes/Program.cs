using System;

class Program
{
    static void Main()
    {
        Fracao f1 = new Fracao();
        Fracao f2 = new Fracao(6);
        Fracao f3 = new Fracao(6, 7);

        Console.WriteLine($"f1: {f1.ObterFracaoEmTexto()}");
        Console.WriteLine($"f2: {f2.ObterFracaoEmTexto()}");
        Console.WriteLine($"f3: {f3.ObterFracaoEmTexto()}");

        Console.WriteLine();

        Fracao fEditavel = new Fracao();
        fEditavel.DefinirNumerador(3);
        fEditavel.DefinirDenominador(4);
        Console.WriteLine($"Editada via getters: {fEditavel.ObterNumerador()}/{fEditavel.ObterDenominador()}");

        Console.WriteLine();

        Fracao[] exemplos =
        {
            new Fracao(),     
            new Fracao(5),    
            new Fracao(3, 4),  
            new Fracao(1, 3)   
        };

        foreach (Fracao fracao in exemplos)
        {
            Console.WriteLine(fracao.ObterFracaoEmTexto());
            Console.WriteLine(fracao.ObterFracaoEmDecimal());
        }
    }
}
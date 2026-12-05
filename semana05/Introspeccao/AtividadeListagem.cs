using System;
using System.Collections.Generic;

public class AtividadeListagem : Atividade
{
    private List<string> _prompts;
    private List<string> _itens;
    private Random _random;

    public AtividadeListagem()
        : base(
            "Atividade de Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
        _random = new Random();
        _itens = new List<string>();
        _prompts = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu paz e gratidão neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        _itens.Clear();

        string promptEscolhido = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine("\nListe o máximo de itens que conseguir para o tema a seguir:");
        Console.WriteLine($"--- {promptEscolhido} ---");
        Console.Write("Você começará em: ");
        MostrarContagemRegressiva(5);
        Console.WriteLine("\nComece a digitar e pressione Enter após cada item:");

        DateTime fim = DateTime.Now.AddSeconds(Duracao);

        while (DateTime.Now < fim)
        {
            Console.Write("> ");
            string item = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(item))
            {
                _itens.Add(item.Trim());
            }
        }

        Console.WriteLine($"\nVocê listou {_itens.Count} itens!");
        ExibirMensagemFinal();
    }
}
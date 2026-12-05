using System;
using System.Collections.Generic;

public class AtividadeReflexao : Atividade
{
    private List<string> _prompts;
    private List<string> _perguntas;
    private Random _random;

    public AtividadeReflexao()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida."
        )
    {
        _random = new Random();
        _prompts = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência que se aplica a outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        string promptEscolhido = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine($"\nConsidere o seguinte tema:\n>> {promptEscolhido}\n");
        Console.WriteLine("Quando estiver pronto, pressione Enter para começar a refletir nas perguntas.");
        Console.ReadLine();

        DateTime fim = DateTime.Now.AddSeconds(Duracao);

        while (DateTime.Now < fim)
        {
            string pergunta = _perguntas[_random.Next(_perguntas.Count)];
            Console.WriteLine($"\n> {pergunta}");
            MostrarSpinner(6);
        }

        ExibirMensagemFinal();
    }
}
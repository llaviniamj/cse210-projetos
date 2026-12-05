using System;
using System.Threading;

public class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
        _duracao = 30;
    }

    public int Duracao
    {
        get { return _duracao; }
        protected set { _duracao = value > 0 ? value : 30; }
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"--- {_nome} ---\n");
        Console.WriteLine(_descricao);
        Console.Write("\nPor quantos segundos você gostaria que esta sessão durasse? ");

        string entrada = Console.ReadLine() ?? "";
        if (int.TryParse(entrada, out int segundos) && segundos > 0)
        {
            _duracao = segundos;
        }
        else
        {
            Console.WriteLine("Entrada inválida. Usando duração padrão de 30 segundos.");
            _duracao = 30;
            Thread.Sleep(1500);
        }

        Console.WriteLine("\nPrepare-se para começar...");
        MostrarSpinner(3);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine("\nMuito bom! Você fez um ótimo trabalho.");
        MostrarSpinner(3);
        Console.WriteLine($"\nVocê concluiu a atividade \"{_nome}\" com duração de {_duracao} segundos.");
        MostrarSpinner(3);
    }

    public void MostrarSpinner(int segundos)
    {
        string[] frames = { "|", "/", "-", "\\" };
        DateTime fim = DateTime.Now.AddSeconds(segundos);
        int i = 0;

        while (DateTime.Now < fim)
        {
            Console.Write(frames[i % frames.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;
        }
    }

    public void MostrarContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefaSimples = new Tarefa("Lucas Ferreira", "Equações do 1º Grau");
        Console.WriteLine(tarefaSimples.ObterResumo());
        Console.WriteLine();

        TarefaDeMatematica tarefaMat = new TarefaDeMatematica("Beatriz Costa", "Geometria Plana", "4.2", "1-12, 15");
        Console.WriteLine(tarefaMat.ObterResumo());
        Console.WriteLine(tarefaMat.ObterListaDeTarefas());
        Console.WriteLine();

        TarefaDeRedacao tarefaRed = new TarefaDeRedacao("Rafael Almeida", "História do Brasil", "O Ciclo do Café e a Modernização Urbana");
        Console.WriteLine(tarefaRed.ObterResumo());
        Console.WriteLine(tarefaRed.ObterInformacoesDaRedacao());
    }
}
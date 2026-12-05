using System;

public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime fim = DateTime.Now.AddSeconds(Duracao);
        bool inspirar = true;

        while (DateTime.Now < fim)
        {
            Console.WriteLine(inspirar ? "\nInspire..." : "\nExpire...");
            MostrarContagemRegressiva(4);
            inspirar = !inspirar;
        }

        ExibirMensagemFinal();
    }
}
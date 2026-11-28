using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Pintando Paisagens em Aquarela Passo a Passo", "Ateliê Aquarela & Traço", 620);
        video1.AdicionarComentario(new Comentario("Clara Mendes", "A transição das cores no céu ficou linda demais!"));
        video1.AdicionarComentario(new Comentario("Rafael Nunes", "Qual gramatura de papel você recomenda para iniciantes?"));
        video1.AdicionarComentario(new Comentario("Bianca Lima", "Testei a técnica úmido sobre úmido hoje e deu super certo."));
        videos.Add(video1);

        Video video2 = new Video("Tutorial de Dança Completo — Coreografia Passo a Passo", "Estúdio Ritmo & Movimento", 480);
        video2.AdicionarComentario(new Comentario("Mariana Alves", "A parte em câmera lenta no refrão ajudou muito a pegar os passos."));
        video2.AdicionarComentario(new Comentario("Lucas Rocha", "Finalmente consegui acertar a virada do segundo verso!"));
        video2.AdicionarComentario(new Comentario("Fernanda Dias", "Explicação super clara, já quero o tutorial da próxima música."));
        video2.AdicionarComentario(new Comentario("Pedro Costa", "Ensaiando aqui em casa desde cedo, muito bom!"));
        videos.Add(video2);

        Video video3 = new Video("Melhores Manhwas de 2026 Que Você Precisa Ler", "Leitura & Quadrinhos", 750);
        video3.AdicionarComentario(new Comentario("Sofia Martins", "A arte do segundo da lista está absurda nesta temporada."));
        video3.AdicionarComentario(new Comentario("Gabriel Souza", "Já coloquei três dessas recomendações na minha lista de leitura."));
        video3.AdicionarComentario(new Comentario("Larissa Gomes", "Concordo totalmente com o primeiro lugar, história envolvente demais."));
        videos.Add(video3);

        Video video4 = new Video("Top 5 Melhores Livros de Fantasia para Maratonar", "Estante Encantada", 890);
        video4.AdicionarComentario(new Comentario("Beatriz Ferreira", "A construção de mundo do top 1 é simplesmente inesquecível."));
        video4.AdicionarComentario(new Comentario("Matheus Silva", "Li o quarto indicado mês passado e não consegui largar até acabar."));
        video4.AdicionarComentario(new Comentario("Juliana Castro", "Ótimas escolhas, só livro com personagens marcantes!"));
        videos.Add(video4);

        foreach (Video video in videos)
        {
            Console.WriteLine("----------------------------------------");
            video.ExibirDetalhes();
        }
        Console.WriteLine("----------------------------------------");
    }
}
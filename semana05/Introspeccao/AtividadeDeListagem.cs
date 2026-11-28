using System;
using System.Collections.Generic;

public class AtividadeDeListagem : Atividade
{
    private int _contador;
    private List<string> _perguntas;

    public AtividadeDeListagem() : base("Listagem", "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida.")
    {
        _contador = 0;
        _perguntas = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são suas forças pessoais?",
            "Quem você ajudou recentemente?",
            "Qual é sua maior motivação?",
            "O que você mais gosta de fazer?"
        };
    }
    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine(ObterPerguntaAleatoria());

        Console.WriteLine("Comece a pensar...");
        ExibirContagemRegressiva(5);

        Console.WriteLine();
        Console.WriteLine("Comece a escrever suas respostas:");

        List<string> respostas = ObterListaDeUsuario();

        _contador = respostas.Count;

        Console.WriteLine();
        Console.WriteLine($"Você escreveu {_contador} respostas.");

        ExibirMensagemFinal();
    }
    public string ObterPerguntaAleatoria()
    {
        Random aleatorio = new Random();
        int numero = aleatorio.Next(_perguntas.Count);

        return _perguntas[numero];
    }
    public List<string> ObterListaDeUsuario()
    {
       List<string> respostas = new List<string>();

       DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

       while (DateTime.Now < fim)
        {
            if (Console.KeyAvailable)
            {
                string resposta = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(resposta))
                {
                    respostas.Add(resposta);
                }
            }
            else
            {
                System.Threading.Thread.Sleep(100);   
            }
        }

        return respostas;
    }
}

    




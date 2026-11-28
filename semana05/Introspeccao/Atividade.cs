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
    }
    public void ExibirMensagemInicial()
    {
        Console.WriteLine($"Bem-vindo à atividade de {_nome}.");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();

        Console.Write("Por quanto tempo, em segundos, você gostaria de realizar esta atividade? ");
        _duracao = int.Parse(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Prepare-se para começar...");
        ExibirProgresso(3);
        Console.WriteLine();
    }
    public int ObterDuracao()
    {
        return _duracao;
    }
    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Bom trabalho!");
        ExibirProgresso(3);

        Console.WriteLine();
        Console.WriteLine($"Você concluiu {_duracao} segundos da atividade de {_nome}.");

        ExibirProgresso(3);
        Console.WriteLine();
    }
    public void ExibirProgresso(int segundos)
    {
        string[] animacao = { "|", "/", "-", "\\" };

        for (int i = 0; i < segundos; i++)
        {
            Console.Write(animacao[i % animacao.Length]);
            Thread.Sleep(500);
            Console.Write("\b \b");
        }

    }
    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }

    }
}
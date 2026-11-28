using System;
using System.Collections.Generic;
public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes;
    private List<string> _perguntas;
    private List<string> _perguntasUsadas;


    public AtividadeDeReflexao() : base("Reflexão", "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência.")
    {
        _perguntasUsadas = new List<string>();

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência?",
            "O que você aprendeu sobre si mesmo?",
            "Como você pode manter essa experiência em mente no futuro?"
        };

        _reflexoes = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };
    }
    public void Executar()
    {
        ExibirMensagemInicial();

        Random aleatorio = new Random();

        Console.WriteLine();
        Console.WriteLine(ObterReflexaoAleatoria());

        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            Console.WriteLine();
            Console.WriteLine(ObterPerguntaAleatoria());
            Console.WriteLine("Reflita sobre esta pergunta:");

            ExibirProgresso(5);
        }

        ExibirMensagemFinal();
    }
    public string ObterReflexaoAleatoria()
    {
        Random aleatorio = new Random();
        return _reflexoes[aleatorio.Next(_reflexoes.Count)];
    }
    public string ObterPerguntaAleatoria()
    {
        if (_perguntasUsadas.Count == _perguntas.Count)
        {
            _perguntasUsadas.Clear();
        }

        List<string> disponiveis = new List<string>();

        foreach (string pergunta in _perguntas)
        {
            if (!_perguntasUsadas.Contains(pergunta))
            {
                disponiveis.Add(pergunta);
            }
        }

        Random aleatorio = new Random();
        string escolhida = disponiveis[aleatorio.Next(disponiveis.Count)];

        _perguntasUsadas.Add(escolhida);

        return escolhida;
    }
}



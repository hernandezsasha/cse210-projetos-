using System;
using System.Threading;

public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao() : base("Respiração", "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    {

    }
    public void Executar()
    {
        ExibirMensagemInicial();
        int restante = ObterDuracao();

        while(restante > 0)
        {
            Console.WriteLine();
            Console.Write("Inspire...");
            int inspirar = Math.Min(4, restante);
            ExibirContagemRegressiva(inspirar);
            restante -= inspirar;

            if(restante > 0)
            {
                Console.WriteLine();
                Console.Write("Expire...");
                int expirar = Math.Min(6, restante);
                ExibirContagemRegressiva(expirar);  
                restante -= expirar;
            }
        }

        ExibirMensagemFinal();
    }
}

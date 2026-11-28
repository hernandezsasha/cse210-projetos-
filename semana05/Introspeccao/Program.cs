using System;

class Program
{
// Criatividade: as perguntas da atividade de reflexão
// não se repetem até que todas sejam utilizadas.
    static void Main(string[] args)
    {
        int opcao = 0;

        while (opcao != 4)
        {
            Console.WriteLine();
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Atividade de Respiração:");
            Console.WriteLine("2. Atividade de Reflexão:");
            Console.WriteLine("3. Atividade de Listagem:");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                AtividadeDeRespiracao atividade = new AtividadeDeRespiracao();
                atividade.Executar();
            }
            else if (opcao == 2)
            {
                AtividadeDeReflexao atividade = new AtividadeDeReflexao();
                atividade.Executar();
            }

            else if (opcao == 3)
            {
                AtividadeDeListagem atividade = new AtividadeDeListagem();
                atividade.Executar();
            }

        }
    }
}
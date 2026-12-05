using System;
using System.Collections.Generic;
using System.IO;
public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void ExibirPontuacao()
    {
        Console.WriteLine($"Você tem {_pontos} pontos.");

        if (_pontos >=50)
        {
            Console.WriteLine("Nível: Dedicado");
        }
        else
        {
            Console.WriteLine("Nível: Iniciante");
        }
    }

    public void ExibirMetas()
    {
        Console.WriteLine("Suas metas:");

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    public void CriarMeta(Meta meta)
    {
        _metas.Add(meta);
    }

    public void RegistrarEvento(int indice)
    {
        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Número de meta inválido.");
            return;
        }

        int pontosGanhos = _metas[indice].RegistrarEvento();

        _pontos += pontosGanhos;

        Console.WriteLine($"Você ganhou {pontosGanhos} pontos!");
    }

    public void SalvarMetas(string nomeArquivo)
    {
        using (StreamWriter arquivo = new StreamWriter(nomeArquivo))
        {
            arquivo.WriteLine(_pontos);

            foreach (Meta meta in _metas)
            {
                arquivo.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine("Metas salvas com sucesso!");
    }

    public void CarregarMetas(string nomeArquivo)
    {
        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeArquivo);

        _pontos = int.Parse(linhas[0]);

        _metas.Clear();

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split(',');

            string[] identificacao = partes[0].Split(':');

            string tipo = identificacao[0];
            string nome = identificacao[1];
            if (tipo == "Simples")
            {
                string descricao = partes[1];
                int pontos = int.Parse(partes[2]);
                bool concluida = bool.Parse(partes[3]);

                MetaSimples meta = new MetaSimples(nome, descricao, pontos);

                if (concluida)
                {
                    meta.RegistrarEvento();
                }

                _metas.Add(meta);
            }
            else if (tipo == "Eterna")
            {
                string descricao = partes[1];
                int pontos = int.Parse(partes[2]);

                MetaEterna meta = new MetaEterna(nome, descricao, pontos);

                _metas.Add(meta);
            }
            else if (tipo == "Lista")
            {
                string descricao = partes[1];
                int pontos = int.Parse(partes[2]);
                int concluidas = int.Parse(partes[3]);
                int total = int.Parse(partes[4]);
                int bonus = int.Parse(partes[5]);

                MetaDeListaDeTarefas meta = new MetaDeListaDeTarefas(
                    nome, descricao, pontos, total, bonus);

                for (int j = 0; j < concluidas; j++)
                {
                    meta.RegistrarEvento();
                }

                _metas.Add(meta);
            }

            Console.WriteLine("Metas carregadas com sucesso!");
        }
    }

    public void Iniciar()
    {
        string opcao = "";

        while (opcao != "7")
        {
            Console.WriteLine("\nMenu de Metas Eternas");
            Console.WriteLine("1. Exibir pontuação");
            Console.WriteLine("2. Listar metas");
            Console.WriteLine("3. Criar nova meta");
            Console.WriteLine("4. Registrar evento");
            Console.WriteLine("5. Salvar metas");
            Console.WriteLine("6. Carregar metas");
            Console.WriteLine("7. Sair ");


            Console.Write("Digite uma opção: ");

            opcao = Console.ReadLine();

            if (opcao == "1")
            {
                ExibirPontuacao();
            }
            else if (opcao == "2")
            {
                ExibirMetas();
            }
            else if (opcao == "3")
            {
                Console.WriteLine("Qual tipo de meta deseja criar?");
                Console.WriteLine("1. Meta simples");
                Console.WriteLine("2. Meta eterna");
                Console.WriteLine("3. Meta de lista");
                Console.Write("Escolha uma opção: ");

                string tipoMeta = Console.ReadLine();

                Console.Write("Digite o nome da meta: ");
                string nome = Console.ReadLine();

                Console.Write("Digite a descrição da meta: ");
                string descricao = Console.ReadLine();

                Console.Write("Quantos pontos vale essa meta? ");
                int pontos = int.Parse(Console.ReadLine());

                if (tipoMeta == "1")
                {
                    MetaSimples meta = new MetaSimples(nome, descricao, pontos);

                    CriarMeta(meta);

                    Console.WriteLine("Meta simples criada com sucesso!");
                }
                else if (tipoMeta == "2")
                {
                    MetaEterna meta = new MetaEterna(nome, descricao, pontos);

                    CriarMeta(meta);

                    Console.WriteLine("Meta eterna criada com sucesso!");
                }
                else if (tipoMeta == "3")
                {
                    Console.Write("Quantas vezes deseja realizar essa meta? ");
                    int total = int.Parse(Console.ReadLine());

                    Console.Write("Quantos pontos de bônus deseja receber? ");
                    int bonus = int.Parse(Console.ReadLine());

                    MetaDeListaDeTarefas meta = new MetaDeListaDeTarefas(
                        nome, descricao, pontos, total, bonus);

                    CriarMeta(meta);

                    Console.WriteLine("Meta de lista criada com sucesso!");
                }
            }
            else if (opcao == "4")
            {
                ExibirMetas();

                Console.Write("Digite o número da meta que deseja registrar: ");
                int numeroMeta = int.Parse(Console.ReadLine());

                RegistrarEvento(numeroMeta - 1);
            }
            else if (opcao == "5")
            {
                SalvarMetas("metas.txt");
            }
            else if (opcao == "6")
            {
                CarregarMetas("metas.txt");
            }
            else if (opcao == "7")
            {
                Console.WriteLine("Até logo! Continue cumprindo suas metas!");
            }
            
        }   
    }
}

using System;

class Program
{
    // Criatividade extra: adicionei níveis ao programa.
    // O nível muda conforme os pontos acumulados pelo usuário.
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();

        gerenciador.Iniciar();
    }
}
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Figura> figuras = new List<Figura>();

        figuras.Add(new Quadrado("Azul", 5));
        figuras.Add(new Retangulo("Verde", 8, 3));
        figuras.Add(new Circulo("Vermelho", 2));

        foreach (Figura figura in figuras)
        {
            Console.WriteLine(figura.ObterCor());
            Console.WriteLine(figura.ObterArea());
        }
    }
}
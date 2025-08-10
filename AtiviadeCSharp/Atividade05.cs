using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade05
{
    public static void main()
    {
        Console.WriteLine("Escreva em segundos: ");
        double segundosEntrada = double.Parse(Console.ReadLine());
        double valorMinutos = segundosEntrada / 60; 
        Console.WriteLine("Valor de segundos para minutos: " + valorMinutos + " minutos");

        if (segundosEntrada > 1)
        {
            Console.WriteLine("Você escreveu de uma forma que passou de 1 minuto!");
        }
        Console.ReadKey(); 
    }
}

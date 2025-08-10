using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade02
{
    public static void main()
    {
        Console.WriteLine("Me diga, qual o seu nome: ");
        string nome = Console.ReadLine();
        nome = nome.ToLower(); 

        if (nome == "andreia")
        {
            Console.WriteLine("Voce é uma professora!");
        }
        else
        {
            Console.WriteLine("Voce é uma pessoa!");
        }
        Console.ReadKey();
    }
}

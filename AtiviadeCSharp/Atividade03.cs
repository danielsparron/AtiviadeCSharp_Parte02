using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade03
{
    public static void main()
    {
        Console.WriteLine("Me diga o seu peso: ");
        double peso = double.Parse(Console.ReadLine());

        Console.WriteLine("Me diga a sua altura: ");
        double altura = double.Parse(Console.ReadLine());

        double imc = peso / (altura * altura);

        if (imc < 18.5)
        {
            Console.WriteLine("Você está abaixo do peso normal!");
        }
        Console.ReadKey();
    }
}

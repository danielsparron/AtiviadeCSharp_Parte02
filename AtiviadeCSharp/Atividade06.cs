using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade06
{
    public static void main()
    {
        Console.WriteLine("Você está fazendo compras, quanto ira pagar por tudo: ");
        double respostaCompra = double.Parse(Console.ReadLine());
        double desconto10 = respostaCompra * 0.10;
        double juntos = respostaCompra - desconto10;

        if (respostaCompra > 500)
        {
            Console.WriteLine("O valor final da sua compra foi de " + "R$" + juntos + " você recebeu um desconto de 10%");
        }
        else
        {
            Console.WriteLine("O valor final da sua compra foi de " + "R$" + respostaCompra);
        }


            Console.ReadKey(); 
    }
}

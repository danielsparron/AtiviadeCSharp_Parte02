using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade04
{
    public static void main()
    {
        // O método Parse() é usado para converter uma string em um tipo numérico
        // O método ReadLine() é usado para ler uma linha de texto digitada pelo usuário
        // O método Console.WriteLine() é usado para imprimir uma mensagem na tela
        Console.WriteLine("Digite o seu salário: ");
        double salario = double.Parse(Console.ReadLine());
        double aumento = salario * 0.37;
        double salarioLiquido = salario + aumento; 

        if (salario < 1500)
        {
            Console.WriteLine("Salario novo: " + salarioLiquido);
        }
        else
        {
            Console.WriteLine("Salário é maior que R$ 1500,00");
        }
        Console.ReadKey();
    }
}

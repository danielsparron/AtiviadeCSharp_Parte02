using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Atividade01
{
    public static void main()
    {
        // Tipos de Dados C#
        /*
            Int - Número inteiro, não pode ter um quebrado
            Double - Números que podem ser quebrados, ex: 2.5
            String - Guarda textos
            Bool - Armazena apenas 0 e 1 (Verdadeiro e Falso)
        */

        // IMPRIME UMA MENSAGEM NO CONSOLE
        // E DA UMA QUEBRA DE LINHA NO FINAL 
        Console.WriteLine("Por favor, digite sua idade: ");

        // Criando uma variável do tipo caracter (string)
        // o Console.ReadLine() é tipo o input, so que esse
        // so recebe a entrada, não pode colocar um texto 
        // na mesma função
        string enter = Console.ReadLine();

        // Convertendo de string para qualquer outro tipo de dado, que nesse caso é INT 
        int idade = int.Parse(enter);

        // SE a idade for maior ou igual a 16
        if (idade >= 16)
        {
            // Então uma mensagem é introduzida
            Console.WriteLine("Pode votar!");
        }
        // Caso a verificação anterior for falsa
        else
        {
            // Mostrará outra mensagem
            Console.WriteLine("Nao pode votar ainda...");
        }
        Console.ReadKey();
    }
}

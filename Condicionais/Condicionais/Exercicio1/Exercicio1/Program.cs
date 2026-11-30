using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Exercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {//inicio
            int num; 
            Console.WriteLine ("Verifique se o número é par ou ímpar");
            Console.WriteLine("======\n");
            Console.Write("Digite um número: ");
            num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine("O número é par.");
            }
            else
            {
                Console.WriteLine("O número é ímpar.");
            }
            Console.ReadKey();
        }//fim
    }
}

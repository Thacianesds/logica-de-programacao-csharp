using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercício2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2, num3;
            Console.WriteLine("Digite 3 numeros inteiros");
            num1 = int.Parse(Console.ReadLine());
            num2 = int.Parse(Console.ReadLine());
            num3 = int.Parse(Console.ReadLine());
            //Maior
            if (num1 > num2 && num1 > num3)
            {
                Console.WriteLine("O maior é:" + num1);
            }
            else if (num2 > num1 && num2 > num3)
            {
                Console.WriteLine("O maior é:" + num2);
            }
            else
            {
                Console.WriteLine("O maior é:" + num3);
            }
            //Menor
            if (num1 < num2 && num1 < num3)
            {
                Console.WriteLine("O menor é:" + num1);
            }
            else if (num2 < num1 && num2 < num3)
            {
                Console.WriteLine("O menor é:" + num2);
            }
            else
            {
                Console.WriteLine("O menor é:" + num3);
            }
            //IGUALDADE 
            if (num1 == num2 && num2 == num3)
            {
                Console.WriteLine("Todos os números são iguais!");
            }
            else if (num1 == num2)
            {
                Console.WriteLine("O num1 e o num2 são iguais!");
            }
            else if (num1 == num3)
            {
                Console.WriteLine("O num1 e o num3 são iguais!");
            }
            else if (num2 == num3)
            {
                Console.WriteLine("O num2 e o num3 são iguais!");
            }
            //FIM
        }
    }
}

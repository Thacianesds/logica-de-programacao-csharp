using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio10
{
    internal class Program
    {
        static void Main(string[] args)
        {//inicio
            int n1, n2;
            int resultado;
            char simbolo;
            Console.Write("Digite o primeiro número: ");
            n1=int.Parse(Console.ReadLine());   
            Console.Write("Digite o segundo número: ");
            n2=int.Parse(Console.ReadLine());
            Console.Write("Digite o símbolo da operação: ");
            simbolo=char.Parse(Console.ReadLine());
            switch (simbolo)
            {
                case '+':
                    resultado = n1 + n2;
                    Console.WriteLine("O resultado da soma é: " + resultado);
                    break;
                case '-':
                    resultado = n1 - n2;
                    Console.WriteLine("O resultado da subtração é: " + resultado);
                    break;
                case '*':
                    resultado = n1 * n2;
                    Console.WriteLine("O resultado da multiplicação é: " + resultado);
                    break;
                case '/':
                    resultado = n1 / n2;
                    if (n2 == 0)
                    {
                        Console.WriteLine("Erro: Divisão por zero não é permitida.");
                    }
                    else
                    {
                        Console.WriteLine("O resultado da divisão é: " + resultado);
                    }
                    break;
                default:
                    Console.WriteLine("Erro: Símbolo da operação inválido.");
                    break;
            }
        }//fim
    }
}

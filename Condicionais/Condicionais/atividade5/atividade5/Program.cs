using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividade5
{
    internal class Program
    {
        static void Main(string[] args)
        {//inicio 
            int op, num, fat;
            do
            {
                Console.Clear();
                Console.WriteLine("------ Menu -------");
                Console.WriteLine("<1> Mostrar uma Saudação!");
                Console.WriteLine("<2> Mostrar a data atual!");
                Console.WriteLine("<3> Mostrar a hora atual!");
                Console.WriteLine("<4> Fatorial de um número menor que 16!");
                Console.WriteLine("<5> Sair do Menu!");
                op = int.Parse(Console.ReadLine());
                switch (op)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Olá, seja bem-vindo(a)!");
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("A data atual é: " + DateTime.Now.ToString("dd/MM/yyyy"));
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("A hora atual é: " + DateTime.Now.ToString("HH:mm:ss"));
                        Console.ReadKey(); 
                        break;
                    case 4:
                        Console.Clear();    
                        Console.Write("Digite um número menor que 16 para calcular o fatorial:");
                        num = int.Parse(Console.ReadLine());
                        if (num < 16)
                        {
                            fat = 1;
                            for (int i = 1; i <= num; i++)
                            {
                                fat *= i;
                            }
                            Console.Write($"O fatorial de {num} é: {fat}");
                        }
                        else
                        {
                            Console.WriteLine("Número inválido! Deve ser menor que 16.");
                        }
                        Console.ReadKey();
                        break;
                    case 5:
                        Console.Clear();
                        Console.WriteLine("Saindo do menu...");
                        Console.ReadKey();
                        break;
                }
            } while (op != 5);
        }//fim
    }
}

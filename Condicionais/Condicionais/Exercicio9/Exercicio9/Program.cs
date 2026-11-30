using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio9
{
    internal class Program
    {
        static void Main(string[] args)
        {//inicio
            string usuario;
            int senha;
            do
            {
                Console.WriteLine("Login");
                Console.Write("\nDigite seu usuario: ");
                usuario = Console.ReadLine();
                Console.Write("Digite sua senha: ");
                senha = int.Parse(Console.ReadLine());
                if (usuario == "Pedrinho" && senha == 1234)
                {
                    Console.WriteLine("Login realizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Usuario ou senha incorretos!");
                }
            }while (usuario != "Pedrinho" || senha != 1234);
            Console.ReadKey();  
        }//fim
    }
}

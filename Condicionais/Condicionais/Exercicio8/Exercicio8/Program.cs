using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {//inicio 
            int nota;
            int soma = 0;
            int quantidade = 0;
            Console.Write("Digite a nota do aluno: ");
            nota=int.Parse(Console.ReadLine());
            while (nota > 0)
            {
                soma = soma + nota;
                quantidade = quantidade + 1;
                Console.Write("Digite outra nota do aluno: ");
                nota = int.Parse(Console.ReadLine());
            }
            int media = soma / quantidade;
            Console.WriteLine("A média das notas é: {0}", media);
            if (media >= 6)
            {
                Console.WriteLine("O aluno está aprovado.");
            }
            else
            {
                Console.WriteLine("O aluno está reprovado.");
            }
            Console.ReadKey();  
        }//fim
    }
}

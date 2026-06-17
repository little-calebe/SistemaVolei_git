using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
namespace cadastronatacao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Cadastro de competição de natação";
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(@"
███╗░░██╗░█████╗░████████╗░█████╗░░█████╗░░█████╗░░█████╗░
████╗░██║██╔══██╗╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗██╔══██╗
██╔██╗██║███████║░░░██║░░░███████║██║░░╚═╝███████║██║░░██║
██║╚████║██╔══██║░░░██║░░░██╔══██║██║░░██╗██╔══██║██║░░██║
██║░╚███║██║░░██║░░░██║░░░██║░░██║╚█████╔╝██║░░██║╚█████╔╝
╚═╝░░╚══╝╚═╝░░╚═╝░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░╚═╝░░╚═╝░╚════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\nEstilo de nado a ser utilizado:");
            Console.ForegroundColor = ConsoleColor.Blue;
            string est = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nDistância a ser percorrida: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string dist = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nTipo de competição(Solo ou dupla): ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string tipo = Console.ReadLine();
            Console.Clear();
            Console.BackgroundColor= ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(@"
██████╗░███████╗░██████╗░█████╗░██████╗░██╗░█████╗░░█████╗░░█████╗░
██╔══██╗██╔════╝██╔════╝██╔══██╗██╔══██╗██║██╔══██╗██╔══██╗██╔══██╗
██║░░██║█████╗░░╚█████╗░██║░░╚═╝██████╔╝██║██║░░╚═╝███████║██║░░██║
██║░░██║██╔══╝░░░╚═══██╗██║░░██╗██╔══██╗██║██║░░██╗██╔══██║██║░░██║
██████╔╝███████╗██████╔╝╚█████╔╝██║░░██║██║╚█████╔╝██║░░██║╚█████╔╝
╚═════╝░╚══════╝╚═════╝░░╚════╝░╚═╝░░╚═╝╚═╝░╚════╝░╚═╝░░╚═╝░╚════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n Quantidade de atletas disputando: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string atletas = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n Local da competição: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string local = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n Data da competição: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string data = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nHorário da competicão: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string horario = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nFIM DE CADASTRO");
            Thread.Sleep(2000);
        }
    }
}
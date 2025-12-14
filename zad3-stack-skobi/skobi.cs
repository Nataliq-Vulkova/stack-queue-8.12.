using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3_stack_skobi
{
    internal class skobi
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи математически израз: ");
            string izraz = Console.ReadLine();
            Stack<char> matIzraz = new Stack<char>();
            foreach (char ch in izraz)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    matIzraz.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (matIzraz.Count == 0)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("Грешка -> Има затваряща скоба без отваряща.");
                        Console.ResetColor();
                        return;
                    }
                    matIzraz.Pop();
                }
            }
            if (matIzraz.Count != 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Грешка -> Има отварящa скобa без затваряща.");
                Console.ResetColor();
                return;
            }
            if (matIzraz.Count == 0)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("Изразът е правилен. Броят на отварящите скоби е равен на броя на затварящите скоби. ");
                Console.ResetColor();
            }
        }
    }
}

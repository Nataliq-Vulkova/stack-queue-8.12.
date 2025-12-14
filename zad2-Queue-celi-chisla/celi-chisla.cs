using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2_Queue_celi_chisla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> numbers = new Queue<int>();
            numbers.Enqueue(1);
            numbers.Enqueue(2);
            numbers.Enqueue(3);
            Console.WriteLine("---Елементи в опашката---");
            while(numbers.Count > 0)
            {
                Console.Write($"{numbers.Dequeue()} ");
            }
        }
    }
}

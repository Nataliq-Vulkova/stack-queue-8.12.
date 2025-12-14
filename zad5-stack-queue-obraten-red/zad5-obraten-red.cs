using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad5_stack_queue_obraten_red
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> numbers = new Queue<int>();
            Console.Write("Колко числа ще въвеждаш: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Число №{i+1} -> ");
                int num = int.Parse(Console.ReadLine());
                numbers.Enqueue(num);
            }
            Stack<int> elementi = new Stack<int>();
            
            while (numbers.Count > 0)
            {
                
                elementi.Push(numbers.Dequeue());
            }
            while (elementi.Count > 0)
            {
                numbers.Enqueue(elementi.Pop());
            }
            Console.WriteLine("---Обратен ред---");
            foreach (int item in numbers)
            {
                Console.WriteLine(item); 
            }
                
        }
    }
}

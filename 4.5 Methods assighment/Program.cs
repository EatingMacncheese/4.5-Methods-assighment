using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4._5_Methods_assighment
{
    internal class Program
    {
        public static void cactus()
        {
            Console.WriteLine("    ,*-.");
            Console.WriteLine("    |  |");
            Console.WriteLine("    |  |");
            Console.WriteLine("| |_|  | ,.");
            Console.WriteLine("`---.  |_| |");
            Console.WriteLine("    |  .--`");
            Console.WriteLine("    |  |");
            Console.WriteLine("    |  |");
            Console.WriteLine("    |  |");
        } 

        public static void arrow()
        {
            Console.WriteLine(">>>>>>>_____________________\\`-._");
            Console.WriteLine(">>>>>>>                     //.-'");
        }
        public static void tv()
        {
            Console.WriteLine(" ___________");
            Console.WriteLine("|  .----.  o|");
            Console.WriteLine("| |      | o| ");
            Console.WriteLine("| |      | o|");
            Console.WriteLine("|__`----`___|");
            Console.WriteLine(" `         `");


        }
        static void Main(string[] args)
        {
            int response;
            
            while (true)
            { 
            Console.WriteLine("type a number from 1 to 3 for an image");
                Console.WriteLine("Type '0' to stop");
            Int32.TryParse(Console.ReadLine(), out response);
            if (response == 1) 
            {
                Console.Clear();
                cactus();
            }
            else if (response == 2)
            {
                Console.Clear();
                arrow();
            }
            else if (response == 3)
            {
                Console.Clear();
                tv();

            }
            else if (response == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Bye");
                    break;
                }
            else
                {
                    Console.Clear();
                    Console.WriteLine("Try again");
                }
            }
        }
    }
}

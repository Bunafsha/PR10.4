using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp27
{
    internal class Program1
    {
        static void Main()
        {
            Point p1 = new Point(3.5, 7.2);
            Point p2 = new Point(5);
            Point p3 = new Point();

            p1.Show();
            p2.Show();  
            p3.Show();

            Console.ReadLine();
        }
    }
}

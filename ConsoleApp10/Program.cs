using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (Class1 game = new Class1(800, 600))
            {
                game.Run(60.0, 60.0);
            }
        }
    }
}

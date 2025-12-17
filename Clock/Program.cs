using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Clock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.CursorVisible = false;
            do
            {
                DateTime currentTime = DateTime.Now;
                Console.SetCursorPosition(1, 1);
                Console.Write("Time:" + currentTime.ToLongTimeString());
                Thread.Sleep(1000);
            } while (!Console.KeyAvailable);
        }
    }
}

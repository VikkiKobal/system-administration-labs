using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinApi;

namespace console_test {
    internal class Program {
        static void Main(string[] args)
        {
            Console.WriteLine($"count = {args.Length}");
            foreach( string arg in args ) Console.WriteLine( arg );
            Console.ReadLine();
        } 
    } 
} 
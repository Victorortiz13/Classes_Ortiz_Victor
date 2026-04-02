using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Ortiz_Victor
{
    internal class Greetings
    {
        // Prints the user a greeting and saves it to the Greet method
        public void Greet() 
        {
            Console.WriteLine("Hello Pirate, welcome to the Grand Line");
        }
        // Prints the user a hello with their username and saves it to the Hody method
        public void Howdy(string user) 
        {
            Console.WriteLine($"{user}, thank you for for joining me onto this New World!");
        }
    }
}

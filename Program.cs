using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This line of code creates a new instance of the Greetings class and assigns it to a variable called greeting. This allows us to call the methods defined in the Greetings class using the greeting variable.
            Greetings greeting = new Greetings();
            // This line of code creates a new instance of the Greetings class and assigns it to a variable called greeting. This allows us to call the methods defined in the Greetings class using the greeting variable.
            greeting.Welcome();
            // This line of code prints a message to the console asking the user for their name.
            Console.WriteLine(" what is your name?");
            string userName = Console.ReadLine();
            //  This line of code calls the Hello method on the greeting object and passes in the userName variable as an argument. This will cause the Hello method to execute and print a personalized greeting to the console using the user's name.
            greeting.Hello(userName);
        }
    }
}

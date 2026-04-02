using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    internal class Greetings
    {

        // This class is used to create a greeting for the user. It has two methods, one to welcome the user and one to say hello to the user.
        public void Welcome()
        {
            Console.WriteLine("Hello TrVELr, welcome!");
        }
        // This method takes in a string parameter called name and uses it to say hello to the user.
        public void Hello(string name)
        {
            // This line of code uses string interpolation to insert the value of the name parameter into the string that is being printed to the console.
            Console.WriteLine($"Hello {name}, thank you for joining us today!");
        }



    }
}

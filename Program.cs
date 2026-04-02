namespace Classes_Ortiz_Victor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initiates the class called Greetings and conects this class to another
            Greetings g = new Greetings();
            // Uses the Greet method from the Greetings class
            g.Greet();
            // Asks the user for a name and records their input and saves it to a string variable named username
            Console.WriteLine("What yar be called?");
            string username = Console.ReadLine();
            // Uses the Howdy method from the Greetings class
            g.Howdy(username);
        }
    }
}

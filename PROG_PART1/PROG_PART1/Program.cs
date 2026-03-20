namespace PROG_PART1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayLogo(); // Call the method so it actually runs
        }
        public static void DisplayLogo()
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Cybersecurity Awareness Bot");
            // This will display the color and the title for the chatbot

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine(@"
            /^-----^\
            V  o o  V
             |  Y  |
              \ Q /
              / - \
             |    \
             |     \     )
             || (___\====
     
        ______________________
       |                      |
       |   >>> bark.py        |
       |   while hungry:      |
       |       eat()          |
       |   print(""woof"")      |
       |______________________|
             |          |
             |__________|
                /    \
               /______\
");


        }
    }
}

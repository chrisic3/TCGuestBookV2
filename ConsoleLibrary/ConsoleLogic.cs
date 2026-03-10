namespace ConsoleLibrary
{
    public static class ConsoleLogic
    {
        public static void WelcomeUser()
        {
            Console.WriteLine("Welcome to our Guest Book!");
            Console.WriteLine("-------------------------------------\n");
            //Console.ReadLine();
        }

        public static void GoodbyeUser()
        {
            //Console.WriteLine();
            Console.WriteLine("\nThank you for using our Guest Book.");
            Console.WriteLine("Goodbye");
        }
    }
}

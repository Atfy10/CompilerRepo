namespace Compiler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t(1) for parser\n\t(2) for scanner\n");
            var choice = Console.ReadLine()?.Trim();
            if (choice == "1")
            {
                Console.WriteLine("Welcome to the Compiler Parser!");
                Parser parser = new Parser();
                parser.Run();
            }
            else if (choice == "3")
            {
                Console.WriteLine("Welcome to the Compiler Parser!");
                ParserCheck parserCheck = new ParserCheck();
                parserCheck.Run();
            }
            else if (choice == "2")
            {
                Console.WriteLine("Welcome to the Compiler Scanner!");
                Console.WriteLine("Enter code:");
                string input = Console.ReadLine();

                Scanner scanner = new Scanner(input);
                var tokens = scanner.GetTokens();

                Console.WriteLine("Tokens:");
                foreach (var token in tokens)
                {
                    Console.WriteLine(token);
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }
        }
    }
}
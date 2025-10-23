using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compiler
{
    using System;
    using System.Collections.Generic;

    class Parser
    {
        private Dictionary<string, List<string>> rules = new Dictionary<string, List<string>>();
        private List<char> inputString = new List<char>();
        private bool success = false;

        public Parser()
        {
            rules["S"] = new List<string> { "aB", "b" };
            rules["B"] = new List<string> { "c", "d" };
        }

        private bool ParseString(List<char> stack, int index)
        {
            if (stack.Count == 0)
                return index == inputString.Count;

            char top = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);

            Console.WriteLine($"Stack: {string.Join("", stack)}");
            Console.WriteLine($"Remaining input: {string.Join("", inputString.GetRange(index, inputString.Count - index))}");

            if (char.IsLower(top))
            {
                if (index < inputString.Count && top == inputString[index])
                {
                    Console.WriteLine($"Matched terminal: '{top}'");
                    return ParseString(new List<char>(stack), index + 1);
                }
                return false;
            }
            else if (rules.ContainsKey(top.ToString()))
            {
                foreach (var production in rules[top.ToString()])
                {
                    Console.WriteLine($"Expanding '{top}' -> {production}");
                    List<char> newStack = new List<char>(stack);

                    for (int i = production.Length - 1; i >= 0; i--)
                        newStack.Add(production[i]);

                    if (ParseString(newStack, index))
                        return true;
                }
                return false;
            }

            return false;
        }

        public void Run()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("👉 Fixed Grammar 👈");

            foreach (var kvp in rules)
            {
                Console.WriteLine($"{kvp.Key} -> {string.Join(" | ", kvp.Value)}");
            }
            Console.WriteLine("============================================");

            while (true)
            {
                Console.Write("Enter a string to test (or 'exit' to quit): ");
                string input = Console.ReadLine().Trim();

                if (input.ToLower() == "exit") break;

                inputString = new List<char>(input);
                Console.WriteLine("Input String: " + string.Join("", inputString));

                success = ParseString(new List<char> { 'S' }, 0);

                if (success)
                    Console.WriteLine("✅ The string is accepted by the grammar.\n");
                else
                    Console.WriteLine("❌ The string is not accepted by the grammar.\n");
            }
        }
    }
}

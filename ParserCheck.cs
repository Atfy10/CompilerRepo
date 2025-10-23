using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compiler
{
    using System;
    using System.Collections.Generic;

    class ParserCheck
    {
        private Dictionary<string, List<string>> rules = new Dictionary<string, List<string>>();
        private List<char> inputString = new List<char>();
        private bool success = false;

        public void InputGrammar()
        {
            rules.Clear();
            Console.WriteLine("\n👉 Grammars 👈");

            foreach (var nonTerminal in new[] { "S", "B" })
            {
                Console.Write($"Enter rule number 1 for non-terminal '{nonTerminal}': ");
                string rule1 = Console.ReadLine().Trim();

                Console.Write($"Enter rule number 2 for non-terminal '{nonTerminal}': ");
                string rule2 = Console.ReadLine().Trim();

                rules[nonTerminal] = new List<string> { rule1, rule2 };
            }

            Console.WriteLine("\nGrammar stored successfully!\n");
            CheckGrammarSimple();
        }

        private HashSet<string> CheckNullable()
        {
            HashSet<string> nullable = new HashSet<string>();
            foreach (var kvp in rules)
            {
                foreach (var production in kvp.Value)
                {
                    if (production == "ε")
                        nullable.Add(kvp.Key);
                }
            }
            return nullable;
        }

        private bool CheckTerminalFirst()
        {
            foreach (var kvp in rules)
            {
                foreach (var production in kvp.Value)
                {
                    if (!char.IsLower(production[0]))
                    {
                        Console.WriteLine($"Production '{kvp.Key} -> {production}' doesn't start with a terminal.");
                        return false;
                    }
                }
            }
            return true;
        }

        private bool CheckDisjoint()
        {
            foreach (var kvp in rules)
            {
                HashSet<char> seen = new HashSet<char>();
                foreach (var production in kvp.Value)
                {
                    if (production.Length > 0)
                    {
                        char first = production[0];
                        if (seen.Contains(first))
                        {
                            Console.WriteLine($"Disjoint violation: Two rules for '{kvp.Key}' start with '{first}'");
                            return false;
                        }
                        seen.Add(first);
                    }
                }
            }
            return true;
        }

        private bool IsSimpleGrammar()
        {
            var nullable = CheckNullable();
            if (nullable.Count > 0)
            {
                Console.WriteLine("The grammar is not simple (contains nullable rules).");
                return false;
            }

            if (!CheckTerminalFirst())
            {
                Console.WriteLine("The grammar is not simple (does not follow 'A -> a alpha').");
                return false;
            }

            if (!CheckDisjoint())
            {
                Console.WriteLine("The grammar is not simple (contains disjoint violations).");
                return false;
            }

            Console.WriteLine("The grammar is simple.");
            return true;
        }

        private void CheckGrammarSimple()
        {
            if (!IsSimpleGrammar())
                Console.WriteLine("The grammar is not simple.");
            else
                Console.WriteLine("The grammar is simple.");
        }

        private bool ParseString(List<char> stack, int index)
        {
            if (stack.Count == 0)
                return index == inputString.Count;

            char top = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);

            Console.WriteLine($"Stack after checking: {string.Join("", stack)}");
            Console.WriteLine($"Rest of string: {string.Join("", inputString.GetRange(index, inputString.Count - index))}");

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
                    {
                        newStack.Add(production[i]);
                    }

                    if (ParseString(newStack, index))
                        return true;
                }
                return false;
            }

            return false;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("1-Another Grammar.");
                Console.WriteLine("2-Another String.");
                Console.WriteLine("3-Exit");

                string choice = Console.ReadLine().Trim();
                if (choice == "1")
                {
                    InputGrammar();
                }
                else if (choice == "2")
                {
                    if (rules.Count == 0)
                    {
                        Console.WriteLine("Please input the grammar first!");
                        continue;
                    }

                    Console.Write("Enter the string to check: ");
                    inputString = new List<char>(Console.ReadLine().Trim());

                    Console.WriteLine("Input String: " + string.Join("", inputString));

                    success = ParseString(new List<char> { 'S' }, 0);

                    if (success)
                        Console.WriteLine("The string is accepted by the grammar.");
                    else
                        Console.WriteLine("The string is not accepted by the grammar.");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Exiting the program. Goodbye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice! Try again.");
                }
            }
        }
    }
}

using System;

class Program
{
    static void Username()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("rookie@nexus:~$ ");
        Console.ResetColor();
    }
    static void Main()
    {
        Console.WriteLine("======================");
        Console.WriteLine("      NEXUS OS");
        Console.WriteLine("======================");

        Console.WriteLine("Víjet v NEXUS OS!");
        Console.WriteLine("Napiš 'help' pro zobrazení příkazů.");
        
        bool running = true;
        while (running)
        {
            Username();
            string input = Console.ReadLine();

            if (input == "exit")
            {
                running = false;
            }
            else if (input == "help")
            {
                Console.WriteLine("Dostupné příkazy:");
                Console.WriteLine("help - Zobrazí seznam dostupných příkazů.");
                Console.WriteLine("exit - Ukončí program.");
            }
            else
            {
                Console.WriteLine($"Neznámý příkaz: {input}");
            }
        }
    }
    
}



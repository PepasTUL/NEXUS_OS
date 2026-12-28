using System;
using System.Collections.Generic;

class Program
{
    static List<string> folders = new List<string>()
    {
        "/home",
        "/home/rookie",
        "/home/rookie/Downloads",
        "/home/rookie/Documents",
        "/home/rookie/Desktop"
    };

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
            string[] parts = input.Split(' ');
            string lowerCommand = parts[0].ToLower();

            switch (lowerCommand)
            {
                case "help":
                    Console.WriteLine("Dostupné příkazy:");
                    Console.WriteLine("help - Zobrazí seznam dostupných příkazů.");
                    Console.WriteLine("exit - Ukončí program.");
                    Console.WriteLine("pwd - Zobrazí aktuální pracovní adresář.");
                    break;

                case "exit":
                    running = false;
                    break;

                case "pwd":
                    Console.WriteLine("/home/rookie");
                    break;
                
                case "cd":
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Chyba: Zadejte cestu k adresáři.");
                    }
                    else
                    {
                        string path = parts[1];
                        if (folders.Contains(path))
                        {
                            Console.WriteLine($"Přepnuto do adresáře: {path}");
                        }
                        else
                        {
                            Console.WriteLine($"Chyba: Adresář '{path}' neexistuje.");
                        }
                    }
                    break;
                    
                case "ls":
                    Console.WriteLine("Obsah aktuálního adresáře:");
                    Console.WriteLine("Downloads");
                    Console.WriteLine("Documents");
                    Console.WriteLine("Desktop");
                    break;

                default:
                    Console.WriteLine($"Neznámý příkaz: {input}");
                    break;
            }
           
        }
    }
    
}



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

    static string currentDirectory = "/home/rookie";

    static void Directories()
    {
        Console.WriteLine("Adresáře:");

        foreach (string folder in folders)
        {
            if (folder.StartsWith(currentDirectory + "/"))
            {
                string name = folder.Substring(currentDirectory.Length + 1);

                if (!name.Contains("/"))
                {
                    Console.WriteLine(name);
                }
            }
        }
        Console.WriteLine("Soubory:");

        foreach (VirtualFile file in files)
        {
            if (file.Path == currentDirectory)
            {
                Console.WriteLine(file.Name);
            }
        }  
    }

    static void ChangeDirectory(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Please enter a directory.");
            return;
        }

        string newPath;

        if (parts[1] == "..")
        {
            newPath = "/home/rookie";
        }
        else
        {
            newPath = currentDirectory + "/" + parts[1];
        }

        if (folders.Contains(newPath))
        {
            currentDirectory = newPath;
        }
        else
        {
            Console.WriteLine("Directory not found.");
        }
    }

    class VirtualFile
    {
        public string Name;
        public string Path;
        public string Content;

        public VirtualFile(string name, string path, string content)
        {
            Name = name;
            Path = path;
            Content = content;
        }
    }

    static List<VirtualFile> files = new List<VirtualFile>()
    {
        new VirtualFile(
            "readme.txt",
            "/home/rookie",
            "Welcome to NEXUS OS."
        ),

        new VirtualFile(
            "message.txt",
            "/home/rookie/Downloads",
            "Find old_data.txt and move it to Documents."
        ),

        new VirtualFile(
            "old_data.txt",
            "/home/rookie/Downloads",
            "PROJECT DATA: NEXUS-01"
        ),

        new VirtualFile(
            "notes.txt",
            "/home/rookie/Documents",
            "My first notes."
        )
    };

    static void ReadFile(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Please enter a file name.");
            return;
        }

        foreach (VirtualFile file in files)
        {
            if (file.Name == parts[1] && file.Path == currentDirectory)
            {
                Console.WriteLine(file.Content);
                return;
            }
        }

        Console.WriteLine("File not found.");
    }

    static void CreateDirectory(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Please enter a directory name.");
            return;
        }

        string newPath = currentDirectory + "/" + parts[1];

        if (folders.Contains(newPath))
        {
            Console.WriteLine("Directory already exists.");
            return;
        }

        folders.Add(newPath);

        Console.WriteLine("Directory created.");
        CheckMission();
    }

    static void MoveFile(string[] parts)
    {
        if (parts.Length < 3)
        {
            Console.WriteLine("Pro použití příkazu move zadejte název souboru a cílový adresář.");
            return;
        }

        foreach (VirtualFile file in files)
        {
            if (file.Name == parts[1] && file.Path == currentDirectory)
            {
                string destination = parts[2];

                if (folders.Contains(destination))
                {
                    file.Path = destination;
                    Console.WriteLine("Soubor přesunut.");
                    CheckMission();
                    return;
                }
            }
        }
        Console.WriteLine("Soubor nebo adresář nebyli nalezeny.");
    }

    static void DeleteFile(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Please enter a file name.");
            return;
        }

        foreach (VirtualFile file in files)
        {
            if (file.Name == parts[1] && file.Path == currentDirectory)
            {
                files.Remove(file);
                Console.WriteLine("File deleted.");
                return;
            }
        }

        Console.WriteLine("File not found.");
    }

    static void AddXP(int amount)
    {
        playerXP = playerXP + amount;

        Console.WriteLine("Získal jsi: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(amount);
        Console.ResetColor();
        Console.WriteLine(" XP!");


        Console.WriteLine("Celkem: ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(playerXP);
        Console.ResetColor();
        Console.WriteLine(" XP.");
        Console.WriteLine();

        if (playerXP >= 100)
        {
            playerLevel++;
            playerXP = playerXP - 100;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Gratulujeme! Dosáhl jsi nové úrovně: " + playerLevel);
            Console.ResetColor();
        }
    }



    static string playerName = "Rookie";
    static int playerLevel = 1;
    static int playerXP = 0;

    static string currentMission = "Najdi soubor 'old_data.txt' a přesuň ho do /home/rookie/Documents.";
    static bool missionCompleted = false;
    static int currentMissionIndex = 0;

    
    static string[] missions =
    {
        "Najdi soubor 'old_data.txt' a přesuň ho do /home/rookie/Documents.",
        "Vytvoř složku Backup v /home/rookie/Documents.",
        "Přesuň notes.txt do vytvořené složky Backup."
    };


    static void Mission()
    {
        Console.WriteLine("AKTUÁLNÍ MISE: ");

        if (missionCompleted)
        {
            Console.WriteLine("Mise dokončena!");
        }
        else
        {
            Console.WriteLine(currentMission);
        }
    }
    

    static void CheckMission()
        {
            bool completed = false;

            // Mise 1
            if (currentMissionIndex == 0)
            {
                foreach (VirtualFile file in files)
                {
                    if (file.Name == "old_data.txt" && file.Path == "/home/rookie/Documents")
                    {
                        completed = true;
                        break;
                    }
                }
            }

            // Mise 2
            else if (currentMissionIndex == 1)
            {
                if (folders.Contains("/home/rookie/Documents/Backup"))
                {
                    completed = true;
                }
            }

            // Mise 3
            else if (currentMissionIndex == 2)
            {
                foreach (VirtualFile file in files)
                {
                    if (file.Name == "notes.txt" && file.Path == "/home/rookie/Documents/Backup")
                    {
                        completed = true;
                        break;
                    }
                }
            }

            // Mise kompltní
            if (completed)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Mise dokončena!");
                Console.ResetColor();

                currentMissionIndex++;

                AddXP(100);

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Na další misi se můžeš podívat příkazem 'mission'.");
                Console.ResetColor();
                Console.WriteLine();
            }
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
                    Console.WriteLine("cd <adresář> - Změní aktuální pracovní adresář.");
                    Console.WriteLine("ls - Zobrazí seznam souborů a adresářů v aktuálním pracovním adresáři.");
                    Console.WriteLine("cat <soubor> - Zobrazí obsah souboru.");
                    Console.WriteLine("mkdir <adresář> - Vytvoří nový adresář.");
                    Console.WriteLine("mv <soubor> <cílový_adresář> - Přesune soubor do cílového adresáře.");  
                    break;

                case "exit":
                    running = false;
                    break;

                case "pwd":
                    Console.WriteLine($"Aktuální pracovní adresář: {currentDirectory}");
                    break;
                
                case "cd":
                    ChangeDirectory(parts);
                    break;

                case "ls":
                    Directories();
                    break;

                case "cat":
                    ReadFile(parts);
                    break;

                case "mkdir":
                    CreateDirectory(parts);
                    break;
                
                case "mv":
                    MoveFile(parts);
                    break;
                case "rm":
                    DeleteFile(parts);
                    break;

                case "profile":
                    Console.WriteLine($"Jméno hráče: {playerName}");
                    Console.WriteLine($"Úroveň hráče: {playerLevel}");
                    Console.WriteLine($"XP hráče: {playerXP}");
                    break;

                case "testxp":
                    AddXP(10);
                    break;

                case "mission":
                    Mission();
                    break;

                default:
                    Console.WriteLine($"Neznámý příkaz: {input}");
                    break;
            }
           
        }
    }
    
}



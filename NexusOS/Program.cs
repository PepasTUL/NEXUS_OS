using System;
using System.Collections.Generic;

// Hlavní třída programu. Obsahuje data virtuálního systému i metody,
// které zajišťují komunikaci s uživatelem a plnění herních úkolů.
// NEXUS OS – jednoduchá simulace terminálu vytvořená jako konzolová aplikace v C#.
// Příkazy pracují s virtuálními složkami a soubory uloženými v seznamech programu.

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

    // Vypíše barevnou výzvu terminálu, za kterou uživatel zadává příkazy.
    static void Username()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("rookie@nexus:~$ ");
        Console.ResetColor();
    }

    static string currentDirectory = "/home/rookie";

    // Vypíše podsložky a soubory nacházející se v aktuálním adresáři.
    static void Directories()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Adresáře:");
        Console.ResetColor();

        foreach (string folder in folders)
        {
            if (folder.StartsWith(currentDirectory + "/"))
            {
                string name = folder.Substring(currentDirectory.Length + 1);

                if (!name.Contains("/"))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(name);
                    Console.ResetColor();
                }
            }
        }
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Soubory:");
        Console.ResetColor();

        foreach (VirtualFile file in files)
        {
            if (file.Path == currentDirectory)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(file.Name);
                Console.ResetColor();
            }
        }  
    }

    // Zpracuje příkaz cd a pokusí se změnit aktuální pracovní adresář.
    // Pole parts obsahuje jednotlivé části příkazu zadaného uživatelem.
    static void ChangeDirectory(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Prosím vložte jméno adresáře.");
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
            Console.WriteLine("Adresář nebyl nalezen.");
        }
    }

    // Reprezentuje jeden virtuální soubor v prostředí NEXUS OS.
    class VirtualFile
    {
        // Název souboru, například readme.txt.
        public string Name;
        // Cesta ke složce, ve které je soubor uložen.
        public string Path;
        // Textový obsah souboru.
        public string Content;

        // Konstruktor nastaví název, umístění a obsah nového virtuálního souboru.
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
            "Vítej v NEXUS OS."
        ),

        new VirtualFile(
            "message.txt",
            "/home/rookie/Downloads",
            "Najdi old_data.txt a přesuň je do Documents."
        ),

        new VirtualFile(
            "old_data.txt",
            "/home/rookie/Downloads",
            "PROJECT DATA: NEXUS-01"
        ),

        new VirtualFile(
            "notes.txt",
            "/home/rookie/Documents",
            "Ahoj světe!"
        )
    };

    // Vyhledá soubor podle názvu v aktuálním adresáři a vypíše jeho obsah.
    static void ReadFile(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Prosím vlož název souboru.");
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

        Console.WriteLine("Soubor nenalezen.");
    }

    // Vytvoří novou virtuální složku v aktuálním adresáři.
    static void CreateDirectory(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Prosím vložte název adresáře.");
            return;
        }

        string newPath = currentDirectory + "/" + parts[1];

        if (folders.Contains(newPath))
        {
            Console.WriteLine("Adresář již existuje.");
            return;
        }

        folders.Add(newPath);

        Console.WriteLine("Adresář vytvořen!");
        CheckMission();
    }

    // Přesune virtuální soubor do zadaného cílového adresáře.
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

    // Odstraní virtuální soubor z interního seznamu souborů.
    static void DeleteFile(string[] parts)
    {
        if (parts.Length < 2)
        {
            Console.WriteLine("Prosím vložte název souboru.");
            return;
        }

        foreach (VirtualFile file in files)
        {
            if (file.Name == parts[1] && file.Path == currentDirectory)
            {
                files.Remove(file);
                Console.WriteLine("Soubor odstraněn.");
                return;
            }
        }

        Console.WriteLine("Soubor nenalezen.");
    }

    // Přičte hráči zkušenostní body a při dosažení hranice zvýší jeho úroveň.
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

    // Uchovává informaci, zda hráč dokončil všechny mise.
    static bool missionCompleted = false;
    // Určuje pořadí aktuální mise v poli missions.
    static int currentMissionIndex = 0;

    
    // Pole obsahuje texty jednotlivých misí v pořadí, v jakém mají následovat.
    static string[] missions =
    {
        "Najdi soubor 'old_data.txt' a přesuň ho do /home/rookie/Documents.",
        "Vytvoř složku Backup v /home/rookie/Documents.",
        "Přesuň notes.txt do vytvořené složky Backup."
    };


    // Zobrazí hráči aktuální misi podle jejího pořadí v poli.
    static void Mission()
    {
        Console.WriteLine("AKTUÁLNÍ MISE: ");
        // Pokud jsou všechny mise dokončené, zobrazí závěrečnou zprávu.
        if (missionCompleted)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Všechny mise byly dokončeny! Gratulujeme!");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine(missions[currentMissionIndex]);
        }
    }
    

    // Kontroluje, zda hráč splnil podmínky právě aktivní mise.
    static void CheckMission()
        {
            if (missionCompleted)
            {
                return;
            }

            bool completed = false;

            // První mise je splněna, pokud je old_data.txt v adresáři Documents.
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

            // Druhá mise je splněna, pokud existuje složka Backup v Documents.
            // Mise 2
            else if (currentMissionIndex == 1)
            {
                if (folders.Contains("/home/rookie/Documents/Backup"))
                {
                    completed = true;
                }
            }

            // Třetí mise je splněna, pokud je notes.txt přesunut do složky Backup.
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

            // Po splnění podmínky se posune index na další misi a hráč získá zkušenostní body.
            // Mise kompltní
            if (completed)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Mise dokončena!");
                Console.ResetColor();

                // Posune program na další misi.
                currentMissionIndex++;

                // Pokud už neexistuje další mise, označíme všechny mise jako dokončené.
                if (currentMissionIndex >= missions.Length)
                {
                    missionCompleted = true;
                }

                AddXP(100);

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Na další misi se můžeš podívat příkazem 'mission'.");
                Console.ResetColor();
                Console.WriteLine();
            }
        }

            

    // Vstupní bod programu. Zobrazuje úvodní obrazovku a spouští hlavní smyčku.
    static void Main()
    {
        Console.WriteLine("======================");
        Console.WriteLine("      NEXUS OS");
        Console.WriteLine("======================");

        Console.WriteLine("Víjet v NEXUS OS!");
        Console.WriteLine("Napiš 'help' pro zobrazení příkazů.");
        
        // Proměnná určuje, zda má terminál pokračovat v přijímání příkazů.
        bool running = true;
        // Hlavní cyklus umožňuje zadávat příkazy opakovaně, dokud uživatel nezvolí exit.
        while (running)
        {
            Username();

            // Načte celý příkaz zadaný uživatelem.
            string input = Console.ReadLine();

            // Ověří, zda se podařilo načíst vstup.
            if (input == null)
            {
                break;
            }

            // Odstraní mezery na začátku a konci vstupu.
            input = input.Trim();

            // Pokud uživatel nic nezadal, vrátí se na začátek cyklu.
            if (input == "")
            {
                continue;
            }

            // Rozdělí příkaz podle mezer. První část je název příkazu,
            // další části představují jeho případné argumenty.
            string[] parts = input.Split(' ');

            // Převede název příkazu na malá písmena, aby nezáleželo na velikosti písmen.
            string lowerCommand = parts[0].ToLower();

            // Podle zadaného příkazu se vybere odpovídající část programu.
            switch (lowerCommand)
            {
                // Vypíše přehled příkazů, které může uživatel použít.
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
                    Console.WriteLine("rm <soubor> - Odstraní soubor.");
                    Console.WriteLine("profile - Zobrazí informace o hráčově profilu.");
                    Console.WriteLine("mission - Zobrazí aktuální misi.");
                    Console.WriteLine("testxp <počet XP> - Přidá hráči zadaný počet zkušenostních bodů (1-100).");
                    break;

                // Ukončí hlavní cyklus a tím i běh programu.
                case "exit":
                    running = false;
                    break;

                // Vypíše úplnou cestu k aktuálnímu adresáři.
                case "pwd":
                    Console.WriteLine($"Aktuální pracovní adresář: {currentDirectory}");
                    break;
                
                // Zavolá metodu pro změnu aktuálního adresáře.
                case "cd":
                    ChangeDirectory(parts);
                    break;

                // Zobrazí obsah aktuálního adresáře.
                case "ls":
                    Directories();
                    break;

                // Zobrazí obsah zadaného souboru.
                case "cat":
                    ReadFile(parts);
                    break;

                // Vytvoří novou složku.
                case "mkdir":
                    CreateDirectory(parts);
                    break;
                
                // Přesune zadaný soubor do cílové složky.
                case "mv":
                    MoveFile(parts);
                    break;
                // Odstraní zadaný soubor.
                case "rm":
                    DeleteFile(parts);
                    break;

                // Vypíše informace o hráčově profilu.
                case "profile":
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"Jméno hráče: {playerName}");
                    Console.WriteLine($"Úroveň hráče: {playerLevel}");
                    Console.WriteLine($"XP hráče: {playerXP}");
                    Console.ResetColor();
                    break;

                // Testovací příkaz, který přidá 10 XP.
                case "testxp":
                // Ověří, zda uživatel zadal také číselnou hodnotu.
                if (parts.Length < 2)
                {
                    Console.WriteLine("Použití: testxp <počet XP>");
                    break;
                }

                int amount;

                // Pokusí se převést zadaný text na celé číslo.
                if (int.TryParse(parts[1], out amount))
                {
                    // Povolený rozsah je 1 až 100 XP.
                    if (amount >= 1 && amount <= 100)
                    {
                        AddXP(amount);
                    }
                    else
                    {
                        Console.WriteLine("Počet XP musí být v rozsahu 1 až 100.");
                    }
                }
                else
                {
                    Console.WriteLine("Zadej platné celé číslo.");
                }

                break;


                // Zobrazí aktuální misi.
                case "mission":
                    Mission();
                    break;

                // Pokud příkaz neodpovídá žádné možnosti, vypíše chybovou zprávu.
                default:
                    Console.WriteLine($"Neznámý příkaz: {input}");
                    break;
            }
           
        }
    }
    
}



using System;
using System.Collections.Generic;
using System.Text;

namespace HP
{
    public class Magibutikk
    {
        public void Shop(Character character)
        {
            bool shopping = true;
            while (shopping)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("--- Velkommen til Magibutikken! ---");
                Console.ResetColor();
                Console.WriteLine("-- Hva vil du kjøpe? --");
                Console.WriteLine("Velg 1 for å kjøp dyr (Toad, Owl, Cat, Rat)");
                Console.WriteLine("Velg 2 for å kjøp tryllestav (Black Wand, Elder Wand, Olli-Wand, Unicorn Ash Wand, Pheonix Wand, Troll Wand)");
                Console.WriteLine("Velg 3 Gå ut av butikken... ");
                Console.Write("Velg ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Velg et dyr:");
                    string pet = Console.ReadLine();
                    character.Inventory.Add(pet);
                    Console.WriteLine($"Du har kjøpt {pet}");
                }
                else if (choice == "2")
                {
                    Console.Write("Velg en tryllestav:");
                    string wand = Console.ReadLine();
                    character.Inventory.Add(wand);
                    Console.WriteLine($"Du har kjøpt {wand}");
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Du forlater butikken...");
                    shopping = false;
                }
                else
                {
                    Console.WriteLine("Ugyldig valg. Vennligst prøv igjen.");
                }
            }
        }
    }
}

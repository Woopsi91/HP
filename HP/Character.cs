using System;
using System.Collections.Generic;
using System.Text;

namespace HP
{
    public class Character
    {
        public string Name { get; set; }
        public string House { get; set; }
        public int Age { get; set; }
        public string Role { get; set; }
        public List<string> Inventory { get; private set; }

        public Character(string name, string house, int age, string role)
        {
            Name = name;
            House = house;
            Age = age;
            Role = role;
            Inventory = new List<string>();
        }

        public void CharacterInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"House: {House}");
            Console.WriteLine($"Info: {Role}");

            Console.WriteLine("Items");
            if (Inventory.Count == 0)
            {
                Console.WriteLine("-  No items\n");
            }
            else
            {
                foreach (var item in Inventory)
                {
                    Console.WriteLine("- " + item);
                }
            }
        }

        public void CastSpell(string spell)
        {
            switch (spell.ToLower())
            {
                case "vingardium leviosa":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("En fjær flyr opp i luften");
                    Console.WriteLine("      *      ");
                    Console.WriteLine("      *      ");
                    Console.WriteLine("      *      ");
                    Console.WriteLine("      *      ");
                    Console.WriteLine("      *      ");
                    Console.WriteLine("     ---     ");
                    Console.WriteLine("   Fjær i lufta!");
                    Console.ResetColor();
                    Console.WriteLine("Bra jobbet!");
                    break;
                case "hokus pokus":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Fyverkeri over hele himmelen");
                    Console.WriteLine("      *     *     *");
                    Console.WriteLine("   *  o  *  o  *  o  *");
                    Console.WriteLine(" *  o  ★  o  ★  o  ★  o  *");
                    Console.WriteLine("   *  o  *  o  *  o  *");
                    Console.WriteLine("      *     *     *");
                    Console.ResetColor();
                    Console.WriteLine("Bra jobbet!");

                    break;
                default:
                    Console.WriteLine("Feil trylleformen!");
                    break;
            }
        }
    }
}

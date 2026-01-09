

namespace HP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var snape = new Character(
                name: "Severus Snape",
                house: "Slytherin",
                age: 38,
                role: "Professor i Eliksirer"
            );
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("--- Karaterinformasjon ---");
            Console.ResetColor();
            snape.CharacterInfo();

            var shop = new Magibutikk();
            shop.Shop(snape);

            Console.ForegroundColor= ConsoleColor.Magenta;
            Console.WriteLine("\n --- Oppdater karakter ---");
            Console.ResetColor();
            snape.CharacterInfo();

            Console.Write("\nFør du får forlate butikken må du vise at du er en ekte Trollmann/Heks. \nSkriv en trylleformel: (Hokus Pokus eller vingardium leviosa)");
            string spell = Console.ReadLine();

            snape.CastSpell(spell);
        }
    }
}
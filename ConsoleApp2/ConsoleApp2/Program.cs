using System;
using System.Collections.Generic;

namespace NavigacniSystem
{
    /// <summary>
    /// Abstraktní komponenta - společný interface pro všechny položky menu
    /// </summary>
    public abstract class PolozkaMenu
    {
        public string Nazev { get; protected set; }

        protected PolozkaMenu(string nazev)
        {
            Nazev = nazev;
        }

        /// <summary>
        /// Zobrazí položku menu s daným odsazením
        /// </summary>
        public abstract void Zobraz(int uroven = 0);

        /// <summary>
        /// Pomocná metoda pro vytvoření odsazení
        /// </summary>
        protected string GetOdsazeni(int uroven)
        {
            return new string(' ', uroven * 4);
        }
    }

    /// <summary>
    /// List (Leaf) - koncová položka menu, která provede akci
    /// </summary>
    public class AkcniPolozka : PolozkaMenu
    {
        private readonly Action _akce;

        public AkcniPolozka(string nazev, Action akce) : base(nazev)
        {
            _akce = akce;
        }

        public override void Zobraz(int uroven = 0)
        {
            Console.WriteLine($"{GetOdsazeni(uroven)}> {Nazev}");
        }

        public void Spustit()
        {
            _akce?.Invoke();
        }
    }

    /// <summary>
    /// Composite - podmenu, které může obsahovat další položky (akční i podmenu)
    /// </summary>
    public class Podmenu : PolozkaMenu
    {
        private readonly List<PolozkaMenu> _polozky = new List<PolozkaMenu>();

        public Podmenu(string nazev) : base(nazev)
        {
        }

        public void Pridat(PolozkaMenu polozka)
        {
            _polozky.Add(polozka);
        }

        public void Odebrat(PolozkaMenu polozka)
        {
            _polozky.Remove(polozka);
        }

        public override void Zobraz(int uroven = 0)
        {
            // Zobrazí sebe
            Console.WriteLine($"{GetOdsazeni(uroven)}[{Nazev}]");

            // Rekurzivně zobrazí všechny podřízené položky
            foreach (var polozka in _polozky)
            {
                polozka.Zobraz(uroven + 1);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Vytvoření struktury menu pomocí Composite patternu

            // Hlavní menu (root)
            var hlavniMenu = new Podmenu("Hlavní menu");

            // Podmenu Soubor
            var menuSoubor = new Podmenu("Soubor");
            menuSoubor.Pridat(new AkcniPolozka("Nový", () => Console.WriteLine("Vytvářím nový soubor...")));
            menuSoubor.Pridat(new AkcniPolozka("Otevřít", () => Console.WriteLine("Otevírám soubor...")));
            menuSoubor.Pridat(new AkcniPolozka("Uložit", () => Console.WriteLine("Ukládám soubor...")));

            // Vnořené podmenu pro export
            var menuExport = new Podmenu("Export");
            menuExport.Pridat(new AkcniPolozka("Export do PDF", () => Console.WriteLine("Exportuji do PDF...")));
            menuExport.Pridat(new AkcniPolozka("Export do DOCX", () => Console.WriteLine("Exportuji do DOCX...")));
            menuExport.Pridat(new AkcniPolozka("Export do TXT", () => Console.WriteLine("Exportuji do TXT...")));
            menuSoubor.Pridat(menuExport);

            // Podmenu Nastavení
            var menuNastaveni = new Podmenu("Nastavení");
            menuNastaveni.Pridat(new AkcniPolozka("Jazyk", () => Console.WriteLine("Nastavuji jazyk...")));
            menuNastaveni.Pridat(new AkcniPolozka("Vzhled", () => Console.WriteLine("Nastavuji vzhled...")));

            // Vnořené podmenu pro zvuk
            var menuZvuk = new Podmenu("Zvuk");
            menuZvuk.Pridat(new AkcniPolozka("Hlasitost", () => Console.WriteLine("Nastavuji hlasitost...")));
            menuZvuk.Pridat(new AkcniPolozka("Zvukové efekty", () => Console.WriteLine("Nastavuji efekty...")));

            // Ještě hlubší vnoření
            var menuPokrocileZvuk = new Podmenu("Pokročilé nastavení zvuku");
            menuPokrocileZvuk.Pridat(new AkcniPolozka("Ekvalizér", () => Console.WriteLine("Nastavuji ekvalizér...")));
            menuPokrocileZvuk.Pridat(new AkcniPolozka("Prostorový zvuk", () => Console.WriteLine("Nastavuji prostorový zvuk...")));
            menuZvuk.Pridat(menuPokrocileZvuk);

            menuNastaveni.Pridat(menuZvuk);

            // Přidání do hlavního menu
            hlavniMenu.Pridat(menuSoubor);
            hlavniMenu.Pridat(menuNastaveni);
            hlavniMenu.Pridat(new AkcniPolozka("Nápověda", () => Console.WriteLine("Zobrazuji nápovědu...")));
            hlavniMenu.Pridat(new AkcniPolozka("Konec", () => Console.WriteLine("Ukončuji aplikaci...")));

            // KLÍČOVÝ MOMENT: Jediné volání Zobraz() na kořenový prvek
            // vykreslí CELOU stromovou strukturu menu
            Console.WriteLine("=== NAVIGAČNÍ SYSTÉM ===\n");
            hlavniMenu.Zobraz();

            Console.WriteLine("\n=== KONEC VÝPISU ===");
            Console.ReadKey();
        }
    }
}
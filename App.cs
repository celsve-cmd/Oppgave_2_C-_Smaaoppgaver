using System;
using System.Collections.Generic;
using System.Text;

namespace Oppgave_2
{
    internal class App
    {
        private Warehouse warehouse = new Warehouse();

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("1 - Legg til nytt produkt \n2 - Endre lagerbeholdning \n3 - Se lagerstatus \n4 - Avslutt");

                var input = Console.ReadKey();
                switch (input.Key)
                {
                    case ConsoleKey.D1:
                        warehouse.AddProduct();
                        break;
                    case ConsoleKey.D2:
                        warehouse.ChangeStock();
                        break;
                    case ConsoleKey.D3:
                        warehouse.ShowStatus();
                        break;
                    case ConsoleKey.D4:
                        Console.WriteLine("\n--- Avslutter ---\n");
                        return;
                    default:
                        Console.WriteLine("\nUgyldig valg, prøv igjen!\n");
                        break;
                }
            }
        }
    }
}

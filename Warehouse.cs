using System;
using System.Collections.Generic;
using System.Text;

namespace Oppgave_2
{
    internal class Warehouse
    {
        private string[] productCodes = new string[100];
        private int productCodeCount = 0;

        private List<StockItem> stockItems;

        public Warehouse()
        {
            stockItems = new List<StockItem>
            {
                new StockItem(new Product("P001", "Hammer", 149.90m), 25),
                new StockItem(new Product("P002", "Skrutrekker", 89.90m), 40)
            };

            foreach (var item in stockItems)
            {
                RegisterCode(item.Product.ProductCode);
            }
        }

        private void RegisterCode(string code)
        {
            if (productCodeCount < productCodes.Length)
            {
                productCodes[productCodeCount] = code;
                productCodeCount++;
            }
        }

        private bool CodeExists(string code)
        {
            for (int i = 0; i < productCodeCount; i++)
            {
                if (productCodes[i].Equals(code, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private StockItem FindItem(string code)
        {
            return stockItems.Find(s => s.Product.ProductCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public void AddProduct()
        {
            Console.Clear();
            Console.WriteLine("--- Legg til nytt produkt ---\n");

            Console.Write("Produktkode: ");
            string code = Console.ReadLine();

            if (CodeExists(code))
            {
                Console.WriteLine($"\nProdukt med kode \"{code}\" finnes allerede.");
                Console.WriteLine("--- Fortsett ---");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.Write("Navn: ");
            string name = Console.ReadLine();

            Console.Write("Pris: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Antall på lager: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            var product = new Product(code, name, price);
            stockItems.Add(new StockItem(product, quantity));
            RegisterCode(code);

            Console.WriteLine($"\n\"{name}\" er lagt til i varelageret!");
            Console.WriteLine("--- Fortsett ---");
            Console.ReadKey();
            Console.Clear();
        }

        public void ChangeStock()
        {
            Console.Clear();
            Console.WriteLine("--- Endre lagerbeholdning ---\n");

            Console.Write("Skriv inn produktkode: ");
            string code = Console.ReadLine();

            var item = FindItem(code);
            if (item == null)
            {
                Console.WriteLine($"\nFant ingen produkt med kode \"{code}\".");
                Console.WriteLine("--- Fortsett ---");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.WriteLine($"\nProdukt: {item.Product.Name} | Antall på lager: {item.Quantity}");
            Console.WriteLine("1 - Øk antall\n" +
                                        "2 - Reduser antall");



            var input = Console.ReadKey();
            Console.WriteLine();

            Console.Write("Antall: ");
            int amount = Convert.ToInt32(Console.ReadLine());

            if (input.Key == ConsoleKey.D1)
                item.IncreaseStock(amount);
            else if (input.Key == ConsoleKey.D2)
                item.DecreaseStock(amount);
            else
                Console.WriteLine("Ugyldig valg.");

            Console.WriteLine($"\nNytt antall for {item.Product.Name}: {item.Quantity}");
            Console.WriteLine("--- Fortsett ---");
            Console.ReadKey();
            Console.Clear();
        }

        public void ShowStatus()
        {
            Console.Clear();
            Console.WriteLine("--- Lagerstatus ---\n");

            if (stockItems.Count == 0)
            {
                Console.WriteLine("Lageret er tomt.");
            }
            else
            {
                Console.WriteLine($"{"Kode",-10} {"Navn",-20} {"Pris",10} {"Antall",10}");
                Console.WriteLine(new string('-', 54));

                foreach (var item in stockItems)
                {
                    Console.WriteLine($"{item.Product.ProductCode,-10} {item.Product.Name,-20} {item.Product.Price},- {item.Quantity,10}");
                }
            }

            Console.WriteLine("\n--- Fortsett ---");
            Console.ReadKey();
            Console.Clear();
        }
    }
}

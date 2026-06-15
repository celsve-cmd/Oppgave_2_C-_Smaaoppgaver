using System;
using System.Collections.Generic;
using System.Text;

namespace Oppgave_2
{
    internal class StockItem
    {
        public Product Product { get; private set; }
        public int Quantity { get; private set; }

        public StockItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public void IncreaseStock(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Antall må være større enn 0.");
                return;
            }
            Quantity += amount;
        }

        public void DecreaseStock(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Antall må være større enn 0.");
                return;
            }
            if (amount > Quantity)
            {
                Console.WriteLine($"Ikke nok på lager. Kun {Quantity} igjen.");
                return;
            }
            Quantity -= amount;
        }
    }
}

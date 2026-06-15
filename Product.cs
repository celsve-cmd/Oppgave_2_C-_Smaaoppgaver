using System;
using System.Collections.Generic;
using System.Text;

namespace Oppgave_2
{
    internal class Product
    {
        public string ProductCode { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }

        public Product(string productCode, string name, decimal price)
        {
            ProductCode = productCode;
            Name = name;
            Price = price;
        }
    }
}

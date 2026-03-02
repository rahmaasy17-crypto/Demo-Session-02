using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Demo02.Static
{
    internal class Product
    {
        public static int TotalProducts = 0;

        public int Id { get; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        static Product()
        {
            Console.WriteLine(">>> Product Static Constructor Called (once) <<<");
            TotalProducts = 0;
        }

        public Product(string name, decimal price)
        {
            TotalProducts++;
            Id = TotalProducts;
            Name = name;
            Price = price;
        }

        public override string ToString() => $"[{Id}] {Name} - {Price:C}";
    }
}


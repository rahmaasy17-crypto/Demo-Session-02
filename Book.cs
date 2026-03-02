using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo02
{
    internal class Book
    {
        public string ISBN { get; }
        public string Title { get; set; }

        public Book(string isbn, string title)
        {
            ISBN = isbn;
            Title = title;
        }

        public override string ToString() => $"{ISBN} : {Title}"; //change string behavior
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo02.Static
{

    internal static class Counter
    {
        private static int _count = 0;
        public static void Increment() => _count++; //count must be stayic
        public static void Decrement() => _count--;
        public static void Reset() => _count = 0;
        public static int GetCount() => _count;

    }
}

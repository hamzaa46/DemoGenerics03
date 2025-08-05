using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoGenerics03
{
    internal class StringComparer : IComparer<string>

    {
        public int Compare(string? x, string? y) => y?.CompareTo(x) ?? -1;
       
    }
}

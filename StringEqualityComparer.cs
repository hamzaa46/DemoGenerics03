using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoGenerics03
{
    internal class StringEqualityComparer : IEqualityComparer<Employee>

    {
        public new bool Equals(object? x, object? y)
        {
           string? X = x as string;
           string? Y = y as string;
           return X?.ToLower().Equals(Y?.ToLower())?? false;
        }


        public int GetHashCode(object obj)
        {
            string? Value = obj as string;
            if (Value == null)
            {
                 throw new ArgumentException ("obj Is Not String"); 
            }
            return Value.ToLower().GetHashCode();
        }
        public bool Equals(string? X, string? Y)
        {

           return X?.ToLower().Equals(Y?.ToLower())?? false;

        }

        public int GetHashCode([DisallowNull] string Value)
        {

            return Value.ToLower().GetHashCode();

        }

        public bool Equals(Employee? x, Employee? y)
        {
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;
            

            return this.Equals(x?.Name, y?.Name) && x?.Id == y?.Id && x?.Salary == y?.Salary ;

        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return HashCode.Combine(obj.Id, obj.Salary,obj.Name);


        }
    }
}

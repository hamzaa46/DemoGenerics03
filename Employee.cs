using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoGenerics03
{
    internal class Employee :IComparable<Employee>
    {
        public int Id { get; set; }
         public string Name { get; set; }
        public int Salary{ get; set; }
        public Employee(int id, string name, int salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }
        public override string ToString()
        {
            return $"[Id]: {Id} \n[Name]: {Name} \n[Department]: {Salary}";
        }

        public int CompareTo(Employee? other)
        {
            if (other == null) return 1; // null is considered less than any instance
            
            return this.Id.CompareTo(other.Id); // Compare by Id

        }
    }
}

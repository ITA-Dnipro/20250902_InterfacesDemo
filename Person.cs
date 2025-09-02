using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250902_InterfacesDemo
{
    public class Person: IComparable
    {
        public int IPN { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // this < obj ???
        public int CompareTo(object? obj)
        {            
            int result = 0;

            Person other = (Person)obj;

            if (IPN < other.IPN)
            {
                result = -1;
            }
            else
            {
                if (IPN > other.IPN)
                {
                    result = 1;
                }
            }

            return result;
        }

        public override string ToString()
        {
            return $"{IPN} - {LastName} {FirstName}";
        }
    }
}

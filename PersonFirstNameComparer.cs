using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250902_InterfacesDemo
{
    public class PersonFirstNameComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x == null)
            {
                return -1;
            }

            if (x == null)
            {
                return 1;
            }

            Person first = (Person)x;
            Person second = (Person)y;

            return first.FirstName.CompareTo(second.FirstName);    // implementation from string
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250902_InterfacesDemo
{
    // !!! interface implementation #1
    public class Container1 : IContainer
    {
        private double[] items = new double[] { 3.5, -9.2, 21.54 };

        public int Size
        {
            get 
            { 
                return items.Length;
            }
        }

        public double GetItem(int position)
        {
            return items[position];
        }
    }
}

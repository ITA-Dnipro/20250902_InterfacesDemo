using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250902_InterfacesDemo
{
    // !!! interface implementation #2
    public struct TestContainer2 : IContainer
    {
        private double[] _source;

        public TestContainer2(params double[] source)
        {
            _source = (double[])source.Clone();
        }

        public int Size
        { 
            get
            {
                return _source.Length;
            }
        }

        public double GetItem(int position)
        {
            return _source[position];
        }
    }
}

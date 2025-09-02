using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250902_InterfacesDemo
{
    // 1. Заключення контракту
    internal interface IContainer
    {
        double GetItem(int position);
        int Size { get; }
    }
}

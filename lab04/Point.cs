using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab04
{
    class Point
    {
        int x;
        int y;
        public int X
        {
            set { x = value; }
            get { return x; }
        }
        public int Y
        {
            set { y = value; }
            get { return y; }
        }
        public Point()
        {
            x = 0;
            y = 0;
            Console.WriteLine("point default ctor");
        }
        public Point(int _x, int _y)
        {
            x = _x;
            y = _y;
            Console.WriteLine("point 2 params ctor");
        }

    }
}


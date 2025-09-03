using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab04
{
     class Rectangle
    {
        Point ul;// referance
        Point lr;
        public Point Ul
        {
            set { ul = value; }
            get { return ul; }
        }
        public Point Lr
        {
            set { lr = value; }
            get { return lr; }
        }
        public Rectangle()
        {
            ul = new Point();//create object in ctor => compostion > الاوبجكت اتعمل مش في سطر التعريف بس اتعمل ف بالتالي عايش جوا الكلاس وفيه علاقه 
            lr = new Point();
            Console.WriteLine("recetangle default ctor");
        }
        public Rectangle(int x1, int y1, int x2, int y2)
        {
            ul = new Point(x1, y1);
            lr = new Point(x2, y2);
            Console.WriteLine("recetangle 4 params ctor");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab04
{
    class Line
    {
        Point start = new Point();//object of point compostion relation
        Point end = new Point();
        public Point Start
        {
            set { start = value; }
            get { return start; }
        }
        public Point End
        {
            set { end = value; }
            get { return end; }

        }
        //default ctor
        public Line()
        {
            Console.WriteLine("Line def ctor");
        }
        //parametrized ctor
        public Line(int x1, int y1, int x2, int y2)
        {
            Start.X = x1;
            Start.Y = y1;
            End.X = x2;
            End.Y = y2;
            Console.WriteLine("Line 4 Params ctor");
        }
    }
}

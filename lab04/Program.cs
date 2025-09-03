using lab04;

namespace taskd4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region composition 
            Line l1 = new Line();
            // point def Ctor
            //point def Ctor
            //line def Ctor
            Console.WriteLine("----------------------");
            Line l2 = new Line(1, 2, 3, 4);  //  
            // point def Ctor
            //point def Ctor
            //line 4 params Ctor
            Console.WriteLine("--------------------------");
            Rectangle r1 = new Rectangle();
            Rectangle r2 = new Rectangle(1, 2, 3, 4);


            Console.WriteLine();
            //point def ctor
            //point def ctor
            //recetangle with 4 params
            Console.WriteLine("-----------------------------------------------------");

            #endregion
            #region Aggregation 

            Triangle t1 = new Triangle();
            ////triangle def Ctor
            Point pnt1 = new Point();
            Point pnt2 = new Point();
            Point pnt3 = new Point();

            //build relation
            Triangle t2 = new Triangle(pnt1, pnt2, pnt3);

            #region
            //point def Ctor
            //point def Ctor
            //point def Ctor
            //triangle 3 params Ctor

            //remove relation
            //t2.P1 = null;
            //t2.P2 = null;
            //t2.P3 = null;

            //bulid relation
            //t1.P1 = pnt1;
            //t1.P2 = pnt2;
            //t1.P3 = pnt3;

            //remove relation
            //t1.P1 = null;
            //t1.P2 = null;
            //t1.P3 = null;
            #endregion



            #endregion
            #region Inheritance 
            Console.WriteLine("---------------------------------------------");
            Parent parent = new Parent();
            Child child = new Child();
            //parent def Ctor
            //parent def ctor
            //child def Ctor
            Console.WriteLine("----------------------------");
            Parent p1 = new Parent(9, 6);
            Child c1 = new Child(9, 3, 2);


            //sum calc
            Console.WriteLine($"Parent Sum: {p1.Sum()}");  // Will sum x + y
            Console.WriteLine($"Child Sum: {c1.Sum()}");   // Will sum x + y +z




            #endregion


        }
    }
}
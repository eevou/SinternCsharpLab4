using System;

namespace lab04
{
    class Program
    {
        static void Main(string[] args)
        {
            // Basic building block
            Console.WriteLine("\n=== Point  ===");
            Point p1 = new Point(10, 20);       // Using parameterized constructor
            Point p2 = new Point();             // Using default constructor
            p2.X = 30;
            p2.Y = 40;

            //  Composition with Points
            Console.WriteLine("\n=== Line ===");
            Line line1 = new Line(0, 0, 100, 100);      // Using parameterized constructor
            Line line2 = new Line();                     // Using default constructor
            line2.Start.X = 50;
            line2.Start.Y = 50;
            line2.End.X = 200;
            line2.End.Y = 200;

            // Composition with Points
            Console.WriteLine("\n=== Rectangle Demonstrations ===");
            Rectangle rect1 = new Rectangle(0, 0, 50, 50);    // Using parameterized constructor
            Rectangle rect2 = new Rectangle();                 // Using default constructor
            rect2.Ul = new Point(10, 10);
            rect2.Lr = new Point(60, 60);

            //  Association with Points
            Console.WriteLine("\n=== Triangle Demonstrations ===");
            Triangle tri1 = new Triangle();                    // Using default constructor
            tri1.P1 = new Point(0, 0);
            tri1.P2 = new Point(0, 30);
            tri1.P3 = new Point(40, 0);

            Triangle tri2 = new Triangle(                      // Using parameterized constructor
                new Point(10, 10),
                new Point(10, 40),
                new Point(50, 10)
            );

            //  Parent and Child classes
            Console.WriteLine("\n=== Inheritance Demonstrations ===");
            Parent parent = new Parent(5, 10);                // Parent with 2 parameters
            Child child = new Child(15, 20, 25);              // Child with 3 parameters

            //  sum calculations
            Console.WriteLine($"Parent Sum: {parent.Sum()}");  // Will sum x + y
            Console.WriteLine($"Child Sum: {child.Sum()}");    // Will sum x + y (inherited method)

        }
    }
}
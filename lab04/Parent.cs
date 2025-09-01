namespace lab04
{
    class Parent
    {
        protected int x;
        protected int y;

        public int X { set { x = value; } get { return x; } }
        public int Y { set { y = value; } get { return y; } }

        public Parent()
        {
            x = 0;
            y = 0;
            Console.WriteLine("Parent def Ctor");
        }

        public Parent(int _x, int _y)
        {
            x = _x;
            y = _y;
            Console.WriteLine("Parent 2 params Ctor");
        }

        public int Sum()
        {
            return x + y;
        }
    }
}
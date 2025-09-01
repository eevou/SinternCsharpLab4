namespace lab04
{
    internal class Child: Parent
    {
        int z;

        public int Z { set { z = value; } get { return z; } }

        public Child()
        {
            z = 0;
            x = 0;
            y = 0;
            Console.WriteLine("Child def Ctor");
        }

        public Child(int _x, int _y, int _z) : base(_x, _y)  // ctor chainging
        {
            z = _z;
            Console.WriteLine("Child 3 params Ctor");
        }

        //public new int Sum() // Overriding
        //{
        //    return x + y + z;
        //}
    }
}
namespace jaggedArray
{
    internal class Program
    {
        static void Main(string[] args)
        {

            bool[,] barr = new bool[,] { { true, false }, { false, true } };
            Console.WriteLine("bool[,]: " + barr[1, 1]);
            bool[,,] bbarr = new bool[,,] { { { false, true }, { false, true }, { false, true } } };
            Console.WriteLine("bool[,,]: " + bbarr[0, 0, 0]);
            int[,,,] ints = new int[,,,] { { { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 }, { 10, 11, 12 } } } };
            Console.WriteLine(ints[0, 0, 0, 0]);
        }
    }
}

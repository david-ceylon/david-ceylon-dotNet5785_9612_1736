namespace Stage0
{
    partial class Program
    {
        static void Main(string[] args)
        {
            Welcome9612();
            Welcome1736();
            Console.ReadKey();
        }

        static partial void Welcome1736();

        private static void Welcome9612()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();
            Console.WriteLine("{0}, welcome to my first console application", name);
        }
    }
}

namespace estudocsharp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("quantidade de pontos: ");
            int n = int.Parse(Console.ReadLine());

            for(int i = 0; i < n; i++)
                Console.Write("* ");

            Console.WriteLine();
        }
    }
}



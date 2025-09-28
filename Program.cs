using System.Threading.Tasks;

namespace Dz_threads_CSharp
{
    internal class Program
    {
        public static void EvenNum()
        {
            for(int i = 2; i <= 20; i+=2)
            {
                Console.WriteLine($"Even number: {i}");
            }
        }
        public static void OddNum()
        {
            for(int i = 1; i <= 19; i+=2)
            {
                Console.WriteLine($"Odd number: {i}");
            }
        }
        static void Main(string[] args)
        {
            Task task_even = Task.Run(EvenNum);
            Task task_odd = Task.Run(OddNum);

            Console.ReadLine();
        }
    }
}

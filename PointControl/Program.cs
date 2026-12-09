namespace PointControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisetsa punktisumma:");
            int input = int.Parse(Console.ReadLine());
            if (input >= 50)
            {
                Console.WriteLine("Tulemus: arvestatud");
            }
            else
            {
                Console.WriteLine("Harjuta veel");
            }
        }
    }
}

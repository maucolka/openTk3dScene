
namespace Meowukula
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (Class1 game = new Class1(1920, 1080))
            {
                game.Run(60.0, 60.0);
            }
        }
    }
}

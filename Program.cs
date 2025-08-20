using System.Text;

namespace CoffeeMakerProgram
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string[] types = [ "Espresso", "Americano", "Latte", "Capuchino" ];
            int[] prices = [ 20, 30, 40 ];


            CoffeeMaker myMaker = new CoffeeMaker(types, prices);

            Console.WriteLine("There are such kind of cofee");
            for (int i=0; i < myMaker.CoffeeTypes.Length; i++)
                Console.WriteLine(myMaker.CoffeeTypes[i]);

            myMaker.Choose("Latte", "big");
            myMaker.Make();
        }
    }
}
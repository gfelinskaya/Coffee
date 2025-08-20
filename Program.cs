    internal class Program
    {
    static void Main()
    {
        string[] types = { "Espresso", "Americano", "Latte" };
        int[] prices = { 20, 30, 40 };

        CoffeeMaker myMaker = new CoffeeMaker (types, prices);

        myMaker.Choose("Latte", "big");
        myMaker.Make();
    }
}
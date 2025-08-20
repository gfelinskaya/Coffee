namespace CoffeeMakerProgram
{
    public class CoffeeMaker
    {
        // рідонлі поля для виводу на зовнє
        public string[] CoffeeTypes { get; }
        public int[] CoffeePrices { get; }

        // наша внутрішня куня
        protected string[] cofeeSizes = ["small", "middle", "large"];
        protected bool isCoffeeChosen;
        protected string selectedCoffee;
        protected string selectedSize;

        // конструктор з параметрами
        public CoffeeMaker(string[] coffeeTypes, int[] coffeePrices)
        {
            CoffeeTypes = coffeeTypes;
            CoffeePrices = coffeePrices;
        }

        public void Choose(string coffeeType, string size)
        {
            for (int i = 0; i < CoffeeTypes.Length; i++)
            {
                if (CoffeeTypes[i] == coffeeType)
                {
                    selectedCoffee = coffeeType;
                    break;
                }           
            }

            for (int i = 0; i < cofeeSizes.Length; i++)
            {
                if (cofeeSizes[i] == size)
                {
                    selectedSize = size;
                    break;
                }           
            }

            if (coffeeType == null)
            {
                Console.WriteLine("Wrong cofee type!!!");
            }

            if (cofeeSizes == null)
            {
                Console.WriteLine("Wrong cofee size!!!");
            }      
          
            double finalPrice = 0;
            double basePrice = CoffeePrices[0];

            switch (selectedSize)
            {
                case "small":
                    finalPrice = basePrice;
                    break;
                case "middle":
                    finalPrice = basePrice * 1.2;
                    break;
                case "big":
                    finalPrice = basePrice * 1.5;
                    break;
                default:
                    Console.WriteLine("default size - small");
                    selectedSize = "small";
                    finalPrice = basePrice;
                    break;
            }

            Console.WriteLine($" Обрано: {selectedCoffee} ({selectedSize}) — Ціна: {finalPrice} грн.");
        }

        public virtual void Make() { Console.WriteLine($"Ваша кава готова"); }

        public virtual void PayRise()
        {
            for (int i = 0; i < CoffeePrices.Length; i++)
            {
                CoffeePrices[i] = (int)(CoffeePrices[i] * 1.1);
            }

            Console.WriteLine("Ціни піднято на 10%");
        }
    }
}

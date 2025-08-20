namespace CoffeeMakerProgram
{

    public class CoffeeMakerExtended : CoffeeMaker
    {
        // внутрішня кухня
        private bool milkAdded = false;

        // конструктор надслідника
        public CoffeeMakerExtended(string[] coffeeTypes, int[] coffeePrices)
            : base(coffeeTypes, coffeePrices)
        {
        }

        public void AddMilk()
        {
            double finalPrice = 0;
            // чому маємо доступ до цього поля?
            if (!isCoffeeChosen)
            {
                Console.WriteLine("Спочатку оберіть каву, щоб додати вершки.");
                return;
            }

            // чому маємо доступ до цього поля?
            if (milkAdded)
            {
                Console.WriteLine("Вершки вже додані.");
                return;
            }

            finalPrice *= 1.2;
            milkAdded = true;

            Console.WriteLine($"Вершки додано. Нова ціна: {finalPrice:F2} грн.");
        }

        public override void Make()
        {
            if (!isCoffeeChosen)
            {
                Console.WriteLine("Спочатку оберіть каву!");
                return;
            }

            Console.WriteLine($"Ваша {selectedSize} {selectedCoffee}" +
                              $"{(milkAdded ? " з вершками" : "")} готова! Смачного!");

            // Скидаємо стан
            isCoffeeChosen = false;
            milkAdded = false;
        }

        public override void PayRise()
        {
            for (int i = 0; i < CoffeePrices.Length; i++)
            {
                CoffeePrices[i] = (int)(CoffeePrices[i] * 1.45); // +45%
            }

            Console.WriteLine("Ціни піднято на 45% (розширена кавомашина).");
        }
    }
}

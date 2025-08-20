public class CoffeeMakerExtended : CoffeeMaker
{
    private bool milkAdded = false;

    public CoffeeMakerExtended(string[] coffeeTypes, int[] coffeePrices)
        : base(coffeeTypes, coffeePrices)
    {
    }

    public void AddMilk()
    {
        double finalPrice=0;
        if (!isCoffeeChosen)
        {
            Console.WriteLine("Спочатку оберіть каву, щоб додати вершки.");
            return;
        }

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
        for (int i = 0; i < coffeePrices.Length; i++)
        {
            coffeePrices[i] = (int)(coffeePrices[i] * 1.45); // +45%
        }

        Console.WriteLine("Ціни піднято на 45% (розширена кавомашина).");
    }
}

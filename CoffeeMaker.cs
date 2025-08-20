using Microsoft.VisualBasic;

public class CoffeeMaker
{
    public string[] coffeeTypes;
    public int[] coffeePrices;
    public bool isCoffeeChosen;
    public string selectedCoffee;
    public string selectedSize;
    public CoffeeMaker(string[] coffeeTypes, int[] coffeePrices)
    {
        this.coffeeTypes = coffeeTypes;
        this.coffeePrices = coffeePrices;
    }
    public void Choose(string coffeeType, string size)
    {
        int index = Array.IndexOf(coffeeTypes, coffeeType);
        if (index == -1)
        {
            Console.WriteLine("Цей тип кави недоступний.");
            return;
        }

        selectedCoffee = coffeeType;
        selectedSize = size.ToLower();
        double finalPrice=0;
        double basePrice = coffeePrices[index];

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
 public virtual void Make(){ Console.WriteLine($"Ваша кава готова");}

    public virtual void PayRise()
    {
        for (int i = 0; i < coffeePrices.Length; i++)
        {
            coffeePrices[i] = (int)(coffeePrices[i] * 1.1);
        }

        Console.WriteLine("Ціни піднято на 10%");
    }
}

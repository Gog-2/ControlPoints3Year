using Paterns.Order.Abstractions;
using Paterns.Order.Components;
using Paterns.Order.Decorators;

namespace Paterns.Order.Demo;

public class RunOrder
{
    public void Run()
    {
        Console.WriteLine("=== Online order: Decorator ===");

        IOrder baseOrder = new BaseOrder();
        Console.WriteLine($"Базовый заказ: {baseOrder.GetPrice()} — {baseOrder.GetDescription()}");

        IOrder delivery = new ExpressDeliveryDecorator(baseOrder);
        Console.WriteLine($"С оперативной доставкой: {delivery.GetPrice()} — {delivery.GetDescription()}");

        IOrder fullOrder = new GiftWrapDecorator(delivery);
        Console.WriteLine($"С упаковкой: {fullOrder.GetPrice()} — {fullOrder.GetDescription()}");

        IOrder orderWithDrinks = new DrinksDecorator(fullOrder);
        Console.WriteLine($"С напитками: {orderWithDrinks.GetPrice()} — {orderWithDrinks.GetDescription()}");

        Console.WriteLine($"Итог заказа: цена = {fullOrder.GetPrice()}, описание = {fullOrder.GetDescription()}");
        Console.WriteLine();
    }
}

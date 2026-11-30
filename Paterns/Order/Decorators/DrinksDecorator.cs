using Paterns.Order.Abstractions;

namespace Paterns.Order.Decorators;

public class DrinksDecorator : OrderDecorator
{
    private const int DrinksPrice = 50;

    public DrinksDecorator(IOrder order) : base(order)
    {
    }

    public override int GetPrice() => _order.GetPrice() + DrinksPrice;

    public override string GetDescription() =>
        $"{_order.GetDescription()} + Напитки";
}

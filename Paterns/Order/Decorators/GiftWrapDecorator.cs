using Paterns.Order.Abstractions;

namespace Paterns.Order.Decorators;

public class GiftWrapDecorator : OrderDecorator
{
    private const int WrapPrice = 20;

    public GiftWrapDecorator(IOrder order) : base(order)
    {
    }

    public override int GetPrice() => _order.GetPrice() + WrapPrice;

    public override string GetDescription() =>
        $"{_order.GetDescription()} + Подарочная упаковка";
}

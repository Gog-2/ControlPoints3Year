using Paterns.Order.Abstractions;

namespace Paterns.Order.Decorators;

public class ExpressDeliveryDecorator : OrderDecorator
{
    private const int DeliveryPrice = 30;

    public ExpressDeliveryDecorator(IOrder order) : base(order)
    {
    }

    public override int GetPrice() => _order.GetPrice() + DeliveryPrice;

    public override string GetDescription() =>
        $"{_order.GetDescription()} + Оперативная доставка";
}

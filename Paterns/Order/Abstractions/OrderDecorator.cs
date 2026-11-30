namespace Paterns.Order.Abstractions;

public abstract class OrderDecorator : IOrder
{
    protected readonly IOrder _order;

    protected OrderDecorator(IOrder order)
    {
        _order = order;
    }

    public virtual int GetPrice() => _order.GetPrice();
    public virtual string GetDescription() => _order.GetDescription();
}

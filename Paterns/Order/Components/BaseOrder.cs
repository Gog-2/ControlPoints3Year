using Paterns.Order.Abstractions;

namespace Paterns.Order.Components;

public class BaseOrder : IOrder
{
    private readonly int _price;

    public BaseOrder(int price = 100)
    {
        _price = price;
    }

    public int GetPrice() => _price;
    public string GetDescription() => "Базовый заказ";
}

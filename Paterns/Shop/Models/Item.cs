namespace Paterns.Shop.Models;

public abstract class Item : IItem
{
    protected string _name;
    protected int _price;
    protected Currency _currency;
    protected string _description;

    public string Name => _name;
    public int Price => _price;
    public Currency Currency => _currency;
    public string Description => _description;

    protected Item(string name, int price, Currency currency, string description)
    {
        _name = name;
        _price = price;
        _currency = currency;
        _description = description;
    }
}

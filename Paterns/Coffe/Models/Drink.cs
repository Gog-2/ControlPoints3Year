namespace Paterns.Coffe.Models;

public class Drink
{
    private string _name;
    private int _price;
    public int Price => _price;
    public string Name => _name;

    public Drink(string name, int price)
    {
        _name = name;
        _price = price;
    }
}
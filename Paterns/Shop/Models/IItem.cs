namespace Paterns.Shop.Models;

public interface IItem
{
    string Name { get; }
    int Price { get; }
    Currency Currency { get; }
    string Description { get; }
}

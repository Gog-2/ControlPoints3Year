using Paterns.Shop.Models;

namespace Paterns.Shop.FactoryMethod;

public class SwordFactory : IItemFactory
{
    public IItem Create() => new Sword();
}

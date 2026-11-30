using Paterns.Shop.Models;

namespace Paterns.Shop.FactoryMethod;

public class ShieldFactory : IItemFactory
{
    public IItem Create() => new Shield();
}

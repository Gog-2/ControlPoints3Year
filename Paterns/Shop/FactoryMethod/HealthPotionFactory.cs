using Paterns.Shop.Models;

namespace Paterns.Shop.FactoryMethod;

public class HealthPotionFactory : IItemFactory
{
    public IItem Create() => new HealthPotion();
}

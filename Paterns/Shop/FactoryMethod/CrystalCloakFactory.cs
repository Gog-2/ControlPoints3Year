using Paterns.Shop.Models;

namespace Paterns.Shop.FactoryMethod;

public class CrystalCloakFactory : IItemFactory
{
    public IItem Create() => new CrystalCloak();
}

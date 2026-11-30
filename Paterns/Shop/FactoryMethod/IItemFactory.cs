using Paterns.Shop.Models;

namespace Paterns.Shop.FactoryMethod;

public interface IItemFactory
{
    IItem Create();
}

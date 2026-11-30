using Paterns.Shop.Facade;
using Paterns.Shop.Models;

namespace Paterns.Shop.Demo;

public class RunShop
{
    public void Run()
    {
        Console.WriteLine("=== Game shop: Factory Method + Facade + Strategy ===");

        Player player = new Player("Герой", 300, 50);
        ShopFacade shop = new ShopFacade(player);

        shop.ShowCatalog();
        Console.WriteLine();

        shop.Buy("Стальной меч", Currency.Gold);
        shop.Buy("Зелье здоровья", Currency.Gold);
        shop.Buy("Кристальный плащ", Currency.Crystals);
        shop.Buy("Кристальный плащ", Currency.Crystals);

        Console.WriteLine();
        Console.WriteLine($"Остаток: золото — {player.Gold}, кристаллы — {player.Crystals}");
        shop.ShowInventory();
        Console.WriteLine();
    }
}

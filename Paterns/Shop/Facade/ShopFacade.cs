using Paterns.Shop.FactoryMethod;
using Paterns.Shop.Models;
using Paterns.Shop.Strategy;

namespace Paterns.Shop.Facade;

public class ShopFacade
{
    private readonly Player _player;
    private readonly List<IItem> _catalog;
    private readonly Dictionary<Currency, IPaymentStrategy> _paymentStrategies;

    public ShopFacade(Player player)
    {
        _player = player;
        _catalog = new List<IItem>
        {
            new SwordFactory().Create(),
            new ShieldFactory().Create(),
            new HealthPotionFactory().Create(),
            new CrystalCloakFactory().Create()
        };
        _paymentStrategies = new Dictionary<Currency, IPaymentStrategy>
        {
            { Currency.Gold, new GoldPaymentStrategy() },
            { Currency.Crystals, new CrystalPaymentStrategy() }
        };
    }

    public void ShowCatalog()
    {
        Console.WriteLine($"Игрок: {_player.Name} | Золото: {_player.Gold} | Кристаллы: {_player.Crystals}");
        Console.WriteLine("Каталог:");

        foreach (IItem item in _catalog)
        {
            Console.WriteLine($"  {item.Name} — {item.Price} {CurrencyName(item.Currency)} | {item.Description}");
        }
    }

    public void Buy(string itemName, Currency currency)
    {
        IItem? item = _catalog.FirstOrDefault(i => i.Name == itemName);

        if (item is null)
        {
            Console.WriteLine($"Товар «{itemName}» не найден");
        }
        else if (item.Currency != currency)
        {
            Console.WriteLine($"Товар «{item.Name}» продаётся за {CurrencyName(item.Currency)}");
        }
        else if (!_paymentStrategies[currency].CanPay(_player, item.Price))
        {
            Console.WriteLine($"Недостаточно средств для покупки «{item.Name}»");
        }
        else
        {
            _paymentStrategies[currency].Pay(_player, item.Price);
            _player.AddItem(item);
            Console.WriteLine($"Куплено: {item.Name} за {item.Price} {CurrencyName(currency)}");
        }
    }

    public void ShowInventory()
    {
        Console.WriteLine("Инвентарь: " + string.Join(", ", _player.Inventory.Select(i => i.Name)));
    }

    private static string CurrencyName(Currency currency) => currency switch
    {
        Currency.Gold => "золота",
        Currency.Crystals => "кристаллов",
        _ => currency.ToString()
    };
}

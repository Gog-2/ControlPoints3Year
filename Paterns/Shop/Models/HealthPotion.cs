namespace Paterns.Shop.Models;

public class HealthPotion : Item
{
    public HealthPotion() : base("Зелье здоровья", 40, Currency.Gold, "Восстанавливает 50 здоровья")
    {
    }
}

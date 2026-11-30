using Paterns.Shop.Models;

namespace Paterns.Shop.Strategy;

public class GoldPaymentStrategy : IPaymentStrategy
{
    public Currency Currency => Currency.Gold;

    public bool CanPay(Player player, int amount) => player.Gold >= amount;

    public void Pay(Player player, int amount) => player.SpendGold(amount);
}

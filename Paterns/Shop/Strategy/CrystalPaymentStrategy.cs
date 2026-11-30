using Paterns.Shop.Models;

namespace Paterns.Shop.Strategy;

public class CrystalPaymentStrategy : IPaymentStrategy
{
    public Currency Currency => Currency.Crystals;

    public bool CanPay(Player player, int amount) => player.Crystals >= amount;

    public void Pay(Player player, int amount) => player.SpendCrystals(amount);
}

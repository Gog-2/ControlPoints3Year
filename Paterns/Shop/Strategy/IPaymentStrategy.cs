using Paterns.Shop.Models;

namespace Paterns.Shop.Strategy;

public interface IPaymentStrategy
{
    Currency Currency { get; }
    bool CanPay(Player player, int amount);
    void Pay(Player player, int amount);
}

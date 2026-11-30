using Paterns.Coffe.Abstractions;
using Paterns.Coffe.Context;

namespace Paterns.Coffe.States;

public class CoinInsert : ICoffeeMachineState
{
    private readonly CoffeMachine _coffeeMachine;

    public CoinInsert(CoffeMachine coffee) => _coffeeMachine = coffee;

    public void OnEnter()
    {
        Console.WriteLine("Ожидание монеты");
    }

    public void InsertCoin(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Некорректная сумма");
            return;
        }

        _coffeeMachine.AddBalance(amount);
        Console.WriteLine($"Пользователь → Внесение монет: {amount}");
        _coffeeMachine.ChangeState(new SelectDrinkState(_coffeeMachine));
    }

    public void SelectDrink(int index)
    {
        Console.WriteLine("Сначала внесите монету");
    }

    public void DispenseDrink()
    {
        Console.WriteLine("Сначала внесите монету и выберите напиток");
    }
}

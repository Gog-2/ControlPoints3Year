using Paterns.Coffe.Abstractions;
using Paterns.Coffe.Context;

namespace Paterns.Coffe.States;

public class ReadyState : ICoffeeMachineState
{
    private readonly CoffeMachine _coffeeMachine;

    public ReadyState(CoffeMachine coffee) => _coffeeMachine = coffee;

    public void OnEnter()
    {
        Console.WriteLine("Готов");
        Console.WriteLine("Автомат возвращается в состояние ожидания следующего клиента.");
        _coffeeMachine.Reset();
    }

    public void InsertCoin(int amount)
    {
        Console.WriteLine("Автомат готовится к следующему клиенту");
    }

    public void SelectDrink(int index)
    {
        Console.WriteLine("Автомат готовится к следующему клиенту");
    }

    public void DispenseDrink()
    {
        Console.WriteLine("Автомат готовится к следующему клиенту");
    }
}

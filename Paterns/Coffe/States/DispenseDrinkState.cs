using Paterns.Coffe.Abstractions;
using Paterns.Coffe.Context;
using Paterns.Coffe.Models;

namespace Paterns.Coffe.States;

public class DispenseDrinkState : ICoffeeMachineState
{
    private readonly CoffeMachine _coffeeMachine;

    public DispenseDrinkState(CoffeMachine coffee) => _coffeeMachine = coffee;

    public void OnEnter()
    {
        Console.WriteLine("Выдача напитка");
    }

    public void InsertCoin(int amount)
    {
        Console.WriteLine("Подождите, напиток уже готовится");
    }

    public void SelectDrink(int index)
    {
        Console.WriteLine("Подождите, напиток уже готовится");
    }

    public void DispenseDrink()
    {
        Drink? drink = _coffeeMachine.SelectedDrink;

        if (drink is null)
        {
            Console.WriteLine("Напиток не выбран");
            return;
        }

        int change = _coffeeMachine.Balance - drink.Price;
        _coffeeMachine.DeductBalance(drink.Price);

        Console.WriteLine($"Автомат выдаёт напиток: {drink.Name}");

        if (change > 0)
        {
            Console.WriteLine($"Сдача: {change}");
        }

        _coffeeMachine.ChangeState(new ReadyState(_coffeeMachine));
    }
}

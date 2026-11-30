using Paterns.Coffe.Abstractions;
using Paterns.Coffe.Context;
using Paterns.Coffe.Models;

namespace Paterns.Coffe.States;

public class SelectDrinkState : ICoffeeMachineState
{
    private readonly CoffeMachine _coffeeMachine;

    public SelectDrinkState(CoffeMachine coffee) => _coffeeMachine = coffee;

    public void OnEnter()
    {
        Console.WriteLine("Выбор напитка");
    }

    public void InsertCoin(int amount)
    {
        Console.WriteLine("Монета уже внесена");
    }

    public void SelectDrink(int index)
    {
        if (index < 0 || index >= _coffeeMachine.Menu.Count)
        {
            Console.WriteLine("Неверный выбор напитка");
            return;
        }

        Drink drink = _coffeeMachine.Menu[index];

        if (!_coffeeMachine.CanAfford(drink))
        {
            Console.WriteLine($"Недостаточно средств для напитка «{drink.Name}»");
            return;
        }

        _coffeeMachine.SelectedDrink = drink;
        Console.WriteLine($"Пользователь → Выбор напитка: {drink.Name}");
        _coffeeMachine.ChangeState(new DispenseDrinkState(_coffeeMachine));
    }

    public void DispenseDrink()
    {
        Console.WriteLine("Сначала выберите напиток");
    }
}

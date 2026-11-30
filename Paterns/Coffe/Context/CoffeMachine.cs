using Paterns.Coffe.Abstractions;
using Paterns.Coffe.Models;
using Paterns.Coffe.States;

namespace Paterns.Coffe.Context;

public class CoffeMachine
{
    private int _balance;
    private Drink? _selectedDrink;
    private ICoffeeMachineState _state;

    private readonly List<Drink> _menu = new List<Drink>
    {
        new Drink("Эспрессо", 50),
        new Drink("Капучино", 80),
        new Drink("Латте", 100)
    };

    public int Balance => _balance;
    public Drink? SelectedDrink { get => _selectedDrink; set => _selectedDrink = value; }
    public IReadOnlyList<Drink> Menu => _menu;

    public CoffeMachine()
    {
        _state = new CoinInsert(this);
        _state.OnEnter();
    }

    public void InsertCoin(int amount) => _state.InsertCoin(amount);
    public void SelectDrink(int index) => _state.SelectDrink(index);
    public void DispenseDrink() => _state.DispenseDrink();

    public void AddBalance(int amount) => _balance += amount;
    public void DeductBalance(int amount) => _balance -= amount;
    public bool CanAfford(Drink drink) => _balance >= drink.Price;

    public void ChangeState(ICoffeeMachineState state)
    {
        _state = state;
        _state.OnEnter();
    }

    public void Reset()
    {
        _balance = 0;
        _selectedDrink = null;
        ChangeState(new CoinInsert(this));
    }
}

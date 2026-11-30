namespace Paterns.Coffe.Abstractions;

public interface ICoffeeMachineState
{
    void OnEnter();
    void InsertCoin(int amount);
    void SelectDrink(int index);
    void DispenseDrink();
}

using Paterns.Coffe.Context;

namespace Paterns.Coffe.Demo;

public class RunCoffe
{
    public void Run()
    {
        Console.WriteLine("=== Coffee machine: State ===");

        CoffeMachine machine = new CoffeMachine();
        machine.InsertCoin(100);
        machine.SelectDrink(2);
        machine.DispenseDrink();

        Console.WriteLine();
    }
}

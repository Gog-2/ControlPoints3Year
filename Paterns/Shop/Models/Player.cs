namespace Paterns.Shop.Models;

public class Player
{
    private readonly string _name;
    private int _gold;
    private int _crystals;
    private readonly List<IItem> _inventory = new List<IItem>();

    public string Name => _name;
    public int Gold => _gold;
    public int Crystals => _crystals;
    public IReadOnlyList<IItem> Inventory => _inventory;

    public Player(string name, int gold, int crystals)
    {
        _name = name;
        _gold = gold;
        _crystals = crystals;
    }

    public void SpendGold(int amount) => _gold -= amount;
    public void SpendCrystals(int amount) => _crystals -= amount;
    public void AddItem(IItem item) => _inventory.Add(item);
}

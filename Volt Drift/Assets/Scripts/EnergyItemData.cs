/// <summary>
/// Plain C# data class that stores the name and energy amount
/// for an obstacle or collectible energy item.
/// </summary>
public class EnergyItemData
{
    private string _label;
    private int _amount;

    public string Label
    {
        get { return _label; }
    }

    public int Amount
    {
        get { return _amount; }
    }

    public EnergyItemData(string label, int amount)
    {
        _label = label;
        _amount = amount;
    }
}

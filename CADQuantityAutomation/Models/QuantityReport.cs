namespace CADQuantityAutomation.Models;

public class QuantityReport
{
    public List<QuantityItem> Items { get; set; } = new();

    public int TotalEntities =>
        Items.Sum(x => x.Quantity);
}

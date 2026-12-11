namespace CADQuantityAutomation.Models;

public class QuantityItem
{
    public string Category { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Layer { get; set; } = string.Empty;

    public string BlockName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public double Length { get; set; }

    public string Description
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(BlockName))
                return $"{Type} - {BlockName}";

            return Type;
        }
    }
}

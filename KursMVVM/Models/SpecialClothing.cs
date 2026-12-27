using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KursMVVM.Models;

public class SpecialClothing
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    [JsonPropertyName("wearMonths")]
    public int WearPeriod { get; set; }

    [JsonPropertyName("unitCost")]
    public double UnitCost { get; set; }

    [JsonIgnore]
    public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
}

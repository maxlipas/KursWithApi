using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KursMVVM.Models;

public class Worker
{
    public int Id { get; set; }

    [JsonPropertyName("fullName")]
    public string FIO { get; set; } = null!;

    public string Position { get; set; } = null!;

    [JsonPropertyName("discountPercent")]
    public decimal Discount { get; set; }

    public int WorkshopId { get; set; }

    [JsonIgnore]
    public virtual Workshop Workshop { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
}

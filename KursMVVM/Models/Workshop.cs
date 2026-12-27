using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace KursMVVM.Models;

public class Workshop
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    [JsonPropertyName("headFullName")]
    public string Manager { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}

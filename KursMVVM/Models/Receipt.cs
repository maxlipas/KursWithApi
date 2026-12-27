using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KursMVVM.Models;

public class Receipt
{
    public int Id { get; set; }

    public int WorkerId { get; set; }

    [JsonPropertyName("workwearId")]
    public int ClothingId { get; set; }

    [JsonPropertyName("receivedAt")]
    [JsonConverter(typeof(DateOnlyDateTimeConverter))]
    public DateTime DateReceived { get; set; }

    [JsonPropertyName("signed")]
    public bool Signed { get; set; }

    [JsonIgnore]
    public string Signature
    {
        get => Signed ? "Подписано" : "";
        set => Signed = !string.IsNullOrWhiteSpace(value);
    }

    [JsonIgnore]
    public virtual Worker Worker { get; set; } = null!;

    [JsonIgnore]
    public virtual SpecialClothing Clothing { get; set; } = null!;
}

public class DateOnlyDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateTime.Parse(reader.GetString()!, CultureInfo.InvariantCulture);

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
}

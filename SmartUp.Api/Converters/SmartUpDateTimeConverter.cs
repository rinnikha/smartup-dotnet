using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmartUp.Api.Models.Documents;

namespace SmartUp.Api.Converters;

/// <summary>
/// Converts OrderStatus? to/from the API string codes (e.g. "B#N", "D").
/// </summary>
public class OrderStatusConverter : JsonConverter<OrderStatus?>
{
    private static readonly Dictionary<string, OrderStatus> _read = new(StringComparer.OrdinalIgnoreCase)
    {
        ["D"]   = OrderStatus.Draft,
        ["B#N"] = OrderStatus.New,
        ["B#E"] = OrderStatus.InProgress,
        ["B#W"] = OrderStatus.WaitingToShip,
        ["B#S"] = OrderStatus.Shipped,
        ["B#V"] = OrderStatus.Delivered,
        ["A"]   = OrderStatus.Archived,
        ["C"]   = OrderStatus.Cancelled
    };

    private static readonly Dictionary<OrderStatus, string> _write = new()
    {
        [OrderStatus.Draft]         = "D",
        [OrderStatus.New]           = "B#N",
        [OrderStatus.InProgress]    = "B#E",
        [OrderStatus.WaitingToShip] = "B#W",
        [OrderStatus.Shipped]       = "B#S",
        [OrderStatus.Delivered]     = "B#V",
        [OrderStatus.Archived]      = "A",
        [OrderStatus.Cancelled]     = "C"
    };

    public override OrderStatus? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value)) return null;
        return _read.TryGetValue(value, out var status) ? status : null;
    }

    public override void Write(Utf8JsonWriter writer, OrderStatus? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(_write[value.Value]);
        else
            writer.WriteNullValue();
    }
}


/// <summary>
/// Converts DateTime? to/from "dd.MM.yyyy" format (date-only fields — property name contains "Date").
/// </summary>
public class SmartUpDateConverter : JsonConverter<DateTime?>
{
    public const string Format = "dd.MM.yyyy";

    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value)) return null;
        return DateTime.ParseExact(value, Format, CultureInfo.InvariantCulture);
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(value.Value.ToString(Format, CultureInfo.InvariantCulture));
        else
            writer.WriteNullValue();
    }
}

/// <summary>
/// Converts DateTime? to/from "dd.MM.yyyy HH:mm:ss" format (datetime fields — property name contains "Time").
/// </summary>
public class SmartUpDateTimeConverter : JsonConverter<DateTime?>
{
    public const string Format = "dd.MM.yyyy HH:mm:ss";

    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value)) return null;
        return DateTime.ParseExact(value, Format, CultureInfo.InvariantCulture);
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteStringValue(value.Value.ToString(Format, CultureInfo.InvariantCulture));
        else
            writer.WriteNullValue();
    }
}
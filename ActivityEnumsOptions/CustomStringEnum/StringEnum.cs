// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json;

namespace ActivityEnumsOptions.CustomStringEnum;

[System.Text.Json.Serialization.JsonConverter(typeof(StringEnumJsonConverter<StringEnum>))]
public class StringEnum(string value, bool caseSensitive = true) : ICloneable, IComparable, IComparable<string>, IEquatable<string>
{
    public string Value { get; set; } = value;

    private readonly bool _caseSensitive = caseSensitive;

    public object Clone() => new StringEnum(Value);
    public int CompareTo(object? obj) => Value.CompareTo(obj);
    public int CompareTo(string? obj) => Value.CompareTo(obj);
    public override string ToString() => Value;
    public override int GetHashCode() => Value.GetHashCode();
    public override bool Equals(object? obj) => Value.Equals(obj);
    public bool Equals(StringEnum? value) => Value.Equals(value?.Value, StringComparison.Ordinal);
    public bool Equals(string? value)
    {
        if (!_caseSensitive)
        {
            return Value.ToLower(System.Globalization.CultureInfo.CurrentCulture).Equals(value?.ToLower(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
        }

        return Value.Equals(value, StringComparison.Ordinal);
    }

    public static bool operator ==(StringEnum? a, StringEnum? b) => a?.Value == b?.Value;
    public static bool operator !=(StringEnum? a, StringEnum? b) => a?.Value != b?.Value;
    public static implicit operator string(StringEnum value) => value.Value;

    public class StringEnumJsonConverter<TStringEnum> : System.Text.Json.Serialization.JsonConverter<TStringEnum>
        where TStringEnum : StringEnum
    {
        public override TStringEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? value = reader.GetString() ?? throw new JsonException("value must not be null");
            object? res = Activator.CreateInstance(
                typeof(TStringEnum),
                [value]
            ) ?? throw new JsonException($"could not create instance of '{typeof(TStringEnum)}'");
            return (TStringEnum)res;
        }

        public override void Write(Utf8JsonWriter writer, TStringEnum value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }

    public static bool operator <(StringEnum left, StringEnum right)
    {
        return left is null ? right is not null : left.CompareTo(right) < 0;
    }

    public static bool operator <=(StringEnum left, StringEnum right)
    {
        return left is null || left.CompareTo(right) <= 0;
    }

    public static bool operator >(StringEnum left, StringEnum right)
    {
        return left is not null && left.CompareTo(right) > 0;
    }

    public static bool operator >=(StringEnum left, StringEnum right)
    {
        return left is null ? right is null : left.CompareTo(right) >= 0;
    }
}
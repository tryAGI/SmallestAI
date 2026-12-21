#nullable enable

namespace SmallestAI.JsonConverters
{
    /// <inheritdoc />
    public sealed class UsageBreakdownResponseRowsItemsUsageUnitNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit?>
    {
        /// <inheritdoc />
        public override global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnitExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnitExtensions.ToValueString(value.Value));
            }
        }
    }
}

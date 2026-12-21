
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UsageBreakdownResponseRowsItemsUsageUnit
    {
        /// <summary>
        ///
        /// </summary>
        Characters,
        /// <summary>
        ///
        /// </summary>
        Minutes,
        /// <summary>
        ///
        /// </summary>
        Tokens,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageBreakdownResponseRowsItemsUsageUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageBreakdownResponseRowsItemsUsageUnit value)
        {
            return value switch
            {
                UsageBreakdownResponseRowsItemsUsageUnit.Characters => "characters",
                UsageBreakdownResponseRowsItemsUsageUnit.Minutes => "minutes",
                UsageBreakdownResponseRowsItemsUsageUnit.Tokens => "tokens",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageBreakdownResponseRowsItemsUsageUnit? ToEnum(string value)
        {
            return value switch
            {
                "characters" => UsageBreakdownResponseRowsItemsUsageUnit.Characters,
                "minutes" => UsageBreakdownResponseRowsItemsUsageUnit.Minutes,
                "tokens" => UsageBreakdownResponseRowsItemsUsageUnit.Tokens,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UsageBreakdownResponseRowsItemsProduct
    {
        /// <summary>
        ///
        /// </summary>
        S2s,
        /// <summary>
        ///
        /// </summary>
        Slm,
        /// <summary>
        ///
        /// </summary>
        Stt,
        /// <summary>
        ///
        /// </summary>
        Tts,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageBreakdownResponseRowsItemsProductExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageBreakdownResponseRowsItemsProduct value)
        {
            return value switch
            {
                UsageBreakdownResponseRowsItemsProduct.S2s => "s2s",
                UsageBreakdownResponseRowsItemsProduct.Slm => "slm",
                UsageBreakdownResponseRowsItemsProduct.Stt => "stt",
                UsageBreakdownResponseRowsItemsProduct.Tts => "tts",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageBreakdownResponseRowsItemsProduct? ToEnum(string value)
        {
            return value switch
            {
                "s2s" => UsageBreakdownResponseRowsItemsProduct.S2s,
                "slm" => UsageBreakdownResponseRowsItemsProduct.Slm,
                "stt" => UsageBreakdownResponseRowsItemsProduct.Stt,
                "tts" => UsageBreakdownResponseRowsItemsProduct.Tts,
                _ => null,
            };
        }
    }
}
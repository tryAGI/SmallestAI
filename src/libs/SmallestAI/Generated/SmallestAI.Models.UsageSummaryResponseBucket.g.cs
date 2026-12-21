
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// `hour` for ranges of up to one day, `day` for longer ranges.
    /// </summary>
    public enum UsageSummaryResponseBucket
    {
        /// <summary>
        ///
        /// </summary>
        Day,
        /// <summary>
        ///
        /// </summary>
        Hour,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageSummaryResponseBucketExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageSummaryResponseBucket value)
        {
            return value switch
            {
                UsageSummaryResponseBucket.Day => "day",
                UsageSummaryResponseBucket.Hour => "hour",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageSummaryResponseBucket? ToEnum(string value)
        {
            return value switch
            {
                "day" => UsageSummaryResponseBucket.Day,
                "hour" => UsageSummaryResponseBucket.Hour,
                _ => null,
            };
        }
    }
}
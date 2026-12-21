
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// The sum of each array over the whole range, keyed the same way (`totals.tts.characters`, `totals.stt.minutes` and so on).
    /// </summary>
    public sealed partial class UsageSummaryResponseTotals
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}
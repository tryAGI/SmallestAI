
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// Speech to text.
    /// </summary>
    public sealed partial class UsageSummaryResponseStt
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requests")]
        public global::System.Collections.Generic.IList<int>? Requests { get; set; }

        /// <summary>
        /// Billable audio minutes in each bucket.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("minutes")]
        public global::System.Collections.Generic.IList<double>? Minutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseStt" /> class.
        /// </summary>
        /// <param name="requests"></param>
        /// <param name="minutes">
        /// Billable audio minutes in each bucket.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSummaryResponseStt(
            global::System.Collections.Generic.IList<int>? requests,
            global::System.Collections.Generic.IList<double>? minutes)
        {
            this.Requests = requests;
            this.Minutes = minutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseStt" /> class.
        /// </summary>
        public UsageSummaryResponseStt()
        {
        }

    }
}
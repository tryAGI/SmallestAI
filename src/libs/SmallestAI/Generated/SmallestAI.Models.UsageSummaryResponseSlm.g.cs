
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// The LLM (chat completions and other token-billed calls).
    /// </summary>
    public sealed partial class UsageSummaryResponseSlm
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requests")]
        public global::System.Collections.Generic.IList<int>? Requests { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uncachedInputTokens")]
        public global::System.Collections.Generic.IList<double>? UncachedInputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cachedInputTokens")]
        public global::System.Collections.Generic.IList<double>? CachedInputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputTokens")]
        public global::System.Collections.Generic.IList<double>? OutputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseSlm" /> class.
        /// </summary>
        /// <param name="requests"></param>
        /// <param name="uncachedInputTokens"></param>
        /// <param name="cachedInputTokens"></param>
        /// <param name="outputTokens"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSummaryResponseSlm(
            global::System.Collections.Generic.IList<int>? requests,
            global::System.Collections.Generic.IList<double>? uncachedInputTokens,
            global::System.Collections.Generic.IList<double>? cachedInputTokens,
            global::System.Collections.Generic.IList<double>? outputTokens)
        {
            this.Requests = requests;
            this.UncachedInputTokens = uncachedInputTokens;
            this.CachedInputTokens = cachedInputTokens;
            this.OutputTokens = outputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseSlm" /> class.
        /// </summary>
        public UsageSummaryResponseSlm()
        {
        }

    }
}
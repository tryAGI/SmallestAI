
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUsageSummaryRequestBadRequestError
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// The first validation problem.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public global::SmallestAI.WavesV1AnalyticsUsageSummaryGetResponsesContentApplicationJsonSchemaErrors? Errors { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageSummaryRequestBadRequestError" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="errors">
        /// The first validation problem.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUsageSummaryRequestBadRequestError(
            string? error,
            global::SmallestAI.WavesV1AnalyticsUsageSummaryGetResponsesContentApplicationJsonSchemaErrors? errors)
        {
            this.Error = error;
            this.Errors = errors;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageSummaryRequestBadRequestError" /> class.
        /// </summary>
        public GetUsageSummaryRequestBadRequestError()
        {
        }

    }
}
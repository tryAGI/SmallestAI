
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUsageBreakdownRequestBadRequestError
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
        public global::SmallestAI.WavesV1AnalyticsUsageBreakdownGetResponsesContentApplicationJsonSchemaErrors? Errors { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageBreakdownRequestBadRequestError" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="errors">
        /// The first validation problem.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUsageBreakdownRequestBadRequestError(
            string? error,
            global::SmallestAI.WavesV1AnalyticsUsageBreakdownGetResponsesContentApplicationJsonSchemaErrors? errors)
        {
            this.Error = error;
            this.Errors = errors;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageBreakdownRequestBadRequestError" /> class.
        /// </summary>
        public GetUsageBreakdownRequestBadRequestError()
        {
        }

    }
}
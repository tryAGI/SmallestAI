
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UsageBreakdownResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows")]
        public global::System.Collections.Generic.IList<global::SmallestAI.UsageBreakdownResponseRowsItems>? Rows { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageBreakdownResponse" /> class.
        /// </summary>
        /// <param name="rows"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageBreakdownResponse(
            global::System.Collections.Generic.IList<global::SmallestAI.UsageBreakdownResponseRowsItems>? rows)
        {
            this.Rows = rows;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageBreakdownResponse" /> class.
        /// </summary>
        public UsageBreakdownResponse()
        {
        }

    }
}
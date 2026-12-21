
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// Text to speech.
    /// </summary>
    public sealed partial class UsageSummaryResponseTts
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requests")]
        public global::System.Collections.Generic.IList<int>? Requests { get; set; }

        /// <summary>
        /// Characters synthesized in each bucket.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("characters")]
        public global::System.Collections.Generic.IList<double>? Characters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseTts" /> class.
        /// </summary>
        /// <param name="requests"></param>
        /// <param name="characters">
        /// Characters synthesized in each bucket.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSummaryResponseTts(
            global::System.Collections.Generic.IList<int>? requests,
            global::System.Collections.Generic.IList<double>? characters)
        {
            this.Requests = requests;
            this.Characters = characters;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseTts" /> class.
        /// </summary>
        public UsageSummaryResponseTts()
        {
        }

    }
}
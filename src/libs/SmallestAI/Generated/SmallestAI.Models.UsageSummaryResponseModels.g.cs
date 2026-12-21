
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// For each product, the models used in the range, most requests first. Not filtered by `model`.
    /// </summary>
    public sealed partial class UsageSummaryResponseModels
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        public global::System.Collections.Generic.IList<string>? Tts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stt")]
        public global::System.Collections.Generic.IList<string>? Stt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slm")]
        public global::System.Collections.Generic.IList<string>? Slm { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("s2s")]
        public global::System.Collections.Generic.IList<string>? S2s { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseModels" /> class.
        /// </summary>
        /// <param name="tts"></param>
        /// <param name="stt"></param>
        /// <param name="slm"></param>
        /// <param name="s2s"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSummaryResponseModels(
            global::System.Collections.Generic.IList<string>? tts,
            global::System.Collections.Generic.IList<string>? stt,
            global::System.Collections.Generic.IList<string>? slm,
            global::System.Collections.Generic.IList<string>? s2s)
        {
            this.Tts = tts;
            this.Stt = stt;
            this.Slm = slm;
            this.S2s = s2s;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponseModels" /> class.
        /// </summary>
        public UsageSummaryResponseModels()
        {
        }

    }
}
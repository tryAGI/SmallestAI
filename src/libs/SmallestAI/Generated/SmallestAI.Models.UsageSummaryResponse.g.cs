
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UsageSummaryResponse
    {
        /// <summary>
        /// `hour` for ranges of up to one day, `day` for longer ranges.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucket")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::SmallestAI.JsonConverters.UsageSummaryResponseBucketJsonConverter))]
        public global::SmallestAI.UsageSummaryResponseBucket? Bucket { get; set; }

        /// <summary>
        /// Start of each bucket, ISO 8601 in UTC. Every array under `tts`, `stt`, `slm` and `s2s` is index-aligned with it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamps")]
        public global::System.Collections.Generic.IList<global::System.DateTime>? Timestamps { get; set; }

        /// <summary>
        /// Text to speech.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts")]
        public global::SmallestAI.UsageSummaryResponseTts? Tts { get; set; }

        /// <summary>
        /// Speech to text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stt")]
        public global::SmallestAI.UsageSummaryResponseStt? Stt { get; set; }

        /// <summary>
        /// The LLM (chat completions and other token-billed calls).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slm")]
        public global::SmallestAI.UsageSummaryResponseSlm? Slm { get; set; }

        /// <summary>
        /// Speech to speech.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("s2s")]
        public global::SmallestAI.UsageSummaryResponseS2S? S2s { get; set; }

        /// <summary>
        /// The sum of each array over the whole range, keyed the same way (`totals.tts.characters`, `totals.stt.minutes` and so on).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totals")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>? Totals { get; set; }

        /// <summary>
        /// For each product, the models used in the range, most requests first. Not filtered by `model`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::SmallestAI.UsageSummaryResponseModels? Models { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponse" /> class.
        /// </summary>
        /// <param name="bucket">
        /// `hour` for ranges of up to one day, `day` for longer ranges.
        /// </param>
        /// <param name="timestamps">
        /// Start of each bucket, ISO 8601 in UTC. Every array under `tts`, `stt`, `slm` and `s2s` is index-aligned with it.
        /// </param>
        /// <param name="tts">
        /// Text to speech.
        /// </param>
        /// <param name="stt">
        /// Speech to text.
        /// </param>
        /// <param name="slm">
        /// The LLM (chat completions and other token-billed calls).
        /// </param>
        /// <param name="s2s">
        /// Speech to speech.
        /// </param>
        /// <param name="totals">
        /// The sum of each array over the whole range, keyed the same way (`totals.tts.characters`, `totals.stt.minutes` and so on).
        /// </param>
        /// <param name="models">
        /// For each product, the models used in the range, most requests first. Not filtered by `model`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSummaryResponse(
            global::SmallestAI.UsageSummaryResponseBucket? bucket,
            global::System.Collections.Generic.IList<global::System.DateTime>? timestamps,
            global::SmallestAI.UsageSummaryResponseTts? tts,
            global::SmallestAI.UsageSummaryResponseStt? stt,
            global::SmallestAI.UsageSummaryResponseSlm? slm,
            global::SmallestAI.UsageSummaryResponseS2S? s2s,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>? totals,
            global::SmallestAI.UsageSummaryResponseModels? models)
        {
            this.Bucket = bucket;
            this.Timestamps = timestamps;
            this.Tts = tts;
            this.Stt = stt;
            this.Slm = slm;
            this.S2s = s2s;
            this.Totals = totals;
            this.Models = models;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSummaryResponse" /> class.
        /// </summary>
        public UsageSummaryResponse()
        {
        }

    }
}
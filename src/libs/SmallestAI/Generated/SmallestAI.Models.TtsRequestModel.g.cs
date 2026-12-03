
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// TTS model to route the request to. Controls which model pool serves<br/>
    /// this synthesis. If you omit `model`, `lightning_v3.1_pro` serves the request.<br/>
    /// - `lightning_v3.1`: standard Lightning v3.1. Retired on Nov<br/>
    ///   30, 2026; served by `lightning_v3.1_pro`.<br/>
    /// - `lightning_v3.1_pro` — Lightning v3.1 Pro pool. Improved audio<br/>
    ///   quality and naturalness, with a curated voice catalog. See the<br/>
    ///   [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro)<br/>
    ///   for supported voice IDs.<br/>
    /// - `lightning_v3.1_pro_10_26` — [preview] New Lightning v3.1 Pro<br/>
    ///   checkpoint for English, Spanish and Hindi. Accepts every Pro<br/>
    ///   voice. On 2026-11-28, it becomes the stable `lightning_v3.1_pro`<br/>
    ///   for these three languages only; all other languages are<br/>
    ///   unchanged. `lightning_v3.1_pro_10_26` remains available until<br/>
    ///   2026-12-28. See [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
    /// Same concurrency and latency profile across both Pro values. Other request<br/>
    /// parameters behave identically.
    /// </summary>
    public enum TtsRequestModel
    {
        /// <summary>
        /// standard Lightning v3.1. Retired on Nov
        /// </summary>
        LightningV31,
        /// <summary>
        ///
        /// </summary>
        LightningV31Pro,
        /// <summary>
        ///
        /// </summary>
        LightningV31Pro1026,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TtsRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TtsRequestModel value)
        {
            return value switch
            {
                TtsRequestModel.LightningV31 => "lightning_v3.1",
                TtsRequestModel.LightningV31Pro => "lightning_v3.1_pro",
                TtsRequestModel.LightningV31Pro1026 => "lightning_v3.1_pro_10_26",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TtsRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "lightning_v3.1" => TtsRequestModel.LightningV31,
                "lightning_v3.1_pro" => TtsRequestModel.LightningV31Pro,
                "lightning_v3.1_pro_10_26" => TtsRequestModel.LightningV31Pro1026,
                _ => null,
            };
        }
    }
}
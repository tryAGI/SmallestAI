#nullable enable

namespace SmallestAI
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Get voices for a pool<br/>
        /// Return the Lightning v3.1 Pro voice catalog: a curated set across American, British, and Indian accents plus 29 additional languages.<br/>
        /// Call `/waves/v1/lightning-v3.1-pro/get_voices`. `/waves/v1/lightning-v3.1/get_voices` returns the Standard catalog of `lightning_v3.1`, which was retired on Nov 30, 2026; don't use it for new integrations.<br/>
        /// Each voice carries tags (`language`, `accent`, `gender`, `age`, `emotions`, `usecases`). Filter client-side to find the voices that match a target language, accent, or use case. Pass the returned `voiceId` as `voice_id` on the unified [`POST /waves/v1/tts`](/api-reference/models/text-to-speech/synthesize-speech) route, together with `"model": "lightning_v3.1_pro"` or `"model": "lightning_v3.1_pro_10_26"` (Pro voices on the [preview checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi).<br/>
        /// For the canonical per-language voice list (with previews and recommended pairings), see the [Lightning v3.1 Pro](/model-cards/text-to-speech/lightning-v-3-1-pro) model card.
        /// </summary>
        /// <param name="model">
        /// Default Value: lightning-v3.1-pro
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoicesGetWavesVoicesResponse200> GetWavesVoicesAsync(
            global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel model = global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel.LightningV31Pro,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get voices for a pool<br/>
        /// Return the Lightning v3.1 Pro voice catalog: a curated set across American, British, and Indian accents plus 29 additional languages.<br/>
        /// Call `/waves/v1/lightning-v3.1-pro/get_voices`. `/waves/v1/lightning-v3.1/get_voices` returns the Standard catalog of `lightning_v3.1`, which was retired on Nov 30, 2026; don't use it for new integrations.<br/>
        /// Each voice carries tags (`language`, `accent`, `gender`, `age`, `emotions`, `usecases`). Filter client-side to find the voices that match a target language, accent, or use case. Pass the returned `voiceId` as `voice_id` on the unified [`POST /waves/v1/tts`](/api-reference/models/text-to-speech/synthesize-speech) route, together with `"model": "lightning_v3.1_pro"` or `"model": "lightning_v3.1_pro_10_26"` (Pro voices on the [preview checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi).<br/>
        /// For the canonical per-language voice list (with previews and recommended pairings), see the [Lightning v3.1 Pro](/model-cards/text-to-speech/lightning-v-3-1-pro) model card.
        /// </summary>
        /// <param name="model">
        /// Default Value: lightning-v3.1-pro
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.VoicesGetWavesVoicesResponse200>> GetWavesVoicesAsResponseAsync(
            global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel model = global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel.LightningV31Pro,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
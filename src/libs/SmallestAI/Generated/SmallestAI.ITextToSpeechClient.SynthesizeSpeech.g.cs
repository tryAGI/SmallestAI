#nullable enable

namespace SmallestAI
{
    public partial interface ITextToSpeechClient
    {
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> SynthesizeSpeechAsync(

            global::SmallestAI.TtsRequest request,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> SynthesizeSpeechAsStreamAsync(

            global::SmallestAI.TtsRequest request,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::System.IO.Stream>> SynthesizeSpeechAsStreamAsResponseAsync(

            global::SmallestAI.TtsRequest request,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> SynthesizeSpeechWriteToAsync(

            global::SmallestAI.TtsRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<byte[]>> SynthesizeSpeechAsResponseAsync(

            global::SmallestAI.TtsRequest request,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Synthesize speech<br/>
        /// Synthesize speech from text in a single request. Pass `text` + `voice_id`, get back binary audio.<br/>
        /// Set `model` to `lightning_v3.1_pro`, or to `lightning_v3.1_pro_10_26` for the [preview Pro checkpoint](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints) for English, Spanish and Hindi. Other request parameters are identical across models. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, requests that set it or omit `model` are served and billed as `lightning_v3.1_pro`. Hebrew (`he`) isn't supported on Pro, so those requests fail. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// **Language behaviour on `lightning_v3.1_pro`:** pass `language: en` for UK + American accented English, pass `language: hi` for Indian accented English + Hindi (code-switching), or omit `language` to default to `en + hi` (mixed Indian + Western English coverage). Pro supports 31 languages total (10 Indic, 8 Asian &amp; Middle Eastern, 13 European including Dutch and Swedish). Pass the matching ISO 639-1 code (e.g. `ta`, `de`, `ja`) with a Pro voice from that language, or use `auto` to route across all supported languages with any English or Hindi voice. See the [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro#supported-languages) for the full list. On the preview checkpoint `lightning_v3.1_pro_10_26`, pass `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching); see [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// ## When to use this<br/>
        /// - **Use this** for short utterances you can render before playback (notifications, prompts, batch jobs, audio file generation).<br/>
        /// - **Use `/waves/v1/tts/live`** when you want playback to start before the full audio is ready (long passages, latency-sensitive apps).<br/>
        /// - **Use `/waves/v1/tts/live`** (WebSocket) when text arrives incrementally (LLM token streams, live captioning).<br/>
        /// ## Key features<br/>
        /// - 44 kHz natural, expressive synthesis<br/>
        /// - Model selectable per request via `model` body parameter<br/>
        /// - Cloned voice IDs (`voice_*`) work on `lightning_v3.1_pro`, the same param as catalog voices<br/>
        /// - 31 languages with dedicated voices (10 Indic, 8 Asian &amp; Middle Eastern, 13 European); `language: en` → UK + American accented English; `language: hi` → Indian accented English + Hindi; omit `language` → defaults to `en + hi`. Pass `language: auto` for cross-language routing.<br/>
        /// - Output formats: `pcm`, `mp3`, `wav`, `ulaw`, `alaw`<br/>
        /// - Sample rates: 8 kHz – 44.1 kHz<br/>
        /// - Speed: 0.5× – 2×<br/>
        /// - Per-call pronunciation dictionaries via `pronunciation_dicts`<br/>
        /// ## Examples<br/>
        /// **cURL — Lightning v3.1 Pro (omit `language` → defaults to `en + hi`)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Hello from the Lightning v3.1 Pro pool.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: en` (UK + American accented English)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Good morning, this is a Pro voice speaking.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "en",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// **cURL — Lightning v3.1 Pro with explicit `language: hi` (Indian accented English + Hindi)**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/tts" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -H "Accept: audio/wav" \<br/>
        ///   -d '{<br/>
        ///     "text": "Namaste, this is an Indian-accented Pro voice.",<br/>
        ///     "voice_id": "meher",<br/>
        ///     "model": "lightning_v3.1_pro",<br/>
        ///     "language": "hi",<br/>
        ///     "sample_rate": 24000,<br/>
        ///     "output_format": "wav"<br/>
        ///   }' --output speech.wav<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Use Lightning v3.1 Pro voices.** Pair voices from the Pro catalog with `model=lightning_v3.1_pro`; a voice outside the catalog returns `400`. `lightning_v3.1` was retired on Nov 30, 2026. Since Dec 17, 2026, it's served and billed as `lightning_v3.1_pro`. See [Deprecation notices](/api-reference/deprecations/models).<br/>
        /// - **Cloned voices** (`voice_*`): create them with `model: lightning-v3.1-pro` on the voice-cloning API, then use the `voice_id` with `model: lightning_v3.1_pro`. The voice-cloning API still defaults to `lightning-v3.1` when `model` is omitted, so set it.<br/>
        /// - **44.1 kHz output** is supported but most playback environments are happy with 24 kHz — drop the sample rate if bandwidth matters.
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="text">
        /// The text to convert to speech. Max 8000 characters after trim; whitespace-only strings are rejected.
        /// </param>
        /// <param name="voiceId">
        /// The voice identifier to use for speech generation. See the model card for available voices per model.
        /// </param>
        /// <param name="model">
        /// TTS model to route the request to. Controls which model pool serves<br/>
        /// this synthesis. Since Dec 17, 2026, if you omit `model`, `lightning_v3.1_pro` serves and bills the request.<br/>
        /// - `lightning_v3.1`: standard Lightning v3.1. Retired; since<br/>
        ///   Dec 17, 2026, served and billed as `lightning_v3.1_pro`. Hebrew<br/>
        ///   (`he`) isn't supported on Pro and returns `400`.<br/>
        /// - `lightning_v3.1_pro` — Lightning v3.1 Pro pool. Improved audio<br/>
        ///   quality and naturalness, with a curated voice catalog. See the<br/>
        ///   [Lightning v3.1 Pro model card](/model-cards/text-to-speech/lightning-v-3-1-pro)<br/>
        ///   for supported voice IDs.<br/>
        /// - `lightning_v3.1_pro_10_26` — [preview] New Lightning v3.1 Pro<br/>
        ///   checkpoint for English, Spanish and Hindi. Accepts every Pro<br/>
        ///   voice. On 2026-12-31, it becomes the stable `lightning_v3.1_pro`<br/>
        ///   for these three languages only; all other languages are<br/>
        ///   unchanged. `lightning_v3.1_pro_10_26` remains available until<br/>
        ///   2026-12-31. See [Checkpoints](/model-cards/text-to-speech/lightning-v-3-1-pro#checkpoints).<br/>
        /// Same concurrency and latency profile across both Pro values. Other request<br/>
        /// parameters behave identically.
        /// </param>
        /// <param name="sampleRate">
        /// The sample rate for the generated audio.<br/>
        /// Default Value: 44100
        /// </param>
        /// <param name="speed">
        /// The speed of the generated speech.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="language">
        /// Language code for synthesis. Influences pronunciation, number/date<br/>
        /// normalization, and phoneme selection.<br/>
        /// **Default on `lightning_v3.1_pro`:** when `language` is omitted, the<br/>
        /// Pro pool defaults to **`en + hi`** (mixed Indian + Western English<br/>
        /// coverage, auto-detected from the input text).<br/>
        /// Each voice has its own `tags.language` set in the voice catalog —<br/>
        /// query `GET /waves/v1/lightning-v3.1-pro/get_voices`. Pass a language<br/>
        /// the voice was trained on; passing other codes is accepted by the<br/>
        /// API but produces English-pronounced output.<br/>
        /// **`auto` (recommended for cross-language use cases):** routes internally<br/>
        /// based on the input text. Any English or Hindi voice can be used<br/>
        /// across all supported languages when `auto` is set; the platform<br/>
        /// handles language-appropriate routing without needing a code per<br/>
        /// call.<br/>
        /// **On `lightning_v3.1_pro`**: 31 supported languages:<br/>
        /// - 13 European: English, Spanish, French, German, Italian, Dutch, Swedish, Portuguese, Polish, Russian, Greek (`el`), Finnish (`fi`), Norwegian (`no`)<br/>
        /// - 8 Asian &amp; Middle Eastern: Chinese (`zh`), Japanese (`ja`), Korean (`ko`), Indonesian (`id`), Malay (`ms`), Vietnamese (`vi`), Turkish (`tr`), Arabic (`ar`)<br/>
        /// - 10 Indic: Hindi, Marathi, Gujarati, Punjabi, Bengali, Odia, Tamil, Telugu, Kannada, Malayalam<br/>
        /// - Pass `en` → UK + American accented English.<br/>
        /// - Pass `hi` → Indian accented English + Hindi (code-switching).<br/>
        /// - Omit `language` → defaults to `en + hi` (mixed Indian + Western English coverage, auto-detected from input text).<br/>
        /// On `lightning_v3.1_pro_10_26`, use `en` (English), `es` (Spanish with English code-switching) or `hi` (Hindi with English code-switching).
        /// </param>
        /// <param name="numberPronunciationLanguage">
        /// Optional. Sets the language used to read out numeric content —<br/>
        /// numbers, currency amounts, times, and the numeric parts of dates<br/>
        /// and years — independently of the synthesis voice. Ordinary words<br/>
        /// are not translated.<br/>
        /// - If you **omit `language`**, this value also becomes the<br/>
        ///   synthesis language: model selection and voice routing follow it.<br/>
        /// - If you **set `language` explicitly**, `language` always wins for<br/>
        ///   synthesis and `number_pronunciation_language` only changes how<br/>
        ///   numeric content is normalized. It works both ways — read numbers<br/>
        ///   in Hindi under an English voice, or in English under a Hindi<br/>
        ///   voice (tuned for Indian, often mixed-script, use cases).<br/>
        /// - Omit this field to keep the existing behaviour — normalization<br/>
        ///   follows `language`.<br/>
        /// Note: only numeric tokens are re-spoken; the words around them<br/>
        /// stay in the text language. On a cross-language request names may<br/>
        /// also render in the target script (e.g. "Smith" → "स्मिथ"), which<br/>
        /// is generally the desired reading for native-language voices.<br/>
        /// Accepts the same language codes as `language` (including `auto`,<br/>
        /// `nl`, `sv`). The same per-model rules apply:<br/>
        /// `el`, `fi`, `no`, `zh`, `ja`, `ko`, `id`, `ms`, `vi` and `tr` work only on<br/>
        /// `lightning_v3.1_pro`.
        /// </param>
        /// <param name="dateFormat">
        /// Optional. Controls how all-numeric dates (e.g. `05/03/2024`) are<br/>
        /// read out, independent of the synthesis voice:<br/>
        /// - `EU` — day/month order (`DD/MM`): `05/03/2024` → "fifth March,<br/>
        ///   twenty twenty four".<br/>
        /// - `US` — month/day order (`MM/DD`): `05/03/2024` → "May third,<br/>
        ///   twenty twenty four".<br/>
        /// Omit this field to keep the existing behaviour: English dates<br/>
        /// default to `US` (`MM/DD`). Applies across all languages, so you can<br/>
        /// force day-first (`DD/MM`) reading — e.g. the Indian convention — on<br/>
        /// any voice.
        /// </param>
        /// <param name="mathNotation">
        /// Opt-in flag that reads digit-flanked math operators (`5 x 3`,<br/>
        /// `2 ^ 10`, `6 ÷ 2`) as words instead of leaving them for the<br/>
        /// default number reader. Off by default because in real traffic<br/>
        /// digit-flanked `NxN` is more often a product dimension, the<br/>
        /// `24x7` idiom, or a vehicle-registration code than an actual<br/>
        /// multiplication.<br/>
        /// When `true`, the normalizer replaces the operator with the<br/>
        /// spoken word matched to `number_pronunciation_language`:<br/>
        /// | Glyphs | en (default / fallback) | hi | mr |<br/>
        /// |---|---|---|---|<br/>
        /// | `×` `x` `X` `*` | times | गुणा | गुणिले |<br/>
        /// | `÷` and spaced `/` | divided by | बटा | भागिले |<br/>
        /// | `+` | plus | प्लस | अधिक |<br/>
        /// | spaced `-` `–` `−` | minus | माइनस | वजा |<br/>
        /// | `=` | equals | बराबर | बरोबर |<br/>
        /// | `^` `**` | to the power of | की घात | ची घात |<br/>
        /// Localized only for `hi` and `mr`; every other language falls<br/>
        /// back to the English words. The operator word follows<br/>
        /// `number_pronunciation_language`, not the synthesis<br/>
        /// `language`, so `language=en, number_pronunciation_language=hi`<br/>
        /// reads `6 x 7` as "छः गुणा सात".<br/>
        /// Matching rules: unambiguous glyphs (`× ÷ * ^ ** = +` and the<br/>
        /// wrong-glyph `x`/`X`) fire glued or spaced (`5x3`, `5 x 3`).<br/>
        /// The ambiguous `-` `–` `−` and `/` fire only when<br/>
        /// space-padded, so `5-3` stays a range and `1/2` stays a<br/>
        /// fraction. See [Math notation](/models/text-to-speech/math-notation)<br/>
        /// for the full lexicon, known limitations (product dimensions,<br/>
        /// `24x7` idiom, vehicle-reg codes), and EU-language<br/>
        /// localizations.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="contentFilter">
        /// Opt-in profanity filter for the submitted text. Off by default;<br/>
        /// passing this object is the only way to turn it on. The filter<br/>
        /// rewrites your text only with `action: redact`; otherwise it either lets the request through or<br/>
        /// rejects it before synthesis.<br/>
        /// `action: "reject"` returns HTTP 400 with `error_code:<br/>
        /// "CONTENT_FILTER_BLOCKED"`, the `language` checked and a<br/>
        /// `match_count`; the matched terms are never returned or logged.<br/>
        /// `action: "flag"` synthesizes normally and records the match.<br/>
        /// Matching is whole-word, not substring. If no verdict is returned<br/>
        /// the request fails open and the audio is synthesized unfiltered.<br/>
        /// See [Content filter](/models/text-to-speech/content-filter).
        /// </param>
        /// <param name="outputFormat">
        /// Format of the returned audio. `pcm` is the lowest-latency option<br/>
        /// but requires a decoder to play; `mp3` and `wav` are directly<br/>
        /// playable in browsers and most media players. The server default<br/>
        /// is `pcm` when the field is omitted — the API playground uses<br/>
        /// `mp3` so the generated audio is directly playable.<br/>
        /// On `POST /waves/v1/tts`, the response `Content-Type` follows it:<br/>
        /// `pcm` is `application/octet-stream`, `wav` is `audio/wav`, `mp3`<br/>
        /// is `audio/mpeg`, and `ulaw` and `alaw` are `audio/basic`. `pcm`<br/>
        /// has no WAV header, so send `wav` if you save the response to a<br/>
        /// `.wav` file.<br/>
        /// Default Value: pcm
        /// </param>
        /// <param name="pronunciationDicts">
        /// The IDs of the pronunciation dictionaries to use for speech generation. Available on `lightning_v3.1_pro`.
        /// </param>
        /// <param name="wordTimestamps">
        /// **WebSocket-only feature.** Accepted on this endpoint but ignored — no per-word timing information is returned in the sync HTTP or SSE response shape. To receive `status: "word_timestamp"` frames with per-word `{ id, word, start, end }` data, use the WebSocket endpoint `wss://api.smallest.ai/waves/v1/tts/live`. See [Word-level timestamps](/models/text-to-speech/word-timestamps).<br/>
        /// Default Value: false
        /// </param>
        /// <param name="sessionId">
        /// Optional client-provided session identifier for correlation. Only alphanumeric characters, hyphens, underscores, and dots are allowed. Max 128 characters. Echoed back in response headers as `X-External-Session-Id`.
        /// </param>
        /// <param name="requestId">
        /// Optional client-provided request identifier for correlation. Only alphanumeric characters, hyphens, underscores, and dots are allowed. Max 128 characters. Echoed back in response headers as `X-External-Request-Id`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> SynthesizeSpeechAsync(
            string text,
            string voiceId,
            global::SmallestAI.WavesV1TtsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.TtsRequestModel? model = default,
            global::SmallestAI.TtsRequestSampleRate? sampleRate = default,
            double? speed = default,
            global::SmallestAI.TtsRequestLanguage? language = default,
            global::SmallestAI.TtsRequestNumberPronunciationLanguage? numberPronunciationLanguage = default,
            global::SmallestAI.TtsRequestDateFormat? dateFormat = default,
            bool? mathNotation = default,
            global::SmallestAI.TtsRequestContentFilter? contentFilter = default,
            global::SmallestAI.TtsRequestOutputFormat? outputFormat = default,
            global::System.Collections.Generic.IList<string>? pronunciationDicts = default,
            bool? wordTimestamps = default,
            string? sessionId = default,
            string? requestId = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
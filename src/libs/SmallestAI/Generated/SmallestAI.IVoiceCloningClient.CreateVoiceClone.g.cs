#nullable enable

namespace SmallestAI
{
    public partial interface IVoiceCloningClient
    {
        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200> CreateVoiceCloneAsync(

            global::SmallestAI.CreateVoiceCloneRequest request,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200>> CreateVoiceCloneAsResponseAsync(

            global::SmallestAI.CreateVoiceCloneRequest request,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="displayName">
        /// Human-readable name for the voice clone.
        /// </param>
        /// <param name="file">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="filename">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="description">
        /// Optional longer description for the voice clone.
        /// </param>
        /// <param name="accent">
        /// Optional accent tag (e.g. "general", "indian").
        /// </param>
        /// <param name="tags">
        /// Optional comma-separated list of tags. Server splits on<br/>
        /// commas and trims whitespace (`"en, tone-test"` → `["en", "tone-test"]`).
        /// </param>
        /// <param name="language">
        /// Primary language the clone will be used for. Optional, but<br/>
        /// **strongly recommended**: set it to the language of your<br/>
        /// reference audio. The TTS request's `language` should also<br/>
        /// match this code; setting it now avoids silent language<br/>
        /// mismatches at inference time.<br/>
        /// Accepted codes on `lightning-v3.1-pro`: `en`, `hi`, `mr`, `kn`, `ta`, `bn`, `gu`, `de`, `fr`, `es`, `it`, `pl`, `nl`, `ru`, `ar`, `sv`, `ml`, `te`, `pt`, `pa`, `or`, `el`, `fi`, `no`, `zh`, `id`, `ja`, `ko`, `ms`, `tr`, `vi`.<br/>
        /// A code the model doesn't support returns 400 `Invalid language. Supported: ...` with that model's list.
        /// </param>
        /// <param name="model">
        /// Voice cloning model. Defaults to `lightning-v3.1`, which is retired. Pass `lightning-v3.1-pro` for new clones.<br/>
        /// Pass `lightning-v3.1-pro` to clone onto the premium Pro pool.<br/>
        /// `lightning-v2` is accepted by the schema for historical<br/>
        /// reasons but is deprecated: the server returns 400 with<br/>
        /// `"Voice cloning for lightning-v2 is deprecated. Please use lightning-v3.1"`.<br/>
        /// Default Value: lightning-v3.1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200> CreateVoiceCloneAsync(
            string displayName,
            byte[] file,
            string filename,
            string? description = default,
            string? accent = default,
            string? tags = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? language = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="displayName">
        /// Human-readable name for the voice clone.
        /// </param>
        /// <param name="file">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="filename">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="description">
        /// Optional longer description for the voice clone.
        /// </param>
        /// <param name="accent">
        /// Optional accent tag (e.g. "general", "indian").
        /// </param>
        /// <param name="tags">
        /// Optional comma-separated list of tags. Server splits on<br/>
        /// commas and trims whitespace (`"en, tone-test"` → `["en", "tone-test"]`).
        /// </param>
        /// <param name="language">
        /// Primary language the clone will be used for. Optional, but<br/>
        /// **strongly recommended**: set it to the language of your<br/>
        /// reference audio. The TTS request's `language` should also<br/>
        /// match this code; setting it now avoids silent language<br/>
        /// mismatches at inference time.<br/>
        /// Accepted codes on `lightning-v3.1-pro`: `en`, `hi`, `mr`, `kn`, `ta`, `bn`, `gu`, `de`, `fr`, `es`, `it`, `pl`, `nl`, `ru`, `ar`, `sv`, `ml`, `te`, `pt`, `pa`, `or`, `el`, `fi`, `no`, `zh`, `id`, `ja`, `ko`, `ms`, `tr`, `vi`.<br/>
        /// A code the model doesn't support returns 400 `Invalid language. Supported: ...` with that model's list.
        /// </param>
        /// <param name="model">
        /// Voice cloning model. Defaults to `lightning-v3.1`, which is retired. Pass `lightning-v3.1-pro` for new clones.<br/>
        /// Pass `lightning-v3.1-pro` to clone onto the premium Pro pool.<br/>
        /// `lightning-v2` is accepted by the schema for historical<br/>
        /// reasons but is deprecated: the server returns 400 with<br/>
        /// `"Voice cloning for lightning-v2 is deprecated. Please use lightning-v3.1"`.<br/>
        /// Default Value: lightning-v3.1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200> CreateVoiceCloneAsync(
            string displayName,
            global::System.IO.Stream file,
            string filename,
            string? description = default,
            string? accent = default,
            string? tags = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? language = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="displayName">
        /// Human-readable name for the voice clone.
        /// </param>
        /// <param name="file">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="filename">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="description">
        /// Optional longer description for the voice clone.
        /// </param>
        /// <param name="accent">
        /// Optional accent tag (e.g. "general", "indian").
        /// </param>
        /// <param name="tags">
        /// Optional comma-separated list of tags. Server splits on<br/>
        /// commas and trims whitespace (`"en, tone-test"` → `["en", "tone-test"]`).
        /// </param>
        /// <param name="language">
        /// Primary language the clone will be used for. Optional, but<br/>
        /// **strongly recommended**: set it to the language of your<br/>
        /// reference audio. The TTS request's `language` should also<br/>
        /// match this code; setting it now avoids silent language<br/>
        /// mismatches at inference time.<br/>
        /// Accepted codes on `lightning-v3.1-pro`: `en`, `hi`, `mr`, `kn`, `ta`, `bn`, `gu`, `de`, `fr`, `es`, `it`, `pl`, `nl`, `ru`, `ar`, `sv`, `ml`, `te`, `pt`, `pa`, `or`, `el`, `fi`, `no`, `zh`, `id`, `ja`, `ko`, `ms`, `tr`, `vi`.<br/>
        /// A code the model doesn't support returns 400 `Invalid language. Supported: ...` with that model's list.
        /// </param>
        /// <param name="model">
        /// Voice cloning model. Defaults to `lightning-v3.1`, which is retired. Pass `lightning-v3.1-pro` for new clones.<br/>
        /// Pass `lightning-v3.1-pro` to clone onto the premium Pro pool.<br/>
        /// `lightning-v2` is accepted by the schema for historical<br/>
        /// reasons but is deprecated: the server returns 400 with<br/>
        /// `"Voice cloning for lightning-v2 is deprecated. Please use lightning-v3.1"`.<br/>
        /// Default Value: lightning-v3.1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200>> CreateVoiceCloneAsResponseAsync(
            string displayName,
            global::System.IO.Stream file,
            string filename,
            string? description = default,
            string? accent = default,
            string? tags = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? language = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="displayName">
        /// Human-readable name for the voice clone.
        /// </param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="description">
        /// Optional longer description for the voice clone.
        /// </param>
        /// <param name="accent">
        /// Optional accent tag (e.g. "general", "indian").
        /// </param>
        /// <param name="tags">
        /// Optional comma-separated list of tags. Server splits on<br/>
        /// commas and trims whitespace (`"en, tone-test"` → `["en", "tone-test"]`).
        /// </param>
        /// <param name="language">
        /// Primary language the clone will be used for. Optional, but<br/>
        /// **strongly recommended**: set it to the language of your<br/>
        /// reference audio. The TTS request's `language` should also<br/>
        /// match this code; setting it now avoids silent language<br/>
        /// mismatches at inference time.<br/>
        /// Accepted codes on `lightning-v3.1-pro`: `en`, `hi`, `mr`, `kn`, `ta`, `bn`, `gu`, `de`, `fr`, `es`, `it`, `pl`, `nl`, `ru`, `ar`, `sv`, `ml`, `te`, `pt`, `pa`, `or`, `el`, `fi`, `no`, `zh`, `id`, `ja`, `ko`, `ms`, `tr`, `vi`.<br/>
        /// A code the model doesn't support returns 400 `Invalid language. Supported: ...` with that model's list.
        /// </param>
        /// <param name="model">
        /// Voice cloning model. Defaults to `lightning-v3.1`, which is retired. Pass `lightning-v3.1-pro` for new clones.<br/>
        /// Pass `lightning-v3.1-pro` to clone onto the premium Pro pool.<br/>
        /// `lightning-v2` is accepted by the schema for historical<br/>
        /// reasons but is deprecated: the server returns 400 with<br/>
        /// `"Voice cloning for lightning-v2 is deprecated. Please use lightning-v3.1"`.<br/>
        /// Default Value: lightning-v3.1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200> CreateVoiceCloneAsync(
            string displayName,
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            string? description = default,
            string? accent = default,
            string? tags = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? language = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Voice Clone<br/>
        /// Create an instant voice clone in a single call. If you omit `model`, the clone is still created as `lightning-v3.1`, and Lightning v3.1 Pro serves it like any other `lightning-v3.1` clone. Pass `model=lightning-v3.1-pro` for new clones. See [Deprecation notices](/api-reference/deprecations/models).
        /// </summary>
        /// <param name="displayName">
        /// Human-readable name for the voice clone.
        /// </param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// Audio file to clone from. Supported MIME types:<br/>
        /// `audio/mpeg`, `audio/mpeg-3`, `audio/wav`, `audio/wave`,<br/>
        /// `audio/webm`, `video/webm`, `audio/mp4`, `video/mp4`.<br/>
        /// Maximum size: 5 MB.
        /// </param>
        /// <param name="description">
        /// Optional longer description for the voice clone.
        /// </param>
        /// <param name="accent">
        /// Optional accent tag (e.g. "general", "indian").
        /// </param>
        /// <param name="tags">
        /// Optional comma-separated list of tags. Server splits on<br/>
        /// commas and trims whitespace (`"en, tone-test"` → `["en", "tone-test"]`).
        /// </param>
        /// <param name="language">
        /// Primary language the clone will be used for. Optional, but<br/>
        /// **strongly recommended**: set it to the language of your<br/>
        /// reference audio. The TTS request's `language` should also<br/>
        /// match this code; setting it now avoids silent language<br/>
        /// mismatches at inference time.<br/>
        /// Accepted codes on `lightning-v3.1-pro`: `en`, `hi`, `mr`, `kn`, `ta`, `bn`, `gu`, `de`, `fr`, `es`, `it`, `pl`, `nl`, `ru`, `ar`, `sv`, `ml`, `te`, `pt`, `pa`, `or`, `el`, `fi`, `no`, `zh`, `id`, `ja`, `ko`, `ms`, `tr`, `vi`.<br/>
        /// A code the model doesn't support returns 400 `Invalid language. Supported: ...` with that model's list.
        /// </param>
        /// <param name="model">
        /// Voice cloning model. Defaults to `lightning-v3.1`, which is retired. Pass `lightning-v3.1-pro` for new clones.<br/>
        /// Pass `lightning-v3.1-pro` to clone onto the premium Pro pool.<br/>
        /// `lightning-v2` is accepted by the schema for historical<br/>
        /// reasons but is deprecated: the server returns 400 with<br/>
        /// `"Voice cloning for lightning-v2 is deprecated. Please use lightning-v3.1"`.<br/>
        /// Default Value: lightning-v3.1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200> CreateVoiceCloneAsync(
            string displayName,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            string? description = default,
            string? accent = default,
            string? tags = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? language = default,
            global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
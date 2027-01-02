
#nullable enable

namespace SmallestAI
{
    public partial class ElectronClient
    {


        private static readonly global::SmallestAI.EndPointSecurityRequirement s_CompleteSecurityRequirement0 =
            new global::SmallestAI.EndPointSecurityRequirement
            {
                Authorizations = new global::SmallestAI.EndPointAuthorizationRequirement[]
                {                    new global::SmallestAI.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::SmallestAI.EndPointSecurityRequirement[] s_CompleteSecurityRequirements =
            new global::SmallestAI.EndPointSecurityRequirement[]
            {                s_CompleteSecurityRequirement0,
            };
        partial void PrepareCompleteArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? xExpireContent,
            global::SmallestAI.ChatCompletionRequest request);
        partial void PrepareCompleteRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? xExpireContent,
            global::SmallestAI.ChatCompletionRequest request);
        partial void ProcessCompleteResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCompleteResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Chat Completions (Electron)<br/>
        /// Generate a chat completion with Electron. OpenAI-compatible<br/>
        /// request/response shape — point any OpenAI SDK at<br/>
        /// `https://api.smallest.ai/waves/v1` and it just works.<br/>
        /// Set `stream: true` to receive tokens via Server-Sent Events. With<br/>
        /// `stream_options: { include_usage: true }`, the final SSE chunk<br/>
        /// carries the `usage` block. Add `continuous_usage_stats: true` to<br/>
        /// get the counts so far on every chunk, which you still have if the<br/>
        /// stream is cut short.<br/>
        /// Tool calling follows OpenAI's `tools` array convention. When you<br/>
        /// provide a voice-agent-style system prompt, Electron emits a short<br/>
        /// filler phrase in the assistant message `content` field alongside<br/>
        /// `tool_calls` — see the [Tool Calling guide](/models/llm/tool-function-calling)<br/>
        /// for the voice-agent pattern.<br/>
        /// ## Examples<br/>
        /// **cURL**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/chat/completions" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{<br/>
        ///     "model": "electron-v1",<br/>
        ///     "messages": [<br/>
        ///       {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ]<br/>
        ///   }'<br/>
        /// ```<br/>
        /// **Python** (`pip install openai`)<br/>
        /// ```python<br/>
        /// import os<br/>
        /// from openai import OpenAI<br/>
        /// client = OpenAI(<br/>
        ///     base_url="https://api.smallest.ai/waves/v1",<br/>
        ///     api_key=os.environ["SMALLEST_API_KEY"],<br/>
        /// )<br/>
        /// response = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[<br/>
        ///         {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ],<br/>
        /// )<br/>
        /// print(response.choices[0].message.content)<br/>
        /// ```<br/>
        /// **JavaScript / TypeScript** (`npm install openai`)<br/>
        /// ```typescript<br/>
        /// import OpenAI from "openai";<br/>
        /// const client = new OpenAI({<br/>
        ///   baseURL: "https://api.smallest.ai/waves/v1",<br/>
        ///   apiKey: process.env.SMALLEST_API_KEY,<br/>
        /// });<br/>
        /// const response = await client.chat.completions.create({<br/>
        ///   model: "electron-v1",<br/>
        ///   messages: [<br/>
        ///     { role: "user", content: "Write one sentence about why the sky is blue." },<br/>
        ///   ],<br/>
        /// });<br/>
        /// console.log(response.choices[0].message.content);<br/>
        /// ```<br/>
        /// **Streaming with usage** (Python)<br/>
        /// ```python<br/>
        /// stream = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[{"role": "user", "content": "Tell me a one-sentence fun fact."}],<br/>
        ///     stream=True,<br/>
        ///     stream_options={"include_usage": True},<br/>
        /// )<br/>
        /// for chunk in stream:<br/>
        ///     if chunk.choices and chunk.choices[0].delta.content:<br/>
        ///         print(chunk.choices[0].delta.content, end="", flush=True)<br/>
        ///     if chunk.usage:<br/>
        ///         print(f"\n\nTokens: {chunk.usage.total_tokens}")<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Base URL is `/waves/v1`**, not `/v1`. The OpenAI SDK appends `/chat/completions` for you.<br/>
        /// - **`stream_options.include_usage: true`** is required for exact token accounting on streaming calls — the final SSE chunk carries the `usage` block.<br/>
        /// - **`n &gt; 1` and `prompt_logprobs` are rejected.** Use multiple requests if you need parallel completions.<br/>
        /// - **Auth header is `Authorization: Bearer $SMALLEST_API_KEY`** — get the key from the [Smallest AI Console](https://app.smallest.ai/dashboard/api-keys).
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::SmallestAI.ChatCompletion> CompleteAsync(

            global::SmallestAI.ChatCompletionRequest request,
            global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CompleteAsResponseAsync(

                request: request,
                xExpireContent: xExpireContent,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Chat Completions (Electron)<br/>
        /// Generate a chat completion with Electron. OpenAI-compatible<br/>
        /// request/response shape — point any OpenAI SDK at<br/>
        /// `https://api.smallest.ai/waves/v1` and it just works.<br/>
        /// Set `stream: true` to receive tokens via Server-Sent Events. With<br/>
        /// `stream_options: { include_usage: true }`, the final SSE chunk<br/>
        /// carries the `usage` block. Add `continuous_usage_stats: true` to<br/>
        /// get the counts so far on every chunk, which you still have if the<br/>
        /// stream is cut short.<br/>
        /// Tool calling follows OpenAI's `tools` array convention. When you<br/>
        /// provide a voice-agent-style system prompt, Electron emits a short<br/>
        /// filler phrase in the assistant message `content` field alongside<br/>
        /// `tool_calls` — see the [Tool Calling guide](/models/llm/tool-function-calling)<br/>
        /// for the voice-agent pattern.<br/>
        /// ## Examples<br/>
        /// **cURL**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/chat/completions" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{<br/>
        ///     "model": "electron-v1",<br/>
        ///     "messages": [<br/>
        ///       {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ]<br/>
        ///   }'<br/>
        /// ```<br/>
        /// **Python** (`pip install openai`)<br/>
        /// ```python<br/>
        /// import os<br/>
        /// from openai import OpenAI<br/>
        /// client = OpenAI(<br/>
        ///     base_url="https://api.smallest.ai/waves/v1",<br/>
        ///     api_key=os.environ["SMALLEST_API_KEY"],<br/>
        /// )<br/>
        /// response = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[<br/>
        ///         {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ],<br/>
        /// )<br/>
        /// print(response.choices[0].message.content)<br/>
        /// ```<br/>
        /// **JavaScript / TypeScript** (`npm install openai`)<br/>
        /// ```typescript<br/>
        /// import OpenAI from "openai";<br/>
        /// const client = new OpenAI({<br/>
        ///   baseURL: "https://api.smallest.ai/waves/v1",<br/>
        ///   apiKey: process.env.SMALLEST_API_KEY,<br/>
        /// });<br/>
        /// const response = await client.chat.completions.create({<br/>
        ///   model: "electron-v1",<br/>
        ///   messages: [<br/>
        ///     { role: "user", content: "Write one sentence about why the sky is blue." },<br/>
        ///   ],<br/>
        /// });<br/>
        /// console.log(response.choices[0].message.content);<br/>
        /// ```<br/>
        /// **Streaming with usage** (Python)<br/>
        /// ```python<br/>
        /// stream = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[{"role": "user", "content": "Tell me a one-sentence fun fact."}],<br/>
        ///     stream=True,<br/>
        ///     stream_options={"include_usage": True},<br/>
        /// )<br/>
        /// for chunk in stream:<br/>
        ///     if chunk.choices and chunk.choices[0].delta.content:<br/>
        ///         print(chunk.choices[0].delta.content, end="", flush=True)<br/>
        ///     if chunk.usage:<br/>
        ///         print(f"\n\nTokens: {chunk.usage.total_tokens}")<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Base URL is `/waves/v1`**, not `/v1`. The OpenAI SDK appends `/chat/completions` for you.<br/>
        /// - **`stream_options.include_usage: true`** is required for exact token accounting on streaming calls — the final SSE chunk carries the `usage` block.<br/>
        /// - **`n &gt; 1` and `prompt_logprobs` are rejected.** Use multiple requests if you need parallel completions.<br/>
        /// - **Auth header is `Authorization: Bearer $SMALLEST_API_KEY`** — get the key from the [Smallest AI Console](https://app.smallest.ai/dashboard/api-keys).
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.ChatCompletion>> CompleteAsResponseAsync(

            global::SmallestAI.ChatCompletionRequest request,
            global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? xExpireContent = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            request = new global::SmallestAI.ChatCompletionRequest
            {
                Model = request.Model,
                Messages = request.Messages,
                Temperature = request.Temperature,
                TopP = request.TopP,
                MaxTokens = request.MaxTokens,
                Stream = false,
                StreamOptions = request.StreamOptions,
                Tools = request.Tools,
                ToolChoice = request.ToolChoice,
                ResponseFormat = request.ResponseFormat,
                Stop = request.Stop,
                Seed = request.Seed,
                LogitBias = request.LogitBias,
                Logprobs = request.Logprobs,
                TopLogprobs = request.TopLogprobs,
                PresencePenalty = request.PresencePenalty,
                FrequencyPenalty = request.FrequencyPenalty,
                User = request.User,
                PromptCacheKey = request.PromptCacheKey,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareCompleteArguments(
                httpClient: HttpClient,
                xExpireContent: ref xExpireContent,
                request: request);


            var __authorizations = global::SmallestAI.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CompleteSecurityRequirements,
                operationName: "CompleteAsync");

            using var __timeoutCancellationTokenSource = global::SmallestAI.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::SmallestAI.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::SmallestAI.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::SmallestAI.PathBuilder(
                                path: "/waves/v1/chat/completions",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::SmallestAI.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/json");

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (xExpireContent != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("x-expire-content", xExpireContent?.ToValueString() ?? string.Empty);
            }

                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::SmallestAI.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCompleteRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    xExpireContent: xExpireContent,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::SmallestAI.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::SmallestAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Complete",
                                methodName: "CompleteAsync",
                                pathTemplate: "\"/waves/v1/chat/completions\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::SmallestAI.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::SmallestAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::SmallestAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::SmallestAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Complete",
                                methodName: "CompleteAsync",
                                pathTemplate: "\"/waves/v1/chat/completions\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::SmallestAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::SmallestAI.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::SmallestAI.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::SmallestAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::SmallestAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::SmallestAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Complete",
                                methodName: "CompleteAsync",
                                pathTemplate: "\"/waves/v1/chat/completions\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::SmallestAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCompleteResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::SmallestAI.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::SmallestAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Complete",
                                methodName: "CompleteAsync",
                                pathTemplate: "\"/waves/v1/chat/completions\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::SmallestAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::SmallestAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Complete",
                                methodName: "CompleteAsync",
                                pathTemplate: "\"/waves/v1/chat/completions\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Bad request: schema validation, unsupported parameter (`n > 1`, `prompt_logprobs`), context length exceeded, or invalid field value forwarded by the model, or an unknown `model` (`type: invalid_request_error`). Also returned when your credits are used up (`type` and `code`: `insufficient_quota`).
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::SmallestAI.Error? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Missing or invalid API key. Returned by authentication before the request reaches Electron, so the body is a short JSON object such as `{"error": "unauthorized"}`, not the error envelope.
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                string? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : (string?)global::System.Text.Json.JsonSerializer.Deserialize(__content_401, typeof(string), JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : (string?)global::System.Text.Json.JsonSerializer.Deserialize(__content_401, typeof(string), JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::SmallestAI.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Your organization doesn't have access to this model (`type: permission_error`, `code: model_access_denied`), or its billing is blocked: `type: insufficient_quota` with `code` `invoice_overdue` or `overage_limit_reached`, otherwise `type: permission_error`. An access token (`wat_…`) instead of an API key is also refused with `403`, by authentication, with the body `{"error": "forbidden"}`.
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::SmallestAI.Error? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // You reached one of the model's limits. `type` names it: `requests` (requests per minute), `concurrency` (requests in flight), `uncached_input_tokens` or `output_tokens` (tokens per minute). `code` is `rate_limit_exceeded`. Wait for the seconds in the `Retry-After` header before retrying.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::SmallestAI.Error? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unexpected server error (`type: server_error`). Retry with backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::SmallestAI.Error? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Upstream model unavailable (`type: upstream_error`). Retry with backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::SmallestAI.Error? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_502 is { Length: > 0 } ? __content_502 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_502,
                                    responseBody: __content_502,
                                    responseObject: __value_502,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Model overloaded (`type: upstream_overloaded`), or Electron temporarily unavailable (`type: service_unavailable`, sometimes with `Retry-After: 1`). Retry with backoff.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::SmallestAI.Error? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::SmallestAI.Error.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::SmallestAI.ApiException<global::SmallestAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCompleteResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::SmallestAI.ChatCompletion.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.ChatCompletion>(
                                        statusCode: __response.StatusCode,
                                        headers: global::SmallestAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::SmallestAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::SmallestAI.ChatCompletion.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.ChatCompletion>(
                                        statusCode: __response.StatusCode,
                                        headers: global::SmallestAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::SmallestAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chat Completions (Electron)<br/>
        /// Generate a chat completion with Electron. OpenAI-compatible<br/>
        /// request/response shape — point any OpenAI SDK at<br/>
        /// `https://api.smallest.ai/waves/v1` and it just works.<br/>
        /// Set `stream: true` to receive tokens via Server-Sent Events. With<br/>
        /// `stream_options: { include_usage: true }`, the final SSE chunk<br/>
        /// carries the `usage` block. Add `continuous_usage_stats: true` to<br/>
        /// get the counts so far on every chunk, which you still have if the<br/>
        /// stream is cut short.<br/>
        /// Tool calling follows OpenAI's `tools` array convention. When you<br/>
        /// provide a voice-agent-style system prompt, Electron emits a short<br/>
        /// filler phrase in the assistant message `content` field alongside<br/>
        /// `tool_calls` — see the [Tool Calling guide](/models/llm/tool-function-calling)<br/>
        /// for the voice-agent pattern.<br/>
        /// ## Examples<br/>
        /// **cURL**<br/>
        /// ```bash<br/>
        /// curl -X POST "https://api.smallest.ai/waves/v1/chat/completions" \<br/>
        ///   -H "Authorization: Bearer $SMALLEST_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{<br/>
        ///     "model": "electron-v1",<br/>
        ///     "messages": [<br/>
        ///       {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ]<br/>
        ///   }'<br/>
        /// ```<br/>
        /// **Python** (`pip install openai`)<br/>
        /// ```python<br/>
        /// import os<br/>
        /// from openai import OpenAI<br/>
        /// client = OpenAI(<br/>
        ///     base_url="https://api.smallest.ai/waves/v1",<br/>
        ///     api_key=os.environ["SMALLEST_API_KEY"],<br/>
        /// )<br/>
        /// response = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[<br/>
        ///         {"role": "user", "content": "Write one sentence about why the sky is blue."}<br/>
        ///     ],<br/>
        /// )<br/>
        /// print(response.choices[0].message.content)<br/>
        /// ```<br/>
        /// **JavaScript / TypeScript** (`npm install openai`)<br/>
        /// ```typescript<br/>
        /// import OpenAI from "openai";<br/>
        /// const client = new OpenAI({<br/>
        ///   baseURL: "https://api.smallest.ai/waves/v1",<br/>
        ///   apiKey: process.env.SMALLEST_API_KEY,<br/>
        /// });<br/>
        /// const response = await client.chat.completions.create({<br/>
        ///   model: "electron-v1",<br/>
        ///   messages: [<br/>
        ///     { role: "user", content: "Write one sentence about why the sky is blue." },<br/>
        ///   ],<br/>
        /// });<br/>
        /// console.log(response.choices[0].message.content);<br/>
        /// ```<br/>
        /// **Streaming with usage** (Python)<br/>
        /// ```python<br/>
        /// stream = client.chat.completions.create(<br/>
        ///     model="electron-v1",<br/>
        ///     messages=[{"role": "user", "content": "Tell me a one-sentence fun fact."}],<br/>
        ///     stream=True,<br/>
        ///     stream_options={"include_usage": True},<br/>
        /// )<br/>
        /// for chunk in stream:<br/>
        ///     if chunk.choices and chunk.choices[0].delta.content:<br/>
        ///         print(chunk.choices[0].delta.content, end="", flush=True)<br/>
        ///     if chunk.usage:<br/>
        ///         print(f"\n\nTokens: {chunk.usage.total_tokens}")<br/>
        /// ```<br/>
        /// ## Common gotchas<br/>
        /// - **Base URL is `/waves/v1`**, not `/v1`. The OpenAI SDK appends `/chat/completions` for you.<br/>
        /// - **`stream_options.include_usage: true`** is required for exact token accounting on streaming calls — the final SSE chunk carries the `usage` block.<br/>
        /// - **`n &gt; 1` and `prompt_logprobs` are rejected.** Use multiple requests if you need parallel completions.<br/>
        /// - **Auth header is `Authorization: Bearer $SMALLEST_API_KEY`** — get the key from the [Smallest AI Console](https://app.smallest.ai/dashboard/api-keys).
        /// </summary>
        /// <param name="xExpireContent"></param>
        /// <param name="model">
        /// Model ID. `electron` is another name for `electron-v1`. Each model<br/>
        /// has its own access and limits. The old name `electron-2.0`<br/>
        /// returns `400`; use `electron-v2`.
        /// </param>
        /// <param name="messages">
        /// Chat history. Standard OpenAI message array.
        /// </param>
        /// <param name="temperature">
        /// Sampling temperature.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="topP">
        /// Nucleus sampling.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="maxTokens">
        /// Maximum output tokens. Combined input + output context ceiling<br/>
        /// is 49,152.
        /// </param>
        /// <param name="streamOptions"></param>
        /// <param name="tools">
        /// Tool / function calling definitions. Forwarded verbatim to the<br/>
        /// OpenAI-compatible upstream, so the standard OpenAI shape<br/>
        /// (`{type: "function", function: {name, description, parameters}}`)<br/>
        /// is the recommended form and is what the examples below use.<br/>
        /// The wire schema is permissive (`array&lt;object&gt;`) — any tools payload<br/>
        /// the upstream accepts will work. See [Tool Calling](/models/llm/tool-function-calling)<br/>
        /// for details.
        /// </param>
        /// <param name="toolChoice"></param>
        /// <param name="responseFormat">
        /// Output shape. `{type: "text"}` (default) or `{type: "json_object"}`.
        /// </param>
        /// <param name="stop"></param>
        /// <param name="seed">
        /// Best-effort determinism.
        /// </param>
        /// <param name="logitBias"></param>
        /// <param name="logprobs">
        /// Default Value: false
        /// </param>
        /// <param name="topLogprobs"></param>
        /// <param name="presencePenalty">
        /// Default Value: 0
        /// </param>
        /// <param name="frequencyPenalty">
        /// Default Value: 0
        /// </param>
        /// <param name="user">
        /// Opaque end-user identifier. Not interpreted by Electron.
        /// </param>
        /// <param name="promptCacheKey">
        /// Groups the requests of one conversation so every turn reuses the<br/>
        /// cache. Create a new key (for example a UUID) when a conversation<br/>
        /// starts, send it on every turn, and never share it between<br/>
        /// conversations. Affects speed only, never the reply. See<br/>
        /// [Optimizing Latency](/models/llm/optimizing-latency).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::SmallestAI.ChatCompletion> CompleteAsync(
            global::SmallestAI.ChatCompletionRequestModel model,
            global::System.Collections.Generic.IList<global::SmallestAI.ElectronMessage> messages,
            global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? xExpireContent = default,
            double? temperature = default,
            double? topP = default,
            int? maxTokens = default,
            global::SmallestAI.ChatCompletionRequestStreamOptions? streamOptions = default,
            global::System.Collections.Generic.IList<object>? tools = default,
            global::SmallestAI.ChatCompletionRequestToolChoice? toolChoice = default,
            global::SmallestAI.ChatCompletionRequestResponseFormat? responseFormat = default,
            global::SmallestAI.ChatCompletionRequestStop? stop = default,
            int? seed = default,
            global::System.Collections.Generic.Dictionary<string, double>? logitBias = default,
            bool? logprobs = default,
            int? topLogprobs = default,
            double? presencePenalty = default,
            double? frequencyPenalty = default,
            string? user = default,
            string? promptCacheKey = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::SmallestAI.ChatCompletionRequest
            {
                Model = model,
                Messages = messages,
                Temperature = temperature,
                TopP = topP,
                MaxTokens = maxTokens,
                Stream = false,
                StreamOptions = streamOptions,
                Tools = tools,
                ToolChoice = toolChoice,
                ResponseFormat = responseFormat,
                Stop = stop,
                Seed = seed,
                LogitBias = logitBias,
                Logprobs = logprobs,
                TopLogprobs = topLogprobs,
                PresencePenalty = presencePenalty,
                FrequencyPenalty = frequencyPenalty,
                User = user,
                PromptCacheKey = promptCacheKey,
            };

            return await CompleteAsync(
                xExpireContent: xExpireContent,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}
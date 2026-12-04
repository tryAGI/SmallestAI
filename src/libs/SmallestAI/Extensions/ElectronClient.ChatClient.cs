#nullable enable

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Meai = Microsoft.Extensions.AI;

namespace SmallestAI;

/// <summary>
/// Implements <see cref="Meai.IChatClient"/> on <see cref="ElectronClient"/>, Smallest AI's
/// OpenAI-compatible chat model built for voice agents.
/// <para>
/// Streaming uses <c>stream: true</c> on <c>POST /waves/v1/chat/completions</c> and yields one
/// update per <c>chat.completion.chunk</c> Server-Sent Event, so a voice pipeline can start
/// speaking on the first sentence instead of waiting for the whole answer. Tool-call deltas are
/// accumulated and surfaced as <see cref="Meai.FunctionCallContent"/> when their choice finishes.
/// </para>
/// <para>
/// <c>electron-2.0</c> is served in the India region only; create the client with
/// <see cref="IndiaBaseUrl"/> to use it from elsewhere. The default region returns
/// <c>400 invalid_request_error</c> for that model.
/// </para>
/// </summary>
public sealed partial class ElectronClient : Meai.IChatClient
{
    /// <summary>The model used when <see cref="Meai.ChatOptions.ModelId"/> is not set.</summary>
    public const string DefaultModelId = "electron";

    /// <summary>The model id of Electron 2.0, served by <see cref="IndiaBaseUrl"/> only.</summary>
    public const string Electron20ModelId = "electron-2.0";

    /// <summary>Base URL of the India region, the only one that serves <c>electron-2.0</c>.</summary>
    public const string IndiaBaseUrl = "https://api.india.smallest.ai/";

    private Meai.ChatClientMetadata? _chatMetadata;

    /// <inheritdoc />
    object? Meai.IChatClient.GetService(Type serviceType, object? serviceKey) =>
        serviceKey is not null ? null :
        serviceType == typeof(Meai.ChatClientMetadata) ? _chatMetadata ??= new("smallest-ai", BaseUri, DefaultModelId) :
        serviceType.IsInstanceOfType(this) ? this : null;

    async Task<Meai.ChatResponse> Meai.IChatClient.GetResponseAsync(
        IEnumerable<Meai.ChatMessage> messages, Meai.ChatOptions? options, CancellationToken cancellationToken)
    {
        var response = await CompleteAsync(CreateChatRequest(messages, options, stream: false),
            cancellationToken: cancellationToken).ConfigureAwait(false);
        var result = new List<Meai.ChatMessage>();
        foreach (var choice in response.Choices ?? [])
        {
            var native = choice.Message;
            var message = new Meai.ChatMessage(Meai.ChatRole.Assistant, native?.Content ?? string.Empty)
            {
                RawRepresentation = native,
            };
            foreach (var call in native?.ToolCalls ?? [])
            {
                message.Contents.Add(new Meai.FunctionCallContent(
                    call.Id, call.Function.Name, ParseArguments(call.Function.Arguments)));
            }
            result.Add(message);
        }
        return new Meai.ChatResponse(result)
        {
            ResponseId = response.Id,
            ModelId = response.Model,
            CreatedAt = response.Created is { } created ? DateTimeOffset.FromUnixTimeSeconds(created) : null,
            FinishReason = ToFinishReason(response.Choices?.FirstOrDefault()?.FinishReason?.ToValueString()),
            RawRepresentation = response,
            Usage = response.Usage is { } usage ? ToUsage(usage) : null,
        };
    }

    async IAsyncEnumerable<Meai.ChatResponseUpdate> Meai.IChatClient.GetStreamingResponseAsync(
        IEnumerable<Meai.ChatMessage> messages, Meai.ChatOptions? options,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var calls = new Dictionary<(int Choice, int Tool), (string? Id, string? Name, StringBuilder Arguments)>();
        await foreach (var chunk in CompleteAsStreamAsync(CreateChatRequest(messages, options, stream: true),
            cancellationToken: cancellationToken).ConfigureAwait(false))
        {
            DateTimeOffset? createdAt = chunk.Created is { } created ? DateTimeOffset.FromUnixTimeSeconds(created) : null;
            foreach (var choice in chunk.Choices ?? [])
            {
                var index = choice.Index ?? 0;
                var update = new Meai.ChatResponseUpdate(Meai.ChatRole.Assistant, choice.Delta?.Content)
                {
                    ResponseId = chunk.Id,
                    MessageId = chunk.Id,
                    ModelId = chunk.Model,
                    CreatedAt = createdAt,
                    RawRepresentation = chunk,
                    FinishReason = ToFinishReason(choice.FinishReason),
                };
                foreach (var delta in choice.Delta?.ToolCalls ?? [])
                {
                    var key = (index, delta.Index ?? 0);
                    if (!calls.TryGetValue(key, out var call)) call = (null, null, new StringBuilder());
                    call.Id = delta.Id ?? call.Id;
                    call.Name = delta.Function?.Name ?? call.Name;
                    call.Arguments.Append(delta.Function?.Arguments);
                    calls[key] = call;
                }
                if (choice.FinishReason is not null)
                {
                    foreach (var key in calls.Keys.Where(key => key.Choice == index).OrderBy(key => key.Tool).ToArray())
                    {
                        var call = calls[key];
                        update.Contents.Add(new Meai.FunctionCallContent(call.Id ?? string.Empty,
                            call.Name ?? string.Empty, ParseArguments(call.Arguments.ToString())));
                        calls.Remove(key);
                    }
                }
                yield return update;
            }

            // With stream_options.include_usage the final chunk carries usage and no choices.
            if (chunk.Usage is { } usage)
            {
                var update = new Meai.ChatResponseUpdate
                {
                    Role = Meai.ChatRole.Assistant,
                    ResponseId = chunk.Id,
                    MessageId = chunk.Id,
                    ModelId = chunk.Model,
                    CreatedAt = createdAt,
                    RawRepresentation = chunk,
                };
                update.Contents.Add(new Meai.UsageContent(ToUsage(usage)));
                yield return update;
            }
        }
    }

    // A ChatOptions.RawRepresentationFactory returning a ChatCompletionRequest seeds the request
    // with native-only fields (logit_bias, prompt_cache_key, user, ...).
    private ChatCompletionRequest CreateChatRequest(
        IEnumerable<Meai.ChatMessage> messages, Meai.ChatOptions? options, bool stream)
    {
        messages = messages ?? throw new ArgumentNullException(nameof(messages));

        var modelId = options?.ModelId;
        var request = options?.RawRepresentationFactory?.Invoke(this) as ChatCompletionRequest ?? new ChatCompletionRequest
        {
            Model = ChatCompletionRequestModel.Electron,
            Messages = [],
        };
        if (modelId is { Length: > 0 })
        {
            request.Model = ChatCompletionRequestModelExtensions.ToEnum(modelId)
                ?? throw new NotSupportedException(
                    $"Unknown Electron model '{modelId}'. Known models: {DefaultModelId}, {Electron20ModelId}.");
        }
        request.Messages = [];
        request.Stream = stream;
        if (stream) request.StreamOptions ??= new ChatCompletionRequestStreamOptions { IncludeUsage = true };

        foreach (var message in messages)
        {
            AddMessage(request.Messages, message);
        }

        if (options is null) return request;

        request.Temperature = options.Temperature ?? request.Temperature;
        request.TopP = options.TopP ?? request.TopP;
        request.MaxTokens = options.MaxOutputTokens ?? request.MaxTokens;
        request.Seed = options.Seed is { } seed ? checked((int)seed) : request.Seed;
        request.PresencePenalty = options.PresencePenalty ?? request.PresencePenalty;
        request.FrequencyPenalty = options.FrequencyPenalty ?? request.FrequencyPenalty;
        if (options.StopSequences is { Count: > 0 } stop)
        {
            request.Stop = new ChatCompletionRequestStop(chatCompletionRequestStopVariant1: null, chatCompletionRequestStopVariant2: stop.ToList());
        }
        if (options.TopK is not null)
        {
            throw new NotSupportedException("Electron does not expose top_k.");
        }

        if (options.Tools is { Count: > 0 } tools)
        {
            request.Tools = tools.Select(tool => tool is Meai.AIFunctionDeclaration function
                ? (object)ToolDefinition(function)
                : throw new NotSupportedException($"Electron supports function tools only, not {tool.GetType().Name}.")).ToList();
        }
        request.ToolChoice = options.ToolMode switch
        {
            null => request.ToolChoice,
            Meai.NoneChatToolMode => ChatCompletionRequestToolChoice0.None,
            Meai.RequiredChatToolMode { RequiredFunctionName: { } name } => new ChatCompletionRequestToolChoice1
            {
                Type = ChatCompletionRequestToolChoiceOneOf1Type.Function,
                Function = new ChatCompletionRequestToolChoiceOneOf1Function { Name = name },
            },
            Meai.RequiredChatToolMode => ChatCompletionRequestToolChoice0.Required,
            _ => ChatCompletionRequestToolChoice0.Auto,
        };

        request.ResponseFormat = options.ResponseFormat switch
        {
            null => request.ResponseFormat,
            Meai.ChatResponseFormatText => new ChatCompletionRequestResponseFormat { Type = ChatCompletionRequestResponseFormatType.Text },
            // Electron has no json_schema mode. JSON mode still guarantees a JSON object; describe
            // the schema in the prompt when its shape matters.
            Meai.ChatResponseFormatJson => new ChatCompletionRequestResponseFormat { Type = ChatCompletionRequestResponseFormatType.JsonObject },
            _ => throw new NotSupportedException($"Unsupported response format {options.ResponseFormat.GetType().Name}."),
        };

        if (options.ConversationId is not null)
        {
            throw new NotSupportedException("Electron is stateless; pass the full history instead of a ConversationId.");
        }
        return request;
    }

    private static void AddMessage(IList<ElectronMessage> target, Meai.ChatMessage message)
    {
        if (message.Role == Meai.ChatRole.Tool)
        {
            foreach (var content in message.Contents)
            {
                if (content is not Meai.FunctionResultContent result)
                {
                    throw new NotSupportedException("Tool messages must contain FunctionResultContent only.");
                }
                target.Add(new ElectronMessage
                {
                    Role = "tool",
                    ToolCallId = result.CallId,
                    Content = result.Result as string ?? Serialize(result.Result),
                });
            }
            return;
        }

        var role =
            message.Role == Meai.ChatRole.System ? "system" :
            message.Role == Meai.ChatRole.User ? "user" :
            message.Role == Meai.ChatRole.Assistant ? "assistant" :
            throw new NotSupportedException($"Unsupported chat role: {message.Role}.");

        var text = new StringBuilder();
        List<ElectronToolCall>? toolCalls = null;
        foreach (var content in message.Contents)
        {
            switch (content)
            {
                case Meai.TextContent textContent:
                    text.Append(textContent.Text);
                    break;
                case Meai.FunctionCallContent call:
                    (toolCalls ??= []).Add(new ElectronToolCall
                    {
                        Id = call.CallId,
                        Type = ElectronToolCallType.Function,
                        Function = new ElectronToolCallFunction
                        {
                            Name = call.Name,
                            Arguments = Serialize(call.Arguments ?? new Dictionary<string, object?>()),
                        },
                    });
                    break;
                case Meai.TextReasoningContent or Meai.UsageContent:
                    break;
                default:
                    throw new NotSupportedException(
                        $"Electron accepts text and function calls only, not {content.GetType().Name}.");
            }
        }

        target.Add(new ElectronMessage
        {
            Role = role,
            Content = text.Length > 0 || toolCalls is null ? text.ToString() : null,
            ToolCalls = toolCalls,
        });
    }

    private static JsonElement ToolDefinition(Meai.AIFunctionDeclaration function)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("type", "function");
            writer.WritePropertyName("function");
            writer.WriteStartObject();
            writer.WriteString("name", function.Name);
            if (function.Description is { Length: > 0 } description)
            {
                writer.WriteString("description", description);
            }
            writer.WritePropertyName("parameters");
            function.JsonSchema.WriteTo(writer);
            writer.WriteEndObject();
            writer.WriteEndObject();
        }
        using var document = JsonDocument.Parse(stream.ToArray());
        return document.RootElement.Clone();
    }

    private static Meai.UsageDetails ToUsage(Usage usage)
    {
        var details = new Meai.UsageDetails
        {
            InputTokenCount = usage.PromptTokens,
            OutputTokenCount = usage.CompletionTokens,
            TotalTokenCount = usage.TotalTokens,
        };
        if (usage.PromptTokensDetails?.CachedTokens is { } cached)
        {
            details.CachedInputTokenCount = cached;
        }
        return details;
    }

    private static Meai.ChatFinishReason? ToFinishReason(string? value) => value switch
    {
        null => null,
        "stop" => Meai.ChatFinishReason.Stop,
        "length" => Meai.ChatFinishReason.Length,
        "tool_calls" => Meai.ChatFinishReason.ToolCalls,
        "content_filter" => Meai.ChatFinishReason.ContentFilter,
        _ => new Meai.ChatFinishReason(value),
    };

    private static Dictionary<string, object?>? ParseArguments(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object) return null;
        return document.RootElement.EnumerateObject().ToDictionary(
            property => property.Name,
            property => (object?)property.Value.Clone(),
            StringComparer.Ordinal);
    }

    private static string Serialize(object? value) =>
        JsonSerializer.Serialize(value, ElectronChatJsonContext.Default.Options.GetTypeInfo(typeof(object)));
}

[JsonSerializable(typeof(Dictionary<string, object?>))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(List<object?>))]
[JsonSerializable(typeof(object[]))]
internal sealed partial class ElectronChatJsonContext : JsonSerializerContext;

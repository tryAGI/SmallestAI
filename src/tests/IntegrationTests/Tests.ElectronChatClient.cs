using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace SmallestAI.IntegrationTests;

/// <summary>
/// The Electron <see cref="IChatClient"/> adapter against canned responses, without an API key.
/// Streaming depends on the `text/event-stream` response generate.sh adds to the spec; if a spec
/// refresh drops that fix, <c>CompleteAsStreamAsync</c> disappears and these stop compiling.
/// </summary>
[TestClass]
public class ElectronChatClientTests
{
    [TestMethod]
    public async Task StreamingYieldsTextDeltasToolCallsAndUsage()
    {
        const string sse =
            "data: {\"id\":\"c1\",\"object\":\"chat.completion.chunk\",\"created\":1,\"model\":\"electron\",\"choices\":[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"Hel\"}}]}\n\n" +
            "data: {\"id\":\"c1\",\"object\":\"chat.completion.chunk\",\"created\":1,\"model\":\"electron\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"lo\"}}]}\n\n" +
            "data: {\"id\":\"c1\",\"object\":\"chat.completion.chunk\",\"created\":1,\"model\":\"electron\",\"choices\":[{\"index\":0,\"delta\":{\"tool_calls\":[{\"index\":0,\"id\":\"call_1\",\"type\":\"function\",\"function\":{\"name\":\"get_weather\",\"arguments\":\"{\\\"city\\\":\"}}]}}]}\n\n" +
            "data: {\"id\":\"c1\",\"object\":\"chat.completion.chunk\",\"created\":1,\"model\":\"electron\",\"choices\":[{\"index\":0,\"delta\":{\"tool_calls\":[{\"index\":0,\"function\":{\"arguments\":\"\\\"Dubai\\\"}\"}}]},\"finish_reason\":\"tool_calls\"}]}\n\n" +
            "data: {\"id\":\"c1\",\"object\":\"chat.completion.chunk\",\"created\":1,\"model\":\"electron\",\"choices\":[],\"usage\":{\"prompt_tokens\":12,\"completion_tokens\":5,\"total_tokens\":17,\"prompt_tokens_details\":{\"cached_tokens\":4}}}\n\n" +
            "data: [DONE]\n\n";
        var handler = new CannedHandler(sse, "text/event-stream");
        using var client = new ElectronClient("test-key", new HttpClient(handler), new Uri("https://api.smallest.ai/"));
        IChatClient chat = client;

        var tool = AIFunctionFactory.Create((string city) => "sunny", "get_weather", "Weather for a city.");
        var updates = new List<ChatResponseUpdate>();
        await foreach (var update in chat.GetStreamingResponseAsync(
            [new ChatMessage(ChatRole.System, "Be brief."), new ChatMessage(ChatRole.User, "Weather in Dubai?")],
            new ChatOptions { Tools = [tool], Temperature = 0.2f, MaxOutputTokens = 64 }))
        {
            updates.Add(update);
        }

        string.Concat(updates.Select(x => x.Text)).Should().Be("Hello");
        var call = updates.SelectMany(x => x.Contents).OfType<FunctionCallContent>().Should().ContainSingle().Subject;
        call.CallId.Should().Be("call_1");
        call.Name.Should().Be("get_weather");
        call.Arguments!["city"]!.ToString().Should().Be("Dubai");
        updates.Should().Contain(x => x.FinishReason == ChatFinishReason.ToolCalls);
        var usage = updates.SelectMany(x => x.Contents).OfType<UsageContent>().Should().ContainSingle().Subject.Details;
        usage.InputTokenCount.Should().Be(12);
        usage.OutputTokenCount.Should().Be(5);
        usage.CachedInputTokenCount.Should().Be(4);

        using var body = JsonDocument.Parse(handler.RequestBody!);
        var root = body.RootElement;
        root.GetProperty("model").GetString().Should().Be("electron");
        root.GetProperty("stream").GetBoolean().Should().BeTrue();
        root.GetProperty("stream_options").GetProperty("include_usage").GetBoolean().Should().BeTrue();
        root.GetProperty("max_tokens").GetInt32().Should().Be(64);
        root.GetProperty("messages")[0].GetProperty("role").GetString().Should().Be("system");
        var function = root.GetProperty("tools")[0].GetProperty("function");
        function.GetProperty("name").GetString().Should().Be("get_weather");
        function.GetProperty("parameters").GetProperty("properties").TryGetProperty("city", out _).Should().BeTrue();
    }

    [TestMethod]
    public async Task NonStreamingMapsTextUsageAndToolHistory()
    {
        const string json =
            "{\"id\":\"c2\",\"object\":\"chat.completion\",\"created\":1,\"model\":\"electron-2.0\"," +
            "\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"It is sunny.\"},\"finish_reason\":\"stop\"}]," +
            "\"usage\":{\"prompt_tokens\":20,\"completion_tokens\":4,\"total_tokens\":24}}";
        var handler = new CannedHandler(json, "application/json");
        using var client = new ElectronClient("test-key", new HttpClient(handler), new Uri(ElectronClient.IndiaBaseUrl));
        IChatClient chat = client;

        var response = await chat.GetResponseAsync(
        [
            new ChatMessage(ChatRole.User, "Weather in Dubai?"),
            new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("call_1", "get_weather", new Dictionary<string, object?> { ["city"] = "Dubai" })]),
            new ChatMessage(ChatRole.Tool, [new FunctionResultContent("call_1", "sunny")]),
        ], new ChatOptions
        {
            ModelId = ElectronClient.Electron20ModelId,
            ResponseFormat = ChatResponseFormat.ForJsonSchema(JsonDocument.Parse("{\"type\":\"object\"}").RootElement, "answer"),
        });

        response.Text.Should().Be("It is sunny.");
        response.FinishReason.Should().Be(ChatFinishReason.Stop);
        response.Usage!.TotalTokenCount.Should().Be(24);
        handler.RequestUri!.Host.Should().Be("api.india.smallest.ai");

        using var body = JsonDocument.Parse(handler.RequestBody!);
        var root = body.RootElement;
        root.GetProperty("model").GetString().Should().Be("electron-2.0");
        root.GetProperty("response_format").GetProperty("type").GetString().Should().Be("json_object");
        var messages = root.GetProperty("messages");
        messages[1].GetProperty("tool_calls")[0].GetProperty("function").GetProperty("arguments").GetString()
            .Should().Be("{\"city\":\"Dubai\"}");
        messages[2].GetProperty("role").GetString().Should().Be("tool");
        messages[2].GetProperty("tool_call_id").GetString().Should().Be("call_1");
        messages[2].GetProperty("content").GetString().Should().Be("sunny");
    }

    [TestMethod]
    public async Task AnUnknownModelIsRejectedBeforeTheRequest()
    {
        var handler = new CannedHandler("{}", "application/json");
        using var client = new ElectronClient("test-key", new HttpClient(handler), new Uri("https://api.smallest.ai/"));
        IChatClient chat = client;

        var act = () => chat.GetResponseAsync([new ChatMessage(ChatRole.User, "hi")], new ChatOptions { ModelId = "gpt-4o" });

        await act.Should().ThrowAsync<NotSupportedException>().WithMessage("*electron-2.0*");
        handler.RequestUri.Should().BeNull();
    }

    private sealed class CannedHandler(string body, string contentType) : HttpMessageHandler
    {
        public string? RequestBody { get; private set; }

        public Uri? RequestUri { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            RequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, contentType),
            };
        }
    }
}

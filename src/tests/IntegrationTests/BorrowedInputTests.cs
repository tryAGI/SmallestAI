using System.Net;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;

namespace SmallestAI.IntegrationTests;

[TestClass]
public sealed class BorrowedInputTests
{

    private static HttpResponseMessage TranscribeResponse() => new(HttpStatusCode.OK)
    {
        Content = new StringContent(
            """{"transcription":"hello"}""",
            Encoding.UTF8,
            "application/json"),
    };

    [TestMethod]
    public async Task Transcribe_BorrowedAudio_SendsExactRawBodyAndQuery()
    {
        var backing = new byte[200_011];
        for (var i = 0; i < backing.Length; i++)
        {
            backing[i] = (byte)(i * 17 % 241);
        }

        ReadOnlyMemory<byte> audio = backing.AsMemory(7, 150_001);
        byte[]? body = null;
        Uri? requestUri = null;
        var handler = new StubHandler(async request =>
        {
            requestUri = request.RequestUri;
            body = await request.Content!.ReadAsByteArrayAsync();
            return TranscribeResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new SmallestAIClient("test-key", httpClient);

        await client.SpeechToText.TranscribeAsync(
            WavesV1SttPostParametersModel.Pulse, audio);

        requestUri!.AbsolutePath.Should().Be("/waves/v1/stt/");
        requestUri.Query.Should().Contain("model=pulse");
        body.Should().Equal(audio.ToArray());
    }

    [TestMethod]
    public async Task Transcribe_BorrowedAudio_ErrorResponse_ThrowsApiException()
    {
        var handler = new StubHandler(async request =>
        {
            _ = await request.Content!.ReadAsByteArrayAsync();
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("""{"error":"bad audio"}"""),
            };
        });
        using var httpClient = new HttpClient(handler);
        using var client = new SmallestAIClient("test-key", httpClient);

        Func<Task> act = async () => await client.SpeechToText.TranscribeAsync(
            WavesV1SttPostParametersModel.Pulse, new byte[] { 9, 9, 9 }.AsMemory());

        var exception = await act.Should().ThrowAsync<ApiException>();
        exception.Which.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task Transcribe_BorrowedAudio_AllocationGuard_OneMiB()
    {
        var audio = new byte[1024 * 1024];
        for (var i = 0; i < audio.Length; i++)
        {
            audio[i] = (byte)(i % 251);
        }

        long receivedBytes = 0;
        var handler = new StubHandler(async request =>
        {
            await request.Content!.CopyToAsync(new CountingStream(
                count => receivedBytes += count));
            return TranscribeResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new SmallestAIClient("test-key", httpClient);

        for (var i = 0; i < 3; i++)
        {
            await client.SpeechToText.TranscribeAsync(
                WavesV1SttPostParametersModel.Pulse, audio.AsMemory());
        }

        const int iterations = 10;
        var before = GC.GetTotalAllocatedBytes(precise: true);
        for (var i = 0; i < iterations; i++)
        {
            await client.SpeechToText.TranscribeAsync(
                WavesV1SttPostParametersModel.Pulse, audio.AsMemory());
        }

        var allocatedPerOp = (GC.GetTotalAllocatedBytes(precise: true) - before) / iterations;
        Console.WriteLine(
            $"Transcribe borrowed 1 MiB audio: {allocatedPerOp} B/op, " +
            $"body bytes per op: {receivedBytes / (iterations + 3)}");
        allocatedPerOp.Should().BeLessThan(64 * 1024);
    }


    private sealed class StubHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => respond(request);
    }

    private sealed class CountingStream(Action<long> onWrite) : Stream
    {
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
            => onWrite(count);

        public override void Write(ReadOnlySpan<byte> buffer)
            => onWrite(buffer.Length);

        public override ValueTask WriteAsync(
            ReadOnlyMemory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            onWrite(buffer.Length);
            return ValueTask.CompletedTask;
        }
    }
}

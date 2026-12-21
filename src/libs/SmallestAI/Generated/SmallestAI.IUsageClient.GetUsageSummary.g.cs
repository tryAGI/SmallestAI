#nullable enable

namespace SmallestAI
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// Usage summary<br/>
        /// Your organization's usage over a time range, per product, bucketed by hour or day:<br/>
        /// text to speech (`tts`) in characters, speech to text (`stt`) in minutes, the LLM<br/>
        /// (`slm`) in tokens, and speech to speech (`s2s`) in minutes. Each product also<br/>
        /// gets a request count per bucket, a `totals` entry and the models it used.<br/>
        /// Ranges of up to one day are bucketed by hour (`bucket: hour`); longer ranges are<br/>
        /// bucketed by day. The range can't be longer than 92 days. Buckets start on the<br/>
        /// hour or at midnight UTC.<br/>
        /// Usage is stored per region. `api.smallest.ai` answers from the region nearest<br/>
        /// you, so to see all of it, call `api.india.smallest.ai` and `api.us.smallest.ai`<br/>
        /// and add the results. Voice agent (Atoms) calls are billed by Atoms and aren't<br/>
        /// counted here.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="model"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.UsageSummaryResponse> GetUsageSummaryAsync(
            global::System.DateTime from,
            global::System.DateTime to,
            string? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Usage summary<br/>
        /// Your organization's usage over a time range, per product, bucketed by hour or day:<br/>
        /// text to speech (`tts`) in characters, speech to text (`stt`) in minutes, the LLM<br/>
        /// (`slm`) in tokens, and speech to speech (`s2s`) in minutes. Each product also<br/>
        /// gets a request count per bucket, a `totals` entry and the models it used.<br/>
        /// Ranges of up to one day are bucketed by hour (`bucket: hour`); longer ranges are<br/>
        /// bucketed by day. The range can't be longer than 92 days. Buckets start on the<br/>
        /// hour or at midnight UTC.<br/>
        /// Usage is stored per region. `api.smallest.ai` answers from the region nearest<br/>
        /// you, so to see all of it, call `api.india.smallest.ai` and `api.us.smallest.ai`<br/>
        /// and add the results. Voice agent (Atoms) calls are billed by Atoms and aren't<br/>
        /// counted here.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="model"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.UsageSummaryResponse>> GetUsageSummaryAsResponseAsync(
            global::System.DateTime from,
            global::System.DateTime to,
            string? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
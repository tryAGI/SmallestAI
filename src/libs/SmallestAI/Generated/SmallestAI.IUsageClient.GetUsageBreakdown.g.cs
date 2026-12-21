#nullable enable

namespace SmallestAI
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// Usage by model<br/>
        /// Your organization's total usage over a time range, one row per product and model,<br/>
        /// with the request count and the usage in that product's unit. Within each<br/>
        /// product, rows are sorted by request count, highest first. The range can't be<br/>
        /// longer than 92 days.<br/>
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
        global::System.Threading.Tasks.Task<global::SmallestAI.UsageBreakdownResponse> GetUsageBreakdownAsync(
            global::System.DateTime from,
            global::System.DateTime to,
            string? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Usage by model<br/>
        /// Your organization's total usage over a time range, one row per product and model,<br/>
        /// with the request count and the usage in that product's unit. Within each<br/>
        /// product, rows are sorted by request count, highest first. The range can't be<br/>
        /// longer than 92 days.<br/>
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
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.UsageBreakdownResponse>> GetUsageBreakdownAsResponseAsync(
            global::System.DateTime from,
            global::System.DateTime to,
            string? model = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
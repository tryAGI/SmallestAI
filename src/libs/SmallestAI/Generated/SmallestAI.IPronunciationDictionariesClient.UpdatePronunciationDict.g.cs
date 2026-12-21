#nullable enable

namespace SmallestAI
{
    public partial interface IPronunciationDictionariesClient
    {
        /// <summary>
        /// Update<br/>
        /// Replace the words in an existing pronunciation dictionary for the authenticated user. The `items` you send replace every word in the dictionary; any word you leave out is removed.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.UpdatePronunciationDictResponse> UpdatePronunciationDictAsync(

            global::SmallestAI.UpdatePronunciationDictRequest request,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update<br/>
        /// Replace the words in an existing pronunciation dictionary for the authenticated user. The `items` you send replace every word in the dictionary; any word you leave out is removed.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SmallestAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.AutoSDKHttpResponse<global::SmallestAI.UpdatePronunciationDictResponse>> UpdatePronunciationDictAsResponseAsync(

            global::SmallestAI.UpdatePronunciationDictRequest request,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update<br/>
        /// Replace the words in an existing pronunciation dictionary for the authenticated user. The `items` you send replace every word in the dictionary; any word you leave out is removed.
        /// </summary>
        /// <param name="id">
        /// ID of the pronunciation dictionary to update
        /// </param>
        /// <param name="name">
        /// New name for the dictionary, 1 to 100 characters. Leave it out to keep the current name. A name another dictionary in your organization already uses returns `409`.
        /// </param>
        /// <param name="items">
        /// The full list of word-pronunciation pairs. It replaces every word in the dictionary.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::SmallestAI.UpdatePronunciationDictResponse> UpdatePronunciationDictAsync(
            string id,
            global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem> items,
            string? name = default,
            global::SmallestAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}
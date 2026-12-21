
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatePronunciationDictRequest
    {
        /// <summary>
        /// ID of the pronunciation dictionary to update
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// New name for the dictionary, 1 to 100 characters. Leave it out to keep the current name. A name another dictionary in your organization already uses returns `409`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The full list of word-pronunciation pairs. It replaces every word in the dictionary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePronunciationDictRequest" /> class.
        /// </summary>
        /// <param name="id">
        /// ID of the pronunciation dictionary to update
        /// </param>
        /// <param name="items">
        /// The full list of word-pronunciation pairs. It replaces every word in the dictionary.
        /// </param>
        /// <param name="name">
        /// New name for the dictionary, 1 to 100 characters. Leave it out to keep the current name. A name another dictionary in your organization already uses returns `409`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatePronunciationDictRequest(
            string id,
            global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem> items,
            string? name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePronunciationDictRequest" /> class.
        /// </summary>
        public UpdatePronunciationDictRequest()
        {
        }

    }
}
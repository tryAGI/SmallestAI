
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePronunciationDictRequest
    {
        /// <summary>
        /// Optional name for the dictionary, 1 to 100 characters. Names are unique in your organization: a name another dictionary already uses returns `409`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// List of word-pronunciation pairs to create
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
        /// Initializes a new instance of the <see cref="CreatePronunciationDictRequest" /> class.
        /// </summary>
        /// <param name="items">
        /// List of word-pronunciation pairs to create
        /// </param>
        /// <param name="name">
        /// Optional name for the dictionary, 1 to 100 characters. Names are unique in your organization: a name another dictionary already uses returns `409`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePronunciationDictRequest(
            global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem> items,
            string? name)
        {
            this.Name = name;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePronunciationDictRequest" /> class.
        /// </summary>
        public CreatePronunciationDictRequest()
        {
        }

    }
}
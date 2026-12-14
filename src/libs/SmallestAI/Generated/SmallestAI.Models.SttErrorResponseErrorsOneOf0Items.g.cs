
#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SttErrorResponseErrorsOneOf0Items
    {
        /// <summary>
        /// Validation code, for example `custom` or `invalid_string`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// What is wrong with the parameter, for example `URL must not target a private or reserved address`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// The parameter that failed, for example `["webhook_url"]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public global::System.Collections.Generic.IList<string>? Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SttErrorResponseErrorsOneOf0Items" /> class.
        /// </summary>
        /// <param name="code">
        /// Validation code, for example `custom` or `invalid_string`.
        /// </param>
        /// <param name="message">
        /// What is wrong with the parameter, for example `URL must not target a private or reserved address`.
        /// </param>
        /// <param name="path">
        /// The parameter that failed, for example `["webhook_url"]`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SttErrorResponseErrorsOneOf0Items(
            string? code,
            string? message,
            global::System.Collections.Generic.IList<string>? path)
        {
            this.Code = code;
            this.Message = message;
            this.Path = path;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SttErrorResponseErrorsOneOf0Items" /> class.
        /// </summary>
        public SttErrorResponseErrorsOneOf0Items()
        {
        }

    }
}

#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UsageBreakdownResponseRowsItems
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsProductJsonConverter))]
        public global::SmallestAI.UsageBreakdownResponseRowsItemsProduct? Product { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requests")]
        public int? Requests { get; set; }

        /// <summary>
        /// Usage in `usageUnit`. For `slm` it's input plus cached input plus output tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public double? Usage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usageUnit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsUsageUnitJsonConverter))]
        public global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit? UsageUnit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageBreakdownResponseRowsItems" /> class.
        /// </summary>
        /// <param name="product"></param>
        /// <param name="model"></param>
        /// <param name="requests"></param>
        /// <param name="usage">
        /// Usage in `usageUnit`. For `slm` it's input plus cached input plus output tokens.
        /// </param>
        /// <param name="usageUnit"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageBreakdownResponseRowsItems(
            global::SmallestAI.UsageBreakdownResponseRowsItemsProduct? product,
            string? model,
            int? requests,
            double? usage,
            global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit? usageUnit)
        {
            this.Product = product;
            this.Model = model;
            this.Requests = requests;
            this.Usage = usage;
            this.UsageUnit = usageUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageBreakdownResponseRowsItems" /> class.
        /// </summary>
        public UsageBreakdownResponseRowsItems()
        {
        }

    }
}
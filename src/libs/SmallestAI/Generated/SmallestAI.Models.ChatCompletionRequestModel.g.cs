
#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// Model ID. `electron-2.0` is served in the India region only. In the<br/>
    /// USA region it returns `400` (`invalid_request_error`), and the<br/>
    /// message lists the models that region serves. Send `electron-2.0`<br/>
    /// requests to `api.india.smallest.ai` if you are outside India.
    /// </summary>
    public enum ChatCompletionRequestModel
    {
        /// <summary>
        ///
        /// </summary>
        Electron,
        /// <summary>
        ///
        /// </summary>
        Electron20,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatCompletionRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatCompletionRequestModel value)
        {
            return value switch
            {
                ChatCompletionRequestModel.Electron => "electron",
                ChatCompletionRequestModel.Electron20 => "electron-2.0",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatCompletionRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "electron" => ChatCompletionRequestModel.Electron,
                "electron-2.0" => ChatCompletionRequestModel.Electron20,
                _ => null,
            };
        }
    }
}

#nullable enable

namespace SmallestAI
{
    /// <summary>
    /// Model ID. `electron` is another name for `electron-v1`. Each model<br/>
    /// has its own access and limits. The old name `electron-2.0`<br/>
    /// returns `400`; use `electron-v2`.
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
        ElectronV1,
        /// <summary>
        ///
        /// </summary>
        ElectronV2,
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
                ChatCompletionRequestModel.ElectronV1 => "electron-v1",
                ChatCompletionRequestModel.ElectronV2 => "electron-v2",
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
                "electron-v1" => ChatCompletionRequestModel.ElectronV1,
                "electron-v2" => ChatCompletionRequestModel.ElectronV2,
                _ => null,
            };
        }
    }
}
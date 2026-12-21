
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreateAccessTokenRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.AccessTokenResponseTokenType? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.AccessTokenResponse? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ValidationErrorResponseStatus? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ValidationErrorResponseErrorsItems? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ValidationErrorResponse? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ValidationErrorResponseErrorsItems>? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SimpleErrorResponse? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1TtsPostParametersXExpireContent? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestModel? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestSampleRate? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestLanguage? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestNumberPronunciationLanguage? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestDateFormat? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestContentFilterAction? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestContentFilter? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequestOutputFormat? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsRequest? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TtsError? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1TtsLivePostParametersXExpireContent? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItemsTags? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.VoicesGetWavesVoicesResponse200? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetWavesVoicesRequestBadRequestError? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetWavesVoicesRequestUnauthorizedError? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetWavesVoicesRequestInternalServerError? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataStatus? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaData? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems>? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreateVoiceCloneRequestBadRequestError? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreateVoiceCloneRequestUnauthorizedError? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaErrorCode? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreateVoiceCloneRequestInternalServerError? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsStatus? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsCloningType? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.VoiceCloningListVoiceClonesResponse200? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.PronunciationItem? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.PronunciationDict? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ErrorResponseDetailsItems? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ErrorResponse? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ErrorResponseDetailsItems>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreatePronunciationDictRequest? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UpdatePronunciationDictRequest? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UpdatePronunciationDictResponse? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.DeletePronunciationDictRequest? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.DeletePronunciationDictResponse? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersModel? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersLanguage? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersWordTimestamps? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersDiarize? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersWebhookMethod? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersRedactPii? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersRedactPci? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersEmotionDetection? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersGenderDetection? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1SttPostParametersXExpireContent? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.Word? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.Utterance? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TranscriptionResponseMetadata? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TranscriptionResponse? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.Word>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.Utterance>? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.AsyncAccepted? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SpeechToTextTranscribeResponse200? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SttErrorResponseStatus? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SttErrorResponseErrorsOneOf0Items? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.SttErrorResponseErrorsOneOf0Items>? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SttErrorResponseErrors? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.SttErrorResponse? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestModel? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ElectronToolCallType? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ElectronToolCallFunction? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ElectronToolCall? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ElectronMessage? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ElectronToolCall>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestStreamOptions? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestToolChoice0? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestToolChoiceOneOf1Type? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestToolChoiceOneOf1Function? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestToolChoice1? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestToolChoice? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestResponseFormatType? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestResponseFormat? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequestStop? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionRequest? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ElectronMessage>? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionObject? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChoicesItemsFinishReason? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChoicesItems? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsagePromptTokensDetails? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.Usage? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletion? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChoicesItems>? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ErrorErrorDetailsItems? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ErrorError? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ErrorErrorDetailsItems>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.Error? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseBucket? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseTts? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseStt? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseSlm? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseS2S? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponseModels? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageSummaryResponse? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.DateTime>? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1AnalyticsUsageSummaryGetResponsesContentApplicationJsonSchemaErrors? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageSummaryRequestBadRequestError? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageSummaryRequestUnauthorizedError? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageSummaryRequestTooManyRequestsError? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageSummaryRequestInternalServerError? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageBreakdownResponseRowsItemsProduct? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageBreakdownResponseRowsItems? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.UsageBreakdownResponse? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.UsageBreakdownResponseRowsItems>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.WavesV1AnalyticsUsageBreakdownGetResponsesContentApplicationJsonSchemaErrors? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageBreakdownRequestBadRequestError? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageBreakdownRequestUnauthorizedError? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageBreakdownRequestTooManyRequestsError? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.GetUsageBreakdownRequestInternalServerError? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.TranscriptionUrlRequest? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChunkDeltaToolCallFunction? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChunkDeltaToolCall? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChunkDelta? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChunkDeltaToolCall>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChunkChoice? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.ChatCompletionChunk? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChunkChoice>? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SmallestAI.CreateVoiceCloneRequest? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SmallestAI.PronunciationDict>? Type152 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ValidationErrorResponseErrorsItems>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.PronunciationItem>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ErrorResponseDetailsItems>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.Word>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.Utterance>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.SttErrorResponseErrorsOneOf0Items>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ElectronToolCall>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ElectronMessage>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChoicesItems>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ErrorErrorDetailsItems>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.DateTime>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.UsageBreakdownResponseRowsItems>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChunkDeltaToolCall>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChunkChoice>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SmallestAI.PronunciationDict>? ListType21 { get; set; }
    }
}

#nullable enable

namespace SmallestAI
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::SmallestAI.JsonConverters.AccessTokenResponseTokenTypeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.AccessTokenResponseTokenTypeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ValidationErrorResponseStatusJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ValidationErrorResponseStatusNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1TtsPostParametersXExpireContentJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1TtsPostParametersXExpireContentNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestModelJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestModelNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestSampleRateJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestSampleRateNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestLanguageJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestLanguageNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestNumberPronunciationLanguageJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestNumberPronunciationLanguageNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestDateFormatJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestDateFormatNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestContentFilterActionJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestContentFilterActionNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestOutputFormatJsonConverter),

            typeof(global::SmallestAI.JsonConverters.TtsRequestOutputFormatNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1TtsLivePostParametersXExpireContentJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1TtsLivePostParametersXExpireContentNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1ModelGetVoicesGetParametersModelJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1ModelGetVoicesGetParametersModelNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguageJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguageNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModelJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModelNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataStatusJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataStatusNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaErrorCodeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaErrorCodeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsStatusJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsStatusNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsCloningTypeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsCloningTypeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersModelJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersModelNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersLanguageJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersLanguageNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersWordTimestampsJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersWordTimestampsNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersDiarizeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersDiarizeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersWebhookMethodJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersWebhookMethodNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersRedactPiiJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersRedactPiiNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersRedactPciJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersRedactPciNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersEmotionDetectionJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersEmotionDetectionNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersGenderDetectionJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersGenderDetectionNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersXExpireContentJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1SttPostParametersXExpireContentNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.SttErrorResponseStatusJsonConverter),

            typeof(global::SmallestAI.JsonConverters.SttErrorResponseStatusNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1ChatCompletionsPostParametersXExpireContentJsonConverter),

            typeof(global::SmallestAI.JsonConverters.WavesV1ChatCompletionsPostParametersXExpireContentNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestModelJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestModelNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ElectronToolCallTypeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ElectronToolCallTypeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestToolChoice0JsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestToolChoice0NullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestToolChoiceOneOf1TypeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestToolChoiceOneOf1TypeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestResponseFormatTypeJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestResponseFormatTypeNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionObjectJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionObjectNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionChoicesItemsFinishReasonJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionChoicesItemsFinishReasonNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageSummaryResponseBucketJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageSummaryResponseBucketNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsProductJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsProductNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsUsageUnitJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UsageBreakdownResponseRowsItemsUsageUnitNullableJsonConverter),

            typeof(global::SmallestAI.JsonConverters.SpeechToTextTranscribeResponse200JsonConverter),

            typeof(global::SmallestAI.JsonConverters.SttErrorResponseErrorsJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestToolChoiceJsonConverter),

            typeof(global::SmallestAI.JsonConverters.ChatCompletionRequestStopJsonConverter),

            typeof(global::SmallestAI.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreateAccessTokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.AccessTokenResponseTokenType), TypeInfoPropertyName = "AccessTokenResponseTokenType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.AccessTokenResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ValidationErrorResponseStatus), TypeInfoPropertyName = "ValidationErrorResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ValidationErrorResponseErrorsItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ValidationErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ValidationErrorResponseErrorsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SimpleErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1TtsPostParametersXExpireContent), TypeInfoPropertyName = "WavesV1TtsPostParametersXExpireContent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestModel), TypeInfoPropertyName = "TtsRequestModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestSampleRate), TypeInfoPropertyName = "TtsRequestSampleRate2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestLanguage), TypeInfoPropertyName = "TtsRequestLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestNumberPronunciationLanguage), TypeInfoPropertyName = "TtsRequestNumberPronunciationLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestDateFormat), TypeInfoPropertyName = "TtsRequestDateFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestContentFilterAction), TypeInfoPropertyName = "TtsRequestContentFilterAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestContentFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequestOutputFormat), TypeInfoPropertyName = "TtsRequestOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TtsError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1TtsLivePostParametersXExpireContent), TypeInfoPropertyName = "WavesV1TtsLivePostParametersXExpireContent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1ModelGetVoicesGetParametersModel), TypeInfoPropertyName = "WavesV1ModelGetVoicesGetParametersModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItemsTags))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.VoicesGetWavesVoicesResponse200))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetWavesVoicesRequestBadRequestError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetWavesVoicesRequestUnauthorizedError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetWavesVoicesRequestInternalServerError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage), TypeInfoPropertyName = "WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel), TypeInfoPropertyName = "WavesV1VoiceCloningPostRequestBodyContentMultipartFormDataSchemaModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataStatus), TypeInfoPropertyName = "WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.VoiceCloningCreateVoiceCloneResponse200))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreateVoiceCloneRequestBadRequestError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreateVoiceCloneRequestUnauthorizedError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaErrorCode), TypeInfoPropertyName = "WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreateVoiceCloneRequestInternalServerError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsStatus), TypeInfoPropertyName = "WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsCloningType), TypeInfoPropertyName = "WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItemsCloningType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.VoiceCloningListVoiceClonesResponse200))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.PronunciationItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.PronunciationDict))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.PronunciationItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ErrorResponseDetailsItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ErrorResponseDetailsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreatePronunciationDictRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UpdatePronunciationDictRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UpdatePronunciationDictResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.DeletePronunciationDictRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.DeletePronunciationDictResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersModel), TypeInfoPropertyName = "WavesV1SttPostParametersModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersLanguage), TypeInfoPropertyName = "WavesV1SttPostParametersLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersWordTimestamps), TypeInfoPropertyName = "WavesV1SttPostParametersWordTimestamps2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersDiarize), TypeInfoPropertyName = "WavesV1SttPostParametersDiarize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersWebhookMethod), TypeInfoPropertyName = "WavesV1SttPostParametersWebhookMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersRedactPii), TypeInfoPropertyName = "WavesV1SttPostParametersRedactPii2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersRedactPci), TypeInfoPropertyName = "WavesV1SttPostParametersRedactPci2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersEmotionDetection), TypeInfoPropertyName = "WavesV1SttPostParametersEmotionDetection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersGenderDetection), TypeInfoPropertyName = "WavesV1SttPostParametersGenderDetection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1SttPostParametersXExpireContent), TypeInfoPropertyName = "WavesV1SttPostParametersXExpireContent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.Word))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.Utterance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TranscriptionResponseMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TranscriptionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.Word>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.Utterance>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.AsyncAccepted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SpeechToTextTranscribeResponse200), TypeInfoPropertyName = "SpeechToTextTranscribeResponse2002")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SttErrorResponseStatus), TypeInfoPropertyName = "SttErrorResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SttErrorResponseErrorsOneOf0Items))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.SttErrorResponseErrorsOneOf0Items>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SttErrorResponseErrors), TypeInfoPropertyName = "SttErrorResponseErrors2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.SttErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1ChatCompletionsPostParametersXExpireContent), TypeInfoPropertyName = "WavesV1ChatCompletionsPostParametersXExpireContent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestModel), TypeInfoPropertyName = "ChatCompletionRequestModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ElectronToolCallType), TypeInfoPropertyName = "ElectronToolCallType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ElectronToolCallFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ElectronToolCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ElectronMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ElectronToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestStreamOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestToolChoice0), TypeInfoPropertyName = "ChatCompletionRequestToolChoice02")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestToolChoiceOneOf1Type), TypeInfoPropertyName = "ChatCompletionRequestToolChoiceOneOf1Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestToolChoiceOneOf1Function))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestToolChoice1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestToolChoice), TypeInfoPropertyName = "ChatCompletionRequestToolChoice2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestResponseFormatType), TypeInfoPropertyName = "ChatCompletionRequestResponseFormatType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestResponseFormat))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequestStop), TypeInfoPropertyName = "ChatCompletionRequestStop2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ElectronMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionObject), TypeInfoPropertyName = "ChatCompletionObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChoicesItemsFinishReason), TypeInfoPropertyName = "ChatCompletionChoicesItemsFinishReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChoicesItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsagePromptTokensDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.Usage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChoicesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ErrorErrorDetailsItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ErrorErrorDetailsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseBucket), TypeInfoPropertyName = "UsageSummaryResponseBucket2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseTts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseStt))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseSlm))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseS2S))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponseModels))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageSummaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, double>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1AnalyticsUsageSummaryGetResponsesContentApplicationJsonSchemaErrors))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageSummaryRequestBadRequestError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageSummaryRequestUnauthorizedError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageSummaryRequestTooManyRequestsError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageSummaryRequestInternalServerError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageBreakdownResponseRowsItemsProduct), TypeInfoPropertyName = "UsageBreakdownResponseRowsItemsProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageBreakdownResponseRowsItemsUsageUnit), TypeInfoPropertyName = "UsageBreakdownResponseRowsItemsUsageUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageBreakdownResponseRowsItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.UsageBreakdownResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.UsageBreakdownResponseRowsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.WavesV1AnalyticsUsageBreakdownGetResponsesContentApplicationJsonSchemaErrors))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageBreakdownRequestBadRequestError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageBreakdownRequestUnauthorizedError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageBreakdownRequestTooManyRequestsError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.GetUsageBreakdownRequestInternalServerError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.TranscriptionUrlRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChunkDeltaToolCallFunction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChunkDeltaToolCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChunkDelta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChunkDeltaToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChunkChoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.ChatCompletionChunk))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.ChatCompletionChunkChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::SmallestAI.CreateVoiceCloneRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::SmallestAI.PronunciationDict>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ValidationErrorResponseErrorsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.WavesV1ModelGetVoicesGetResponsesContentApplicationJsonSchemaVoicesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.WavesV1VoiceCloningPostResponsesContentApplicationJsonSchemaDataSamplesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.WavesV1VoiceCloningGetResponsesContentApplicationJsonSchemaDataItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.PronunciationItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ErrorResponseDetailsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.Word>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.Utterance>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.SttErrorResponseErrorsOneOf0Items>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ElectronToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ElectronMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChoicesItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ErrorErrorDetailsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.UsageBreakdownResponseRowsItems>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChunkDeltaToolCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.ChatCompletionChunkChoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::SmallestAI.PronunciationDict>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}
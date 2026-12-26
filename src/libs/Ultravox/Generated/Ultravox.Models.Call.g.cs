
#nullable enable

namespace Ultravox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Call
    {
        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("callId")]
        public global::System.Guid CallId { get; set; } = default!;

        /// <summary>
        /// The version of the client that joined this call.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientVersion")]
        public string? ClientVersion { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        public global::System.DateTime Created { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joined")]
        public global::System.DateTime? Joined { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended")]
        public global::System.DateTime? Ended { get; set; }

        /// <summary>
        /// The reason the call ended.<br/>
        /// * `unjoined` - Client never joined<br/>
        /// * `hangup` - Client hung up<br/>
        /// * `agent_hangup` - Agent hung up<br/>
        /// * `timeout` - Call timed out<br/>
        /// * `connection_error` - Connection error<br/>
        /// * `system_error` - System error<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endReason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.OneOfJsonConverter<global::Ultravox.EndReasonEnum?, global::Ultravox.NullEnum?>))]
        public global::Ultravox.OneOf<global::Ultravox.EndReasonEnum?, global::Ultravox.NullEnum?>? EndReason { get; set; }

        /// <summary>
        /// The number of warning events recorded for the call.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("warningEventCount")]
        public int WarningEventCount { get; set; } = default!;

        /// <summary>
        /// The number of error events recorded for the call.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("errorEventCount")]
        public int ErrorEventCount { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billedDuration")]
        public string? BilledDuration { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billedSideInputTokens")]
        public int? BilledSideInputTokens { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billedSideOutputTokens")]
        public int? BilledSideOutputTokens { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.BillingStatusEnumJsonConverter))]
        public global::Ultravox.BillingStatusEnum BillingStatus { get; set; } = default!;

        /// <summary>
        /// Who was supposed to talk first when the call started. Typically set to FIRST_SPEAKER_USER for outgoing calls and left as the default (FIRST_SPEAKER_AGENT) otherwise.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSpeaker")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.FirstSpeakerEnumJsonConverter))]
        public global::Ultravox.FirstSpeakerEnum FirstSpeaker { get; set; } = default!;

        /// <summary>
        /// Settings for the initial message to get the call started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSpeakerSettings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ultravox.UltravoxV1FirstSpeakerSettings FirstSpeakerSettings { get; set; }

        /// <summary>
        /// Messages spoken by the agent when the user is inactive for the specified duration. Durations are cumulative, so a message m &gt; 1 with duration 30s will be spoken 30 seconds after message m-1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inactivityMessages")]
        public global::System.Collections.Generic.IList<global::Ultravox.UltravoxV1TimedMessage>? InactivityMessages { get; set; }

        /// <summary>
        /// The medium used initially by the agent. May later be changed by the client.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("initialOutputMedium")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.InitialOutputMediumEnumJsonConverter))]
        public global::Ultravox.InitialOutputMediumEnum InitialOutputMedium { get; set; } = default!;

        /// <summary>
        /// The mediums the call may use for both user input and agent output. Null allows every medium.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mediumRestriction")]
        public global::Ultravox.CallMediumRestriction? MediumRestriction { get; set; }

        /// <summary>
        /// Default Value: 30s
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinTimeout")]
        public string? JoinTimeout { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinUrl")]
        public string? JoinUrl { get; set; }

        /// <summary>
        /// BCP47 language code that may be used to guide speech recognition.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languageHint")]
        public string? LanguageHint { get; set; }

        /// <summary>
        /// Settings that guide speech recognition of the user's speech.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcriptionSettings")]
        public global::Ultravox.UltravoxV1TranscriptionSettings? TranscriptionSettings { get; set; }

        /// <summary>
        /// Default Value: 3600s
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxDuration")]
        public string? MaxDuration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("medium")]
        public global::Ultravox.UltravoxV1CallMedium? Medium { get; set; }

        /// <summary>
        /// Default Value: ultravox-v0.7
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Models, besides the call's own, that the call's threads may use.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("additionalModels")]
        public global::System.Collections.Generic.IList<string> AdditionalModels { get; set; } = default!;

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recordingEnabled")]
        public bool? RecordingEnabled { get; set; }

        /// <summary>
        /// The retention policy for the call's data after it ends.<br/>
        /// * `retain` - Retain indefinitely<br/>
        /// * `auto_delete` - Auto-delete after billing<br/>
        /// * `zdr` - Zero data retention
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retentionPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.OneOfJsonConverter<global::Ultravox.RetentionPolicyEnum?, global::Ultravox.NullEnum?>))]
        public global::Ultravox.OneOf<global::Ultravox.RetentionPolicyEnum?, global::Ultravox.NullEnum?>? RetentionPolicy { get; set; }

        /// <summary>
        /// The admission preference requested for the call, if any.<br/>
        /// * `priority` - Prioritize this call as much as possible<br/>
        /// * `lowest_cost` - Run this call as inexpensively as possible<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("admissionPreference")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.OneOfJsonConverter<global::Ultravox.AdmissionPreferenceEnum?, global::Ultravox.NullEnum?>))]
        public global::Ultravox.OneOf<global::Ultravox.AdmissionPreferenceEnum?, global::Ultravox.NullEnum?>? AdmissionPreference { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("systemPrompt")]
        public string? SystemPrompt { get; set; }

        /// <summary>
        /// Default Value: 0.0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeExceededMessage")]
        public string? TimeExceededMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        public string? Voice { get; set; }

        /// <summary>
        /// A voice not known to Ultravox Realtime that can nonetheless be used for a call.<br/>
        ///  Such voices are significantly less validated than normal voices and you'll be<br/>
        ///  responsible for your own TTS-related errors.<br/>
        ///  Exactly one field must be set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalVoice")]
        public global::Ultravox.UltravoxV1ExternalVoice? ExternalVoice { get; set; }

        /// <summary>
        /// Overrides for the selected voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceOverrides")]
        public global::Ultravox.UltravoxV1ExternalVoice? VoiceOverrides { get; set; }

        /// <summary>
        /// VAD settings for the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vadSettings")]
        public global::Ultravox.UltravoxV1VadSettings? VadSettings { get; set; }

        /// <summary>
        /// A short summary of the call.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shortSummary")]
        public string? ShortSummary { get; set; }

        /// <summary>
        /// A summary of the call.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public string? Summary { get; set; }

        /// <summary>
        /// The agent used for this call.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::Ultravox.AgentBasic Agent { get; set; } = default!;

        /// <summary>
        /// The ID of the agent used for this call.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentId")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Experimental settings for the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimentalSettings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object ExperimentalSettings { get; set; }

        /// <summary>
        /// Optional metadata key-value pairs to associate with the call. All values must be strings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The initial state of the call which is readable/writable by tools.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initialState")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object InitialState { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestContext")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object RequestContext { get; set; }

        /// <summary>
        /// Settings for exchanging data messages with an additional participant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataConnectionConfig")]
        public global::Ultravox.UltravoxV1DataConnectionConfig? DataConnectionConfig { get; set; }

        /// <summary>
        /// Callbacks configuration for the call. Their secrets may be left out of responses to API keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callbacks")]
        public global::Ultravox.UltravoxV1Callbacks? Callbacks { get; set; }

        /// <summary>
        /// SIP details for the call, if applicable.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sipDetails")]
        public global::Ultravox.CallSipDetails? SipDetails { get; set; }

        /// <summary>
        /// Background audio played behind the agent's voice during the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backgroundAudio")]
        public global::Ultravox.UltravoxV1BackgroundAudio? BackgroundAudio { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Call" /> class.
        /// </summary>
        /// <param name="firstSpeakerSettings">
        /// Settings for the initial message to get the call started.
        /// </param>
        /// <param name="experimentalSettings">
        /// Experimental settings for the call.
        /// </param>
        /// <param name="metadata">
        /// Optional metadata key-value pairs to associate with the call. All values must be strings.
        /// </param>
        /// <param name="initialState">
        /// The initial state of the call which is readable/writable by tools.
        /// </param>
        /// <param name="requestContext"></param>
        /// <param name="clientVersion">
        /// The version of the client that joined this call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="joined">
        /// Included only in responses
        /// </param>
        /// <param name="ended">
        /// Included only in responses
        /// </param>
        /// <param name="endReason">
        /// The reason the call ended.<br/>
        /// * `unjoined` - Client never joined<br/>
        /// * `hangup` - Client hung up<br/>
        /// * `agent_hangup` - Agent hung up<br/>
        /// * `timeout` - Call timed out<br/>
        /// * `connection_error` - Connection error<br/>
        /// * `system_error` - System error<br/>
        /// Included only in responses
        /// </param>
        /// <param name="billedDuration">
        /// Included only in responses
        /// </param>
        /// <param name="billedSideInputTokens">
        /// Included only in responses
        /// </param>
        /// <param name="billedSideOutputTokens">
        /// Included only in responses
        /// </param>
        /// <param name="inactivityMessages">
        /// Messages spoken by the agent when the user is inactive for the specified duration. Durations are cumulative, so a message m &gt; 1 with duration 30s will be spoken 30 seconds after message m-1.
        /// </param>
        /// <param name="mediumRestriction">
        /// The mediums the call may use for both user input and agent output. Null allows every medium.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="joinTimeout">
        /// Default Value: 30s
        /// </param>
        /// <param name="joinUrl">
        /// Included only in responses
        /// </param>
        /// <param name="languageHint">
        /// BCP47 language code that may be used to guide speech recognition.
        /// </param>
        /// <param name="transcriptionSettings">
        /// Settings that guide speech recognition of the user's speech.
        /// </param>
        /// <param name="maxDuration">
        /// Default Value: 3600s
        /// </param>
        /// <param name="medium"></param>
        /// <param name="model">
        /// Default Value: ultravox-v0.7
        /// </param>
        /// <param name="recordingEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="retentionPolicy">
        /// The retention policy for the call's data after it ends.<br/>
        /// * `retain` - Retain indefinitely<br/>
        /// * `auto_delete` - Auto-delete after billing<br/>
        /// * `zdr` - Zero data retention
        /// </param>
        /// <param name="admissionPreference">
        /// The admission preference requested for the call, if any.<br/>
        /// * `priority` - Prioritize this call as much as possible<br/>
        /// * `lowest_cost` - Run this call as inexpensively as possible<br/>
        /// Included only in responses
        /// </param>
        /// <param name="systemPrompt"></param>
        /// <param name="temperature">
        /// Default Value: 0.0
        /// </param>
        /// <param name="timeExceededMessage"></param>
        /// <param name="voice"></param>
        /// <param name="externalVoice">
        /// A voice not known to Ultravox Realtime that can nonetheless be used for a call.<br/>
        ///  Such voices are significantly less validated than normal voices and you'll be<br/>
        ///  responsible for your own TTS-related errors.<br/>
        ///  Exactly one field must be set.
        /// </param>
        /// <param name="voiceOverrides">
        /// Overrides for the selected voice.
        /// </param>
        /// <param name="vadSettings">
        /// VAD settings for the call.
        /// </param>
        /// <param name="shortSummary">
        /// A short summary of the call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="summary">
        /// A summary of the call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="agentId">
        /// The ID of the agent used for this call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="dataConnectionConfig">
        /// Settings for exchanging data messages with an additional participant.
        /// </param>
        /// <param name="callbacks">
        /// Callbacks configuration for the call. Their secrets may be left out of responses to API keys.
        /// </param>
        /// <param name="sipDetails">
        /// SIP details for the call, if applicable.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="backgroundAudio">
        /// Background audio played behind the agent's voice during the call.
        /// </param>
        /// <param name="callId">
        /// Included only in responses
        /// </param>
        /// <param name="created">
        /// Included only in responses
        /// </param>
        /// <param name="warningEventCount">
        /// The number of warning events recorded for the call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="errorEventCount">
        /// The number of error events recorded for the call.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="billingStatus">
        /// Included only in responses
        /// </param>
        /// <param name="initialOutputMedium">
        /// The medium used initially by the agent. May later be changed by the client.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="additionalModels">
        /// Models, besides the call's own, that the call's threads may use.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="agent">
        /// The agent used for this call.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Call(
            global::Ultravox.UltravoxV1FirstSpeakerSettings firstSpeakerSettings,
            object experimentalSettings,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            object initialState,
            object requestContext,
            string? clientVersion,
            global::System.DateTime? joined,
            global::System.DateTime? ended,
            global::Ultravox.OneOf<global::Ultravox.EndReasonEnum?, global::Ultravox.NullEnum?>? endReason,
            string? billedDuration,
            int? billedSideInputTokens,
            int? billedSideOutputTokens,
            global::System.Collections.Generic.IList<global::Ultravox.UltravoxV1TimedMessage>? inactivityMessages,
            global::Ultravox.CallMediumRestriction? mediumRestriction,
            string? joinTimeout,
            string? joinUrl,
            string? languageHint,
            global::Ultravox.UltravoxV1TranscriptionSettings? transcriptionSettings,
            string? maxDuration,
            global::Ultravox.UltravoxV1CallMedium? medium,
            string? model,
            bool? recordingEnabled,
            global::Ultravox.OneOf<global::Ultravox.RetentionPolicyEnum?, global::Ultravox.NullEnum?>? retentionPolicy,
            global::Ultravox.OneOf<global::Ultravox.AdmissionPreferenceEnum?, global::Ultravox.NullEnum?>? admissionPreference,
            string? systemPrompt,
            double? temperature,
            string? timeExceededMessage,
            string? voice,
            global::Ultravox.UltravoxV1ExternalVoice? externalVoice,
            global::Ultravox.UltravoxV1ExternalVoice? voiceOverrides,
            global::Ultravox.UltravoxV1VadSettings? vadSettings,
            string? shortSummary,
            string? summary,
            string? agentId,
            global::Ultravox.UltravoxV1DataConnectionConfig? dataConnectionConfig,
            global::Ultravox.UltravoxV1Callbacks? callbacks,
            global::Ultravox.CallSipDetails? sipDetails,
            global::Ultravox.UltravoxV1BackgroundAudio? backgroundAudio,
            global::System.Guid callId = default!,
            global::System.DateTime created = default!,
            int warningEventCount = default!,
            int errorEventCount = default!,
            global::Ultravox.BillingStatusEnum billingStatus = default!,
            global::Ultravox.InitialOutputMediumEnum initialOutputMedium = default!,
            global::System.Collections.Generic.IList<string> additionalModels = default!,
            global::Ultravox.AgentBasic agent = default!)
        {
            this.CallId = callId;
            this.ClientVersion = clientVersion;
            this.Created = created;
            this.Joined = joined;
            this.Ended = ended;
            this.EndReason = endReason;
            this.WarningEventCount = warningEventCount;
            this.ErrorEventCount = errorEventCount;
            this.BilledDuration = billedDuration;
            this.BilledSideInputTokens = billedSideInputTokens;
            this.BilledSideOutputTokens = billedSideOutputTokens;
            this.BillingStatus = billingStatus;
            this.FirstSpeakerSettings = firstSpeakerSettings ?? throw new global::System.ArgumentNullException(nameof(firstSpeakerSettings));
            this.InactivityMessages = inactivityMessages;
            this.InitialOutputMedium = initialOutputMedium;
            this.MediumRestriction = mediumRestriction;
            this.JoinTimeout = joinTimeout;
            this.JoinUrl = joinUrl;
            this.LanguageHint = languageHint;
            this.TranscriptionSettings = transcriptionSettings;
            this.MaxDuration = maxDuration;
            this.Medium = medium;
            this.Model = model;
            this.AdditionalModels = additionalModels;
            this.RecordingEnabled = recordingEnabled;
            this.RetentionPolicy = retentionPolicy;
            this.AdmissionPreference = admissionPreference;
            this.SystemPrompt = systemPrompt;
            this.Temperature = temperature;
            this.TimeExceededMessage = timeExceededMessage;
            this.Voice = voice;
            this.ExternalVoice = externalVoice;
            this.VoiceOverrides = voiceOverrides;
            this.VadSettings = vadSettings;
            this.ShortSummary = shortSummary;
            this.Summary = summary;
            this.Agent = agent;
            this.AgentId = agentId;
            this.ExperimentalSettings = experimentalSettings ?? throw new global::System.ArgumentNullException(nameof(experimentalSettings));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.InitialState = initialState ?? throw new global::System.ArgumentNullException(nameof(initialState));
            this.RequestContext = requestContext ?? throw new global::System.ArgumentNullException(nameof(requestContext));
            this.DataConnectionConfig = dataConnectionConfig;
            this.Callbacks = callbacks;
            this.SipDetails = sipDetails;
            this.BackgroundAudio = backgroundAudio;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Call" /> class.
        /// </summary>
        public Call()
        {
        }

    }
}
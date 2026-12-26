
#nullable enable

namespace Ultravox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Webhook
    {
        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhookId")]
        public global::System.Guid WebhookId { get; set; } = default!;

        /// <summary>
        /// If set, this webhook will be limited to calls with this agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentId")]
        public global::System.Guid? AgentId { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        public global::System.DateTime Created { get; set; } = default!;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Shared secrets used to sign requests. A strong secret is auto-generated if omitted when creating a webhook. May be left out of responses to API keys, except the response to the request that set it. Leave it out of an update to keep the stored value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        public global::System.Collections.Generic.IList<string>? Secrets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Ultravox.EventsEnum> Events { get; set; }

        /// <summary>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Ultravox.JsonConverters.WebhookStatusEnumJsonConverter))]
        public global::Ultravox.WebhookStatusEnum Status { get; set; } = default!;

        /// <summary>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastStatusChange")]
        public global::System.DateTime? LastStatusChange { get; set; }

        /// <summary>
        /// A list of recent failures for this webhook, if any.<br/>
        /// Included only in responses
        /// </summary>
        /// <default>default!</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("recentFailures")]
        public global::System.Collections.Generic.IList<global::Ultravox.WebhookFailure> RecentFailures { get; set; } = default!;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Webhook" /> class.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="events"></param>
        /// <param name="agentId">
        /// If set, this webhook will be limited to calls with this agent.
        /// </param>
        /// <param name="secrets">
        /// Shared secrets used to sign requests. A strong secret is auto-generated if omitted when creating a webhook. May be left out of responses to API keys, except the response to the request that set it. Leave it out of an update to keep the stored value.
        /// </param>
        /// <param name="lastStatusChange">
        /// Included only in responses
        /// </param>
        /// <param name="webhookId">
        /// Included only in responses
        /// </param>
        /// <param name="created">
        /// Included only in responses
        /// </param>
        /// <param name="status">
        /// Included only in responses
        /// </param>
        /// <param name="recentFailures">
        /// A list of recent failures for this webhook, if any.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Webhook(
            string url,
            global::System.Collections.Generic.IList<global::Ultravox.EventsEnum> events,
            global::System.Guid? agentId,
            global::System.Collections.Generic.IList<string>? secrets,
            global::System.DateTime? lastStatusChange,
            global::System.Guid webhookId = default!,
            global::System.DateTime created = default!,
            global::Ultravox.WebhookStatusEnum status = default!,
            global::System.Collections.Generic.IList<global::Ultravox.WebhookFailure> recentFailures = default!)
        {
            this.WebhookId = webhookId;
            this.AgentId = agentId;
            this.Created = created;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Secrets = secrets;
            this.Events = events ?? throw new global::System.ArgumentNullException(nameof(events));
            this.Status = status;
            this.LastStatusChange = lastStatusChange;
            this.RecentFailures = recentFailures;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Webhook" /> class.
        /// </summary>
        public Webhook()
        {
        }

    }
}
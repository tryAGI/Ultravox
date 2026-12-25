
#nullable enable

namespace Ultravox
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VoicePreview
    {
        /// <summary>
        /// The voice the definition was read from, if any. Its credentials are used where the definition has `&lt;redacted&gt;`.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voiceId")]
        public global::System.Guid? VoiceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// BCP47 language code for the primary language supported by this voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primaryLanguage")]
        public string? PrimaryLanguage { get; set; }

        /// <summary>
        /// A voice not known to Ultravox Realtime that can nonetheless be used for a call.<br/>
        ///  Such voices are significantly less validated than normal voices and you'll be<br/>
        ///  responsible for your own TTS-related errors.<br/>
        ///  Exactly one field must be set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Ultravox.UltravoxV1ExternalVoice Definition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VoicePreview" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="definition">
        /// A voice not known to Ultravox Realtime that can nonetheless be used for a call.<br/>
        ///  Such voices are significantly less validated than normal voices and you'll be<br/>
        ///  responsible for your own TTS-related errors.<br/>
        ///  Exactly one field must be set.
        /// </param>
        /// <param name="voiceId">
        /// The voice the definition was read from, if any. Its credentials are used where the definition has `&lt;redacted&gt;`.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="description"></param>
        /// <param name="primaryLanguage">
        /// BCP47 language code for the primary language supported by this voice.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoicePreview(
            string name,
            global::Ultravox.UltravoxV1ExternalVoice definition,
            global::System.Guid? voiceId,
            string? description,
            string? primaryLanguage)
        {
            this.VoiceId = voiceId;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.PrimaryLanguage = primaryLanguage;
            this.Definition = definition ?? throw new global::System.ArgumentNullException(nameof(definition));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoicePreview" /> class.
        /// </summary>
        public VoicePreview()
        {
        }

    }
}
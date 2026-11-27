using System.ComponentModel;
using Emby.Web.GenericEdit;

namespace Emby.Plugin.CriticAvg
{
    /// <summary>The weights presets of the Critic AVG server.</summary>
    public enum WeightsPreset
    {
        /// <summary>Balanced (recommended).</summary>
        [Description("Balanced · recommended")]
        Balanced,

        /// <summary>All sources have the same weight.</summary>
        [Description("All equal")]
        AllEqual,

        /// <summary>Professional critics weigh more.</summary>
        [Description("Critics")]
        Critics,

        /// <summary>Audience scores weigh more.</summary>
        [Description("Audience")]
        Audience,

        /// <summary>Letterboxd and MUBI weigh more.</summary>
        [Description("Cinephile")]
        Cinephile,

        /// <summary>Spanish sources weigh more.</summary>
        [Description("Spain")]
        Spain
    }

    /// <summary>Which Emby rating field holds the Critic AVG score.</summary>
    public enum SortField
    {
        /// <summary>Critic rating (0–100). Recommended.</summary>
        [Description("Critic Rating field · recommended")]
        CriticRating,

        /// <summary>Community rating (the star, 0–10).</summary>
        [Description("Community Rating field")]
        CommunityRating,

        /// <summary>Both fields.</summary>
        [Description("Both fields")]
        Both,

        /// <summary>Nothing is written; the fields get their own values back.</summary>
        [Description("None · don't sort by Critic AVG")]
        None
    }

    /// <summary>Settings. Emby builds the settings page from this class.</summary>
    public class PluginOptions : EditableOptionsBase
    {
        /// <inheritdoc />
        public override string EditorTitle => "Critic AVG";

        /// <inheritdoc />
        public override string EditorDescription =>
            "Dozens of critics. One clear score.\n"
            + "The plugin writes each film's Critic AVG score into a rating field. Then sort your library by that field.\n"
            + "The scores update every night at 04:00. To update them now: Scheduled Tasks → Critic AVG → Update Critic AVG scores → ▶.";

        /// <summary>Gets or sets the Critic AVG server address.</summary>
        [DisplayName("Critic AVG server address")]
        [Description("For example https://criticavg.serranof.workers.dev. Do not add #, a path or a / at the end.")]
        public string ServerUrl { get; set; } = "https://criticavg.serranof.workers.dev";

        /// <summary>Gets or sets the weights preset.</summary>
        [DisplayName("Weights · how the score is calculated")]
        [Description("The same presets as the Critic AVG website.")]
        public WeightsPreset Preset { get; set; } = WeightsPreset.Balanced;

        /// <summary>Gets or sets which field stores the score.</summary>
        [DisplayName("Emby field that stores Critic AVG, for sorting")]
        [Description("Emby can sort only by its own fields. The plugin writes the score into this field. "
            + "A field you stop using gets its own value back on the next run.")]
        public SortField TargetField { get; set; } = SortField.CriticRating;

        /// <summary>Gets or sets how many days a score is kept before it is fetched again.</summary>
        [DisplayName("Fetch a film's score again after (days)")]
        [Description("Scores change slowly. 7 days is enough.")]
        public int RefreshDays { get; set; } = 7;

        /// <summary>Gets or sets the most films fetched in one run.</summary>
        [DisplayName("Most films to fetch per run")]
        [Description("Keeps your Critic AVG server in its free daily limits. A large library is complete after some nights.")]
        public int MaxPerRun { get; set; } = 300;

        /// <summary>Gets the preset name the server understands.</summary>
        /// <returns>balanced, equal, critics, audience, cinephile or spain.</returns>
        public string PresetKey()
        {
            switch (Preset)
            {
                case WeightsPreset.AllEqual: return "equal";
                case WeightsPreset.Critics: return "critics";
                case WeightsPreset.Audience: return "audience";
                case WeightsPreset.Cinephile: return "cinephile";
                case WeightsPreset.Spain: return "spain";
                default: return "balanced";
            }
        }
    }
}

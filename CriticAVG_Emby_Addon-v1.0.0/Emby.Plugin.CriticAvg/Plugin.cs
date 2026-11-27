using System;
using System.IO;
using MediaBrowser.Common;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Drawing;

namespace Emby.Plugin.CriticAvg
{
    /// <summary>
    /// Critic AVG for Emby: writes the Critic AVG score (one weighted average of IMDb, TMDB, Trakt, Letterboxd,
    /// MUBI, Rotten Tomatoes, Metacritic and SensaCine) into each film's rating, so the library can be sorted by it.
    /// Emby builds the settings page from <see cref="PluginOptions"/>.
    /// </summary>
    public class Plugin : BasePluginSimpleUI<PluginOptions>, IHasThumbImage
    {
        /// <summary>The plugin's permanent ID. Never change it, or Emby treats it as a different plugin.</summary>
        public static readonly Guid PluginId = new Guid("cb9424df-81b9-4863-bc1c-8ca5b60f927a");

        /// <summary>Initializes a new instance of the <see cref="Plugin"/> class.</summary>
        /// <param name="applicationHost">Emby application host.</param>
        public Plugin(IApplicationHost applicationHost)
            : base(applicationHost)
        {
            Instance = this;
        }

        /// <summary>Gets the running plugin instance.</summary>
        public static Plugin Instance { get; private set; }

        /// <inheritdoc />
        public override string Name => "Critic AVG";

        /// <inheritdoc />
        public override Guid Id => PluginId;

        /// <inheritdoc />
        public override string Description =>
            "Dozens of critics. One clear score. Writes the Critic AVG score into each film's rating so you can sort your library by it.";

        /// <summary>Gets the current settings.</summary>
        public PluginOptions Options => GetOptions();

        /// <inheritdoc />
        public ImageFormat ThumbImageFormat => ImageFormat.Png;

        /// <inheritdoc />
        public Stream GetThumbImage()
        {
            return GetType().Assembly.GetManifestResourceStream(GetType().Namespace + ".thumb.png");
        }
    }
}

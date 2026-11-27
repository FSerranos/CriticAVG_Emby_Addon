using System;
using System.Collections.Generic;
using System.IO;
using MediaBrowser.Model.Serialization;

namespace Emby.Plugin.CriticAvg
{
    /// <summary>One film's last Critic AVG score and the film's own ratings.</summary>
    public sealed class ScoreEntry
    {
        /// <summary>Gets or sets the score out of 10.</summary>
        public double Score { get; set; }

        /// <summary>Gets or sets when it was fetched (UTC).</summary>
        public DateTime Updated { get; set; }

        /// <summary>Gets or sets the preset it was computed with.</summary>
        public string Preset { get; set; } = "balanced";

        /// <summary>Gets or sets the film's own community rating before Critic AVG replaced it.</summary>
        public float? OriginalCommunityRating { get; set; }

        /// <summary>Gets or sets the film's own critic rating before Critic AVG replaced it.</summary>
        public float? OriginalCriticRating { get; set; }

        /// <summary>Gets or sets the value Critic AVG last wrote into the community rating (null = none).</summary>
        public float? WrittenCommunityRating { get; set; }

        /// <summary>Gets or sets the value Critic AVG last wrote into the critic rating (null = none).</summary>
        public float? WrittenCriticRating { get; set; }
    }

    /// <summary>
    /// Keeps each film's score in a JSON file, so the server is only asked again after RefreshDays,
    /// and the score can be written again for free when a metadata refresh replaced it.
    /// </summary>
    public sealed class ScoreStore
    {
        /// <summary>Gets or sets the scores, keyed by Emby internal item id.</summary>
        public Dictionary<string, ScoreEntry> Entries { get; set; } = new Dictionary<string, ScoreEntry>(StringComparer.Ordinal);

        /// <summary>Loads the store, or returns an empty one when the file is missing or damaged.</summary>
        /// <param name="json">Emby JSON serializer.</param>
        /// <param name="path">File path.</param>
        /// <returns>The store.</returns>
        public static ScoreStore Load(IJsonSerializer json, string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var store = json.DeserializeFromString<ScoreStore>(File.ReadAllText(path));
                    if (store != null && store.Entries != null)
                    {
                        store.Entries = new Dictionary<string, ScoreEntry>(store.Entries, StringComparer.Ordinal);
                        return store;
                    }
                }
            }
            catch (Exception)
            {
                // A damaged file means every film is fetched again.
            }

            return new ScoreStore();
        }

        /// <summary>Saves the store through a temporary file.</summary>
        /// <param name="json">Emby JSON serializer.</param>
        /// <param name="path">File path.</param>
        public void Save(IJsonSerializer json, string path)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var tmp = path + ".tmp";
            File.WriteAllText(tmp, json.SerializeToString(this));
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.Move(tmp, path);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Logging;
using MediaBrowser.Model.Serialization;
using MediaBrowser.Model.Tasks;

namespace Emby.Plugin.CriticAvg
{
    /// <summary>
    /// Scheduled task (Scheduled Tasks → Critic AVG): gets each film's Critic AVG score and writes it into the
    /// rating field chosen in the settings. Runs every night at 04:00.
    /// </summary>
    public class UpdateScoresTask : IScheduledTask
    {
        private readonly ILibraryManager _libraryManager;
        private readonly IJsonSerializer _json;
        private readonly IApplicationPaths _paths;
        private readonly ILogger _logger;

        /// <summary>Initializes a new instance of the <see cref="UpdateScoresTask"/> class.</summary>
        /// <param name="libraryManager">Emby library.</param>
        /// <param name="json">Emby JSON serializer.</param>
        /// <param name="paths">Emby application paths.</param>
        /// <param name="logManager">Emby log manager.</param>
        public UpdateScoresTask(ILibraryManager libraryManager, IJsonSerializer json, IApplicationPaths paths, ILogManager logManager)
        {
            _libraryManager = libraryManager;
            _json = json;
            _paths = paths;
            _logger = logManager.GetLogger("Critic AVG");
        }

        /// <inheritdoc />
        public string Name => "Update Critic AVG scores";

        /// <inheritdoc />
        public string Key => "CriticAvgUpdateScores";

        /// <inheritdoc />
        public string Description => "Gets the Critic AVG score of each film and writes it into its rating.";

        /// <inheritdoc />
        public string Category => "Critic AVG";

        /// <inheritdoc />
        public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
        {
            return new[]
            {
                new TaskTriggerInfo
                {
                    Type = TaskTriggerInfo.TriggerDaily,
                    TimeOfDayTicks = TimeSpan.FromHours(4).Ticks
                }
            };
        }

        /// <inheritdoc />
        public async Task Execute(CancellationToken cancellationToken, IProgress<double> progress)
        {
            var plugin = Plugin.Instance ?? throw new InvalidOperationException("Critic AVG plugin is not loaded.");
            var options = plugin.Options;
            if (string.IsNullOrWhiteSpace(options.ServerUrl))
            {
                _logger.Warn("Critic AVG: {0}", "no server address set. Open Plugins → Critic AVG → Settings and enter it.");
                return;
            }

            var storePath = Path.Combine(_paths.PluginConfigurationsPath, "CriticAvg", "scores.json");
            var store = ScoreStore.Load(_json, storePath);

            var films = _libraryManager.GetItemList(new InternalItemsQuery
            {
                IncludeItemTypes = new[] { "Movie" },
                IsVirtualItem = false,
                Recursive = true
            });

            var preset = options.PresetKey();
            var refreshDays = Math.Max(1, options.RefreshDays);
            var maxPerRun = Math.Max(1, options.MaxPerRun);
            int fetched = 0, written = 0, failed = 0, done = 0;

            try
            {
                foreach (var film in films)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    done++;
                    progress.Report(100.0 * done / Math.Max(1, films.Length));

                    var key = film.InternalId.ToString(CultureInfo.InvariantCulture);
                    store.Entries.TryGetValue(key, out var entry);

                    var due = entry == null
                        || (DateTime.UtcNow - entry.Updated).TotalDays >= refreshDays
                        || !string.Equals(entry.Preset, preset, StringComparison.Ordinal);

                    if (due && fetched < maxPerRun)
                    {
                        var tmdb = film.GetProviderId(MetadataProviders.Tmdb);
                        var imdb = film.GetProviderId(MetadataProviders.Imdb);
                        if (!string.IsNullOrEmpty(tmdb) || !string.IsNullOrEmpty(imdb))
                        {
                            fetched++;
                            try
                            {
                                var result = await CriticAvgClient.GetScoreAsync(_json, options.ServerUrl, tmdb, imdb, preset, cancellationToken).ConfigureAwait(false);
                                if (result != null && result.score.HasValue)
                                {
                                    entry = new ScoreEntry
                                    {
                                        Score = result.score.Value,
                                        Updated = DateTime.UtcNow,
                                        Preset = preset,
                                        OriginalCommunityRating = entry?.OriginalCommunityRating,
                                        OriginalCriticRating = entry?.OriginalCriticRating,
                                        WrittenCommunityRating = entry?.WrittenCommunityRating,
                                        WrittenCriticRating = entry?.WrittenCriticRating
                                    };
                                    store.Entries[key] = entry;
                                }
                                else if (result != null && !string.IsNullOrEmpty(result.error))
                                {
                                    _logger.Info("Critic AVG: no score for {0}: {1}", film.Name, result.error);
                                }
                            }
                            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
                            {
                                failed++;
                                _logger.Warn("Critic AVG: could not fetch {0}: {1}", film.Name, ex.Message);
                            }

                            if (fetched % 25 == 0)
                            {
                                store.Save(_json, storePath);
                            }
                        }
                    }

                    if (entry != null && Apply(film, entry, options.TargetField))
                    {
                        _libraryManager.UpdateItem(film, film.GetParent(), ItemUpdateType.MetadataEdit);
                        written++;
                    }
                }
            }
            finally
            {
                store.Save(_json, storePath);
                _logger.Info(
                    "Critic AVG: {0} films checked, {1} scores fetched, {2} films updated, {3} failed.",
                    done,
                    fetched,
                    written,
                    failed);
            }

            progress.Report(100);
        }

        /// <summary>
        /// Writes the score into the chosen field(s), keeping each field's own value first, and gives the own value
        /// back to a field that is no longer chosen. Returns true when the film changed.
        /// </summary>
        private static bool Apply(BaseItem film, ScoreEntry entry, SortField target)
        {
            var writeCommunity = target == SortField.CommunityRating || target == SortField.Both;
            var writeCritic = target == SortField.CriticRating || target == SortField.Both;
            var changed = false;

            // Community rating (the star, out of 10).
            var ten = (float)Math.Round(entry.Score, 1);
            var community = film.CommunityRating;
            if (writeCommunity)
            {
                if (!Same(community, ten))
                {
                    if (!Same(community, entry.WrittenCommunityRating))
                    {
                        entry.OriginalCommunityRating = community;
                    }

                    film.CommunityRating = ten;
                    changed = true;
                }

                entry.WrittenCommunityRating = ten;
            }
            else if (entry.WrittenCommunityRating.HasValue)
            {
                if (Same(community, entry.WrittenCommunityRating))
                {
                    film.CommunityRating = entry.OriginalCommunityRating;
                    changed = true;
                }

                entry.WrittenCommunityRating = null;
            }

            // Critic rating (out of 100).
            var hundred = (float)Math.Round(entry.Score * 10);
            var critic = film.CriticRating;
            if (writeCritic)
            {
                if (!Same(critic, hundred))
                {
                    if (!Same(critic, entry.WrittenCriticRating))
                    {
                        entry.OriginalCriticRating = critic;
                    }

                    film.CriticRating = hundred;
                    changed = true;
                }

                entry.WrittenCriticRating = hundred;
            }
            else if (entry.WrittenCriticRating.HasValue)
            {
                if (Same(critic, entry.WrittenCriticRating))
                {
                    film.CriticRating = entry.OriginalCriticRating;
                    changed = true;
                }

                entry.WrittenCriticRating = null;
            }

            return changed;
        }

        /// <summary>Compares two ratings, allowing for float rounding.</summary>
        private static bool Same(float? a, float? b)
        {
            if (!a.HasValue)
            {
                return !b.HasValue;
            }

            return b.HasValue && Math.Abs(a.Value - b.Value) < 0.05f;
        }
    }
}

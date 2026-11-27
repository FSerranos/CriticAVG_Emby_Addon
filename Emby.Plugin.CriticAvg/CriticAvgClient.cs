using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Model.Serialization;

namespace Emby.Plugin.CriticAvg
{
    /// <summary>
    /// The part of the Critic AVG /api/score answer the plugin uses.
    /// Property names are lower case to match the server's JSON exactly.
    /// </summary>
    public sealed class CriticAvgScore
    {
#pragma warning disable SA1300, IDE1006 // lower-case names match the JSON
        /// <summary>Gets or sets the score out of 10, or null when no source had a score.</summary>
        public double? score { get; set; }

        /// <summary>Gets or sets the film title the server matched.</summary>
        public string title { get; set; }

        /// <summary>Gets or sets an error message, when the server could not score the film.</summary>
        public string error { get; set; }
#pragma warning restore SA1300, IDE1006
    }

    /// <summary>Talks to the Critic AVG server.</summary>
    public static class CriticAvgClient
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };

        /// <summary>Asks the server for one film's score, by TMDB id (preferred) or IMDb id.</summary>
        /// <param name="json">Emby JSON serializer.</param>
        /// <param name="serverUrl">Critic AVG server address.</param>
        /// <param name="tmdbId">TMDB id, or null.</param>
        /// <param name="imdbId">IMDb id (tt…), or null.</param>
        /// <param name="preset">Preset key.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The answer.</returns>
        public static async Task<CriticAvgScore> GetScoreAsync(
            IJsonSerializer json,
            string serverUrl,
            string tmdbId,
            string imdbId,
            string preset,
            CancellationToken cancellationToken)
        {
            var id = !string.IsNullOrEmpty(tmdbId)
                ? "tmdb=" + Uri.EscapeDataString(tmdbId)
                : "imdb=" + Uri.EscapeDataString(imdbId ?? string.Empty);
            var url = serverUrl.Trim().TrimEnd('/') + "/api/score?" + id + "&preset=" + preset;

            using (var response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false))
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException("Critic AVG server answered HTTP " + (int)response.StatusCode + " for " + url);
                }

                var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return json.DeserializeFromString<CriticAvgScore>(body);
            }
        }
    }
}

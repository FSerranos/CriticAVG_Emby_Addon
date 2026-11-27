<p align="center"><img src="assets/thumb.png" width="420" alt="Critic AVG"></p>

# Critic AVG for Emby

*Dozens of critics. One clear score.*

This plugin writes the **Critic AVG** score into each film in Emby. Then you can sort your film library by this score.

Critic AVG is one weighted average of IMDb, TMDB, Trakt, Letterboxd, MUBI, Rotten Tomatoes, Metacritic and SensaCine.

**Website:** [criticavg.serranof.workers.dev](https://criticavg.serranof.workers.dev)
**Jellyfin version:** [CriticAVG_Jellyfin_Addon](https://github.com/FSerranos/CriticAVG_Jellyfin_Addon)

---

## Contents

1. [What the plugin does](#1--what-the-plugin-does)
2. [Before you start](#2--before-you-start)
3. [Build the plugin on GitHub](#3--build-the-plugin-on-github)
4. [Install the plugin in Emby](#4--install-the-plugin-in-emby)
5. [Set the plugin](#5--set-the-plugin)
6. [Get the scores](#6--get-the-scores)
7. [Sort the library by Critic AVG](#7--sort-the-library-by-critic-avg)
8. [Update the plugin](#8--update-the-plugin)
9. [Troubleshooting](#9--troubleshooting)
10. [Files](#10--files)

---

## 1 · What the plugin does

- The plugin writes the score into an Emby rating field. Emby uses this field to sort the library.
- The plugin keeps the initial value of the field. If you stop using the field, the plugin puts the initial value back.
- The plugin gets new scores every night at 04:00.
- The plugin gets the score of each film again after 7 days.
- The plugin gets a maximum of 300 films each night. Thus, a library of 1,500 films is complete after 5 nights.

> **NOTE:** This version does not show a Critic AVG badge on the film page. Emby does not let plugins change its web pages. The score shows in the rating field that you select (the critic rating or the star).

**Emby versions**

| Emby Server | Plugin |
|---|---|
| 4.9.1 or newer (for example 4.10.2) | Yes |
| 4.8 or older | No. The plugin uses Emby SDK 4.9.1.90. |

---

## 2 · Before you start

You need these items:

- An Emby Server, version 4.9.1 or newer.
- Administrator access to the Emby dashboard.
- Access to the Emby server folders (to copy the plugin file).
- A Critic AVG server (Cloudflare worker), version 2026-11-10.1 or newer.
- A GitHub account.

**Make sure that the Critic AVG server is correct:**

1. Open this address in a web browser:

   ```
   https://criticavg.serranof.workers.dev/api/score?tmdb=693134
   ```

2. Make sure that you see `"original_title":"Dune: Part Two"` and a `"score"` value.

> **CAUTION:** Do not add `#` or other text to the server address. The text after `#` stays in the browser and does not go to the server.

---

## 3 · Build the plugin on GitHub

GitHub builds the plugin. You do not need .NET on your computer.

1. On GitHub, open the repository `CriticAVG_Emby_Addon`.
2. Click the **Actions** tab.
3. Click **Build and publish Critic AVG for Emby**.
4. Click **Run workflow**, then click the green **Run workflow** button.
5. Wait approximately 2 minutes.
6. Make sure that the job **Build and publish** has a green tick.

> **NOTE:** If the job has a red cross, click the job. Copy the error text. Send the error text to the developer.

The workflow publishes a **release** with the file `Emby.Plugin.CriticAvg.dll`.

---

## 4 · Install the plugin in Emby

Emby does not accept plugin repositories from other persons. Thus, you must copy the plugin file into the Emby `plugins` folder.

### 4.1 Download the plugin file

1. On GitHub, open the repository page.
2. On the right side, click **Releases**.
3. Click the newest release.
4. Download `Emby.Plugin.CriticAvg.dll`.

> **NOTE:** Download the `.dll` file from **Releases**. A file from the **Actions** page is in a zip file. If you use the Actions file, extract the zip first.

### 4.2 Find the Emby plugins folder

| Installation | Folder |
|---|---|
| Windows | `C:\Users\YOUR-USER\AppData\Roaming\Emby-Server\programdata\plugins` |
| Linux | `/var/lib/emby/plugins` |
| Docker | `/config/plugins` (in the folder that you mount as `/config`) |
| macOS | `~/.config/emby-server/plugins` |

> **NOTE:** If you cannot find the folder, go to the Emby **Dashboard**. The dashboard shows the **Program data** path. The `plugins` folder is in that path.

### 4.3 Copy the file

1. Stop Emby Server.
2. Copy `Emby.Plugin.CriticAvg.dll` into the `plugins` folder.
   - Do not make a subfolder. Emby reads the `.dll` files directly in `plugins`.
   - If an old `Emby.Plugin.CriticAvg.dll` is in the folder, replace it.
3. Start Emby Server.
4. Go to **Dashboard → Plugins**.
5. Make sure that **Critic AVG** is in the list, with the Critic AVG logo.

> **CAUTION:** Do not use a plugin file that was made for Jellyfin. Jellyfin plugins do not operate in Emby.

---

## 5 · Set the plugin

1. Go to **Dashboard → Plugins**.
2. Click **Critic AVG** (or click **⋮** → **Settings**).
3. Set these fields:

| Field | Value | Function |
|---|---|---|
| **Critic AVG server address** | `https://criticavg.serranof.workers.dev` | The address of your Critic AVG server. Do not add `#`, a path or a `/` at the end. |
| **Weights · how the score is calculated** | **Balanced · recommended** | The weight of each source in the average. These are the same presets as the Critic AVG website. |
| **Emby field that stores Critic AVG, for sorting** | **Critic Rating field · recommended** | Emby can sort only by its own fields. The plugin writes the score into this field. |
| **Fetch a film's score again after (days)** | `7` | The number of days before the plugin gets a new score. |
| **Most films to fetch per run** | `300` | The maximum number of films for each run. This value keeps the server in the free daily limit. |

4. Click **Save**.

---

## 6 · Get the scores

The plugin gets the scores every night at 04:00. To get the scores now, do these steps:

1. Go to **Dashboard**.
2. In the left menu, click **Scheduled Tasks**.
3. Find the **Critic AVG** group.
4. Click **▶** next to **Update Critic AVG scores**.
5. Wait until the task is complete.
6. Open a film page.
7. Make sure that the critic rating (or the star) shows the Critic AVG score.

> **NOTE:** **Critic Rating field** shows the score out of 100. For example, a score of 8.2 shows as 82.

---

## 7 · Sort the library by Critic AVG

1. Open your film library.
2. Click the **sort** button.
3. Click **Critic Rating**.
4. Select **Descending** to show the best films first.

> **NOTE:** If you selected **Community Rating field** in step 5, click **Community Rating**.

---

## 8 · Update the plugin

Do these steps for each new version:

1. On GitHub, open the file `.github/workflows/publish.yml`.
2. Click the pencil icon to edit the file.
3. Find the line `PLUGIN_VERSION: "1.0.0"`.
4. Increase the number. For example, change `"1.0.0"` to `"1.1.0"`.
5. Click **Commit changes**.
6. Do the steps in [section 3](#3--build-the-plugin-on-github).
7. Do the steps in [section 4](#4--install-the-plugin-in-emby).

> **CAUTION:** Edit only the file in the `.github/workflows` folder. GitHub does not use a `publish.yml` file in other folders.

---

## 9 · Troubleshooting

### 9.1 Critic AVG is not in the plugin list

1. Make sure that `Emby.Plugin.CriticAvg.dll` is directly in the `plugins` folder, not in a subfolder.
2. Make sure that your Emby Server version is 4.9.1 or newer.
3. Restart Emby Server.
4. Go to **Dashboard → Logs**. Open the newest server log.
5. Search for `CriticAvg`. Send the error lines to the developer.

### 9.2 The task gets no scores

1. Go to **Dashboard → Logs**.
2. Open the newest server log.
3. Search for `Critic AVG:`.
4. Read the lines:
   - `no server address set`: do [section 5](#5--set-the-plugin).
   - `could not fetch`: make sure that the Critic AVG server is correct (see [section 2](#2--before-you-start)).
   - `X films checked, Y scores fetched`: the task is correct.

### 9.3 A film has no score

- The film must have a TMDB id or an IMDb id. Open the film, click **Edit metadata** and look at **External IDs**.
- If the library has more than 300 films, some films get a score on the subsequent nights.

### 9.4 A metadata refresh replaced the score

This is normal. The plugin writes the score again on its next run. It does not ask the server again.

### 9.5 Remove the plugin

1. Go to **Dashboard → Plugins → Critic AVG → Settings**.
2. Set **Emby field that stores Critic AVG, for sorting** to **None**.
3. Click **Save**.
4. Do the steps in [section 6](#6--get-the-scores). The plugin puts the initial ratings back.
5. Stop Emby Server.
6. Remove `Emby.Plugin.CriticAvg.dll` from the `plugins` folder.
7. Start Emby Server.

---

## 10 · Files

| File | Function |
|---|---|
| `Emby.Plugin.CriticAvg/Plugin.cs` | The plugin, its logo and its settings |
| `Emby.Plugin.CriticAvg/PluginOptions.cs` | The settings. Emby makes the settings page from this file. |
| `Emby.Plugin.CriticAvg/UpdateScoresTask.cs` | The nightly task. It gets the scores and writes the rating field. |
| `Emby.Plugin.CriticAvg/CriticAvgClient.cs` | Connects to the Critic AVG server (`/api/score`) |
| `Emby.Plugin.CriticAvg/ScoreStore.cs` | Keeps the scores and the initial ratings (`plugins/configurations/CriticAvg/scores.json`) |
| `Emby.Plugin.CriticAvg/thumb.png` | The logo in the Emby plugin list |
| `.github/workflows/publish.yml` | Builds the plugin and publishes the release |
| `assets/` | Logo files |

**Plugin ID:** `cb9424df-81b9-4863-bc1c-8ca5b60f927a`

> **CAUTION:** Do not change the plugin ID. If you change it, Emby sees a different plugin.

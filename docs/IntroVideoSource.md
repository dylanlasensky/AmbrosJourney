# Current intro and outro sources

Updated 29 November 2026. The selected movies are the teammate-approved replacements committed to main: the screen-off intro in c44b409 (merged in PR29), and the revised outro in dd6d621. Their bytes were checked against those commits before exporting.

| Movie | Source commit | Duration | Resolution | SHA-256 |
| --- | --- | --- | --- | --- |
| Intro | `c44b409` | 30.000000 s | 1280×720 | `5802ac701352ce37d2ff53ab367eb9f04db7524ed53727382cb3c5e4acc3503f` |
| Outro | `dd6d621` | 16.766667 s | 1920×1080 | `94d1e73dd4db0325416dce84d6f14c6475d6834e1595cb171dcc73308d32bf37` |

Both movies remain under `capstone/Assets/Journey/Resources/Journey/`. Their existing Unity metadata and loading paths are preserved. Native playback loads the Resources clips; `JourneyWebVideoBuild` copies the original MP4 bytes to `StreamingAssets/JourneyVideos` for URL-based browser playback. `JourneyWebBuild` verifies that the exported movies match these selected source files. `tests/check_assets.py` checks their recorded identities.

Earlier history: the November 22 correction restored the original 40-second PR18 intro after an unintended older replacement. Those earlier movie hashes are historical and are superseded by the explicitly approved November 29 replacements above. A future intentional replacement must update this provenance and the source-identity check together.

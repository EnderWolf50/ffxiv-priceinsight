# PriceInsight Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Kouzukii/ffxiv-priceinsight> (remote `upstream`, default branch `main`). The fork is <https://github.com/EnderWolf50/ffxiv-priceinsight> (remote `origin`), default branch `api13`.
- Base: `3c1c16d756859395b58f583f97e251135bbccda8` ("Update for Dalamud 13 and FFXIV 7.3", 2025-08-07). At this commit `PriceInsight.csproj` uses `Dalamud.NET.Sdk/13.0.0` and `Version` `2.11.3.0`.
- Evidence: the next upstream commit, `03de8e2ea3fd4e43530563241bede06a2691b70b` ("Update to Dalamud 14 and FFXIV 7.4", 2025-12-20), moves `Dalamud.NET.Sdk` from `13.0.0` to `14.0.1` and raises `Version` to `2.11.4.0`.
- Submodules: none.
- Other remotes compared: `reference`, <https://github.com/cycleapple/ffxiv-priceinsight> branch `api13-tw`. Its merge base with upstream is this same base, and it has 5 commits since then, of which the three fallback commits are taken:
  - Interface translation (1 commit, two UI files): the branch keeps the upstream English text.
  - Version bumps from `2.11.3.0` to `2.11.3.5` (5 commits): the branch keeps `2.11.3.0`.
  - Taken, see Changes: the fallback for items Universalis does not serve (`7d928a9`, `49d87ae`, `d41cd5c`).
  - Not taken: `f290c34`, which retries transient Universalis failures. The fallback commits call its retry helper; the port uses the plain request instead.

## Changes

- `UniversalisClientV2.cs`, `ItemPriceLookup.cs`, `MarketBoardData.cs` (`02c4990`): when the aggregated endpoint lists items in `failedItems`, or returns 400 because every requested item is off Universalis' marketable list, query `/api/v3/market/overview` for the home data center's worlds (three at a time), falling back to one world per request when Universalis rejects the list, and build the statistics from those listings and sales. Dyes that global 7.5 consolidated are still sold on the Taiwan 7.3 client, so without this they show no price. Data center 陸行鳥 is labelled 繁中服 instead of `unknown`. The user chose this port on 2026-11-28, accepting that it comes with the reference's general lookup changes from `d41cd5c`: direct tooltip requests jump ahead of inventory prefetch, batches shrink from 50 to 10 or 30 items, a failed item waits five minutes before another request, and an item with no data is cached for ten minutes instead of ninety. The averaged price and daily sale velocity for fallback items are computed from the overview's recent sales, not by Universalis' aggregation.
- Added a Traditional Chinese (Taiwan) interface for the settings, market-board tooltip and command help in `ConfigUI.cs`, `ItemPriceTooltip.cs` and `PriceInsightPlugin.cs`. `Loc.cs` loads the 46-entry `Localization/zh-TW.json` catalog embedded by `PriceInsight.csproj` when Dalamud language is `tw` and uses English otherwise. `docs/zh-TW-inventory.tsv` records the audit. The punchline and description are translated directly in `PriceInsight.yaml`.
- Traditional Chinese, gap round: the settings window title 「Price Insight 設定」 is now in the catalog (its row had been left `preserve`) and keeps the stable ID `###Price Insight Config` in `ConfigUI.cs`.
- Traditional Chinese, review fixes: the settings window title uses `Loc.Label("Price Insight Config")`, so in English the window ID is upstream's `Price Insight Config` again (the unconditional `###` suffix had changed it and lost the saved position).
- `UniversalisClientV2.cs` (2026-12-01): a listing whose world the client's `World` sheet lacks no longer fails the whole aggregated batch. Universalis returned world 2400, which the Taiwan 7.3 sheet does not have, and the direct `WorldLookup[...]` in `Entry`'s conversion to `Listing` threw `KeyNotFoundException`, so all items in that request got no price. The conversion now uses `TryGetValue` and keeps the price with world and data center left null, as the overview fallback's `ToListing` already did; the tooltip skips cheapest-world and cheapest-DC lines whose name is null. The other two direct lookups index the player's own world (`ToMarketBoardData`), which comes from the client's own sheet, and the overview one is reached only after `GetMarketBoardOverview` checks it with `TryGetValue`.
- Traditional Chinese World glossary update (2026-12-01): replaced `World` with `伺服器` across `Localization/zh-TW.json` (settings in `ConfigUI.cs` and home-world tooltip prefix in `ItemPriceTooltip.cs`).

- `UniversalisClientV2.cs` (2026-12-30, our own fix; the reference's `api13-tw` has the same code): the overview fallback asked for every world the client's `World` sheet puts in 陸行鳥, including the seven test worlds 4000, 4001, 4002, 4020, 4021, 4023 and 4024. Universalis knows only 4028 to 4035 and answers 404 for a list naming any other, so each item took 16 requests instead of one, logged seven `does not recognize worldId` warnings, ran into `TooManyRequests`, and lost its data center and region prices because the data center counted as incomplete. `GetMarketBoardOverview` now leaves the test worlds out of the data center and region lists. They are listed by ID because the sheet has `IsPublic` false for the live Taiwan worlds too.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore PriceInsight.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build PriceInsight.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-28 at `02c4990`, 3 obsolete-API warnings from upstream code and 0 errors:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 2.11.3.0 (the reference ships 2.11.3.5).
- Package: `bin/Release/PriceInsight/latest.zip`.
- `latest.zip` SHA-256: `841fb7da2d5f4bb3d0bfa580e1d35855aa23940baf1a4284efa9148f47af779c`.

Signature scan against the Taiwan `ffxiv_dx11.exe` (`python scripts/sigscan.py` from the home repo, 2026-11-27): 2 patterns in `Hooks.cs`, 0 missing; both are initialized in the `Hooks` constructor.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- With Dalamud language set to `tw`, the settings window title reads 「Price Insight 設定」; in English it reads `Price Insight Config`.
- Load and reload the plugin.
- Tooltip placement and stack quantity.
- NQ/HQ switching.
- Alt refresh.
- Inventory prefetch.
- World selection.
- The price and sales statistics.
- A consolidated dye such as item 5729 素雪白染劑 shows a price through the overview fallback, and the region reads 繁中服.
- Set the Dalamud language to `tw` and check the settings, command help and market-board tooltip, including the loading, unavailable and error messages, in Traditional Chinese. Switch Dalamud to English and check that those strings display in English.
- Settings window after the review fixes: in English it opens where it was saved before the localization; under `tw` a moved window reopens where it was left.
- Unknown-world fix: hover item tooltips (including an inventory with many items, so prefetch batches run); prices appear and the Dalamud log has no `KeyNotFoundException` from `UniversalisClientV2`.
- Test worlds: open an inventory holding consolidated dyes (such as item 5729 素雪白染劑); the log has no `does not recognize worldId` or `TooManyRequests` from PriceInsight, and the tooltip shows the data center price as well as the home world's.
- World glossary update: with Dalamud language `tw`, check the Price Insight settings (`伺服器`, `原始伺服器`) and item tooltip (`原始伺服器（...）：`), and verify English returns under English.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `03de8e2`; the base is its parent, so no newer upstream revision stays on API 13. Review and cherry-pick a later upstream commit only after its signatures are scanned against the Taiwan executable and it builds against the Taiwan Dalamud.

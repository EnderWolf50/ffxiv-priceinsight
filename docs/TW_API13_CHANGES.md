# PriceInsight Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/Kouzukii/ffxiv-priceinsight> (remote `upstream`, default branch `main`). The fork is <https://github.com/EnderWolf50/ffxiv-priceinsight> (remote `origin`), default branch `api13`.
- Base: `3c1c16d756859395b58f583f97e251135bbccda8` ("Update for Dalamud 13 and FFXIV 7.3", 2025-08-07). At this commit `PriceInsight.csproj` uses `Dalamud.NET.Sdk/13.0.0` and `Version` `2.11.3.0`.
- Evidence: the next upstream commit, `03de8e2ea3fd4e43530563241bede06a2691b70b` ("Update to Dalamud 14 and FFXIV 7.4", 2025-12-20), moves `Dalamud.NET.Sdk` from `13.0.0` to `14.0.1` and raises `Version` to `2.11.4.0`.
- Submodules: none.
- Other remotes compared: `reference`, <https://github.com/cycleapple/ffxiv-priceinsight> branch `api13-tw`. Its merge base with upstream is this same base, and it has 5 commits since then, none taken:
  - Interface translation (1 commit, two UI files): the branch keeps the upstream English text.
  - Version bumps from `2.11.3.0` to `2.11.3.5` (5 commits): the branch keeps `2.11.3.0`.
  - A fallback for items Universalis does not serve (3 commits: dye fallback, missing overview data, fallback hardening). Not taken: it replaces the averaged price and sales-velocity statistics with a different calculation for those items, which changes the feature.
  - General behaviour changes: retries, China and Korea region labels, priority queues and smaller batches, five-minute failure cooldowns, shorter empty-result caching, and partial-result handling.

## Changes

None. The branch is the upstream base unchanged.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore PriceInsight.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build PriceInsight.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, source identical to the base `3c1c16d75`, 0 warnings and 0 errors:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 2.11.3.0 (the reference ships 2.11.3.5).
- Package: `bin/Release/PriceInsight/latest.zip`.
- `latest.zip` SHA-256: `4c5f83034766565a7492b58386636642749980d3eb5df2d1ea688ac2bf6d3de0`.

Signature scan against the Taiwan `ffxiv_dx11.exe` (`python scripts/sigscan.py` from the home repo, 2026-11-27): 2 patterns in `Hooks.cs`, 0 missing; both are initialized in the `Hooks` constructor.

## Runtime verification

Confirmed in game: none.

Expected behaviour on the Taiwan client, not a defect:

- Some items the Taiwan Item sheet marks marketable (non-zero `ItemSearchCategory`), for example item 5729 素雪白染劑 (`ItemSearchCategory` 54), are excluded by Universalis's `/api/v2/marketable`. The aggregated request lists them in `failedItems`, yet still returns 200 and the other items' prices (`UniversalisClientV2.cs`, `GetMarketBoardDataList`), so only those items show no price.
- Data center 151 (陸行鳥) is region 8 in the Taiwan sheets, which upstream labels as unknown in its region display.

Pending in the Taiwan client:

- Load and reload the plugin.
- Tooltip placement and stack quantity.
- NQ/HQ switching.
- Alt refresh.
- Inventory prefetch.
- World selection.
- The price and sales statistics.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `03de8e2`; the base is its parent, so no newer upstream revision stays on API 13. Review and cherry-pick a later upstream commit only after its signatures are scanned against the Taiwan executable and it builds against the Taiwan Dalamud.

Revisit the reference's fallback for items Universalis does not serve, and the region label for data center 151, only if the missing prices or the unknown region label become a problem for Taiwan players; any such change alters the statistics or display and needs an explicit decision.

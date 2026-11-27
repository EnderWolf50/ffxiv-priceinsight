# PriceInsight Taiwan API 13 branch

`api13` keeps Kouzukii/ffxiv-priceinsight at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `Hooks.cs` resolves two functions through `[Signature]` byte patterns, tied to the game binary, not the Dalamud API: never copy a pattern from a newer upstream revision without scanning the Taiwan `ffxiv_dx11.exe` first.
- Items the Taiwan Item sheet marks marketable but Universalis excludes show no price (see Runtime verification in the record). Do not add a fallback price calculation for them: that changes the averaged price and sales-velocity statistics, which is a feature change.

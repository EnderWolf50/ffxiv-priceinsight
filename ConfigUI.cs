using System;
using Dalamud.Bindings.ImGui;

namespace PriceInsight;

internal class ConfigUI(PriceInsightPlugin plugin) : IDisposable {
    private bool settingsVisible = false;

    public bool SettingsVisible {
        get => settingsVisible;
        set => settingsVisible = value;
    }

    public void Dispose() {
    }

    public void Draw() {
        if (!SettingsVisible) {
            return;
        }

        var conf = plugin.Configuration;
        if (ImGui.Begin(Loc.T("Price Insight Config") + "###Price Insight Config", ref settingsVisible,
                ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.AlwaysAutoResize)) {
            var configValue = conf.RefreshWithAlt;
            if (ImGui.Checkbox(Loc.T("Tap Alt to refresh prices"), ref configValue)) {
                conf.RefreshWithAlt = configValue;
                conf.Save();
            }

            configValue = conf.PrefetchInventory;
            if (ImGui.Checkbox(Loc.T("Prefetch prices for items in inventory"), ref configValue)) {
                conf.PrefetchInventory = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Prefetch prices for all items in inventory, chocobo saddlebag and retainer when logging in."));

            configValue = conf.UseCurrentWorld;
            if (ImGui.Checkbox(Loc.T("Use current world as home world"), ref configValue)) {
                conf.UseCurrentWorld = configValue;
                conf.Save();
                plugin.ClearCache();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("The current world you're on will be considered your \"home world\".\nUseful if you're datacenter travelling and want to see prices there."));

            ImGui.Separator();
            ImGui.PushID(0);

            ImGui.Text(Loc.T("Show cheapest price in:"));

            configValue = conf.ShowRegion;
            if (ImGui.Checkbox(Loc.T("Region"), ref configValue)) {
                conf.ShowRegion = configValue;
                conf.Save();
            }
            TooltipRegion();

            configValue = conf.ShowDatacenter;
            if (ImGui.Checkbox(Loc.T("Datacenter"), ref configValue)) {
                conf.ShowDatacenter = configValue;
                conf.Save();
            }

            configValue = conf.ShowWorld;
            if (ImGui.Checkbox(Loc.T("Home world"), ref configValue)) {
                conf.ShowWorld = configValue;
                conf.Save();
            }

            ImGui.PopID();
            ImGui.Separator();
            ImGui.PushID(1);

            ImGui.Text(Loc.T("Show most recent purchase in:"));

            configValue = conf.ShowMostRecentPurchaseRegion;
            if (ImGui.Checkbox(Loc.T("Region"), ref configValue)) {
                conf.ShowMostRecentPurchaseRegion = configValue;
                conf.Save();
            }
            TooltipRegion();

            configValue = conf.ShowMostRecentPurchase;
            if (ImGui.Checkbox(Loc.T("Datacenter"), ref configValue)) {
                conf.ShowMostRecentPurchase = configValue;
                conf.Save();
            }

            configValue = conf.ShowMostRecentPurchaseWorld;
            if (ImGui.Checkbox(Loc.T("Home world"), ref configValue)) {
                conf.ShowMostRecentPurchaseWorld = configValue;
                conf.Save();
            }

            ImGui.PopID();
            ImGui.Separator();

            var selectValue = conf.ShowDailySaleVelocityIn;
            if (ImGui.Combo(Loc.T("Show sales per day"), ref selectValue, [Loc.T("Do not show"), Loc.T("World"), Loc.T("Datacenter"), Loc.T("Region")])) {
                conf.ShowDailySaleVelocityIn = selectValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show the average sales per day based on sales of the last 4 days."));

            selectValue = conf.ShowAverageSalePriceIn;
            if (ImGui.Combo(Loc.T("Show average sale price"), ref selectValue, [Loc.T("Do not show"), Loc.T("World"), Loc.T("Datacenter"), Loc.T("Region")])) {
                conf.ShowAverageSalePriceIn = selectValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show the average sale price based on sales of the last 4 days."));

            configValue = conf.ShowStackSalePrice;
            if (ImGui.Checkbox(Loc.T("Show stack sale price"), ref configValue)) {
                conf.ShowStackSalePrice = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show the price of the hovered stack if sold at the given unit price."));

            configValue = conf.ShowAge;
            if (ImGui.Checkbox(Loc.T("Show age of data"), ref configValue)) {
                conf.ShowAge = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show when the price info was last refreshed.\nCan be turned off to reduce tooltip bloat."));

            configValue = conf.ShowDatacenterOnCrossWorlds;
            if (ImGui.Checkbox(Loc.T("Show datacenter for foreign worlds"), ref configValue)) {
                conf.ShowDatacenterOnCrossWorlds = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show the datacenter for worlds from other datacenters when displaying prices for the entire region.\nCan be turned off to reduce tooltip bloat."));

            configValue = conf.ShowBothNqAndHq;
            if (ImGui.Checkbox(Loc.T("Always display NQ and HQ prices"), ref configValue)) {
                conf.ShowBothNqAndHq = configValue;
                conf.Save();
            }
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Loc.T("Show the prices for both NQ and HQ of an item.\nWhen turned off will only display price for the current quality (use Ctrl to switch between NQ and HQ)."));
        }

        ImGui.End();
    }

    private static void TooltipRegion() {
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(Loc.T("Include all datacenters available via datacenter traveling."));
    }
}
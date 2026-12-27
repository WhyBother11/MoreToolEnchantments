using System.Xml.Serialization;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Automatic")]
[Enchantment]
[Registrable]
public class AutomaticEnchantment : BaseEnchantment
{
    private const int BaseTicks = 5;
    
    private static readonly PerScreen<bool> ShouldHoldTool = new(() => false);
    
    public override bool CanApplyTo(Item item) => item is StardewValley.Tools.Pickaxe or StardewValley.Tools.Axe;

    public override string GetName() => Helper.Translation.Get("enchantment.automatic.name");

    public static void Register()
    {
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        Helper.Events.Input.ButtonPressed += OnButtonPressed;
    }

    private static void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsPlayerFree || !Config.AutomaticEnableAll) return;
        if (ShouldHoldTool.Value)
        {
            if (!Game1.input.GetGamePadState().IsConnected) 
                Helper.Input.Press(SButton.MouseLeft);
            else if (SButton.MouseLeft.TryGetController(out var controllerButtons)) 
                Helper.Input.Press(controllerButtons.ToSButton());
        }
        if (!e.IsMultipleOf(BaseTicks)) return;
        var player = Game1.player;
        if (player.UsingTool || !Utility.CurrentToolHasEnchantment<AutomaticEnchantment>()) return;
        switch (player.CurrentTool)
        {
            case StardewValley.Tools.Pickaxe pickaxe:
                foreach (var actionTile in GetDefaultRange(player.Tile))
                {
                    if (TryUsePickaxe(player.currentLocation, actionTile, player, pickaxe))
                        break;
                }
                break;
            case StardewValley.Tools.Axe axe:
                foreach (var actionTile in GetDefaultRange(player.Tile))
                {
                    if (TryUseAxe(player.currentLocation, actionTile, player, axe))
                        break;
                }
                break;
            case StardewValley.Tools.Hoe hoe:
                foreach (var actionTile in GetDefaultRange(player.Tile))
                {
                    if (TryUseHoe(player.currentLocation, actionTile, player, hoe))
                        break;
                }
                break;
            case MeleeWeapon wpn when wpn.isScythe():
                foreach (var actionTile in GetScytheRange(player.Tile))
                {
                    if (TryUseScythe(player.currentLocation, actionTile, player, wpn))
                        break;
                }
                break;
        }
    }
    
    private static void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (Config.AutomaticToggleKeys.AnyEquals(e.Button))
            Config.AutomaticEnableAll = !Config.AutomaticEnableAll;
        if (Config.AutomaticToggleHoeDirtKeys.AnyEquals(e.Button))
            Config.AutomaticEnableHoeDirt = !Config.AutomaticEnableHoeDirt;
        if (e.Button.IsUseToolButton() && ShouldHoldTool.Value)
        {
            Helper.Input.Suppress(e.Button);
            Game1.player.BeginUsingTool();
            ShouldHoldTool.Value = false;
        }
    }

    private static IEnumerable<Vector2> GetDefaultRange(Vector2 origin)
    {
        yield return new Vector2(origin.X, origin.Y - 1);
        yield return new Vector2(origin.X - 1, origin.Y);
        yield return new Vector2(origin.X + 1, origin.Y);
        yield return new Vector2(origin.X, origin.Y + 1);
    }

    private static IEnumerable<Vector2> GetScytheRange(Vector2 origin)
    {
        for (var x = -1; x <= 1; x++)
        {
            for (var y = -1; y <= 1; y++)
            {
                yield return new Vector2(origin.X + x, origin.Y + y);
            }
        }
    }

    private static bool TryUsePickaxe(GameLocation loc, Vector2 tile, Farmer player, StardewValley.Tools.Pickaxe pickaxe)
    {
        loc.Objects.TryGetValue(tile, out var obj);
        if (obj is not null && obj.IsBreakableStone() && obj.getHealth() > 0)
        {
            TriggerTool(tile, player);
            return true;
        }
        loc.terrainFeatures.TryGetValue(tile, out var feature);
        // meteorite and boulders
        if (feature is ResourceClump { parentSheetIndex.Value: 622 or 752 or 754 or 756 or 758, health.Value: > 0 })
        {
            TriggerTool(tile, player);
            return true;
        }
        return false;
    }
    
    private static bool TryUseAxe(GameLocation loc, Vector2 tile, Farmer player, StardewValley.Tools.Axe axe)
    {
        loc.Objects.TryGetValue(tile, out var obj);
        if (obj is not null && obj.IsTwig() && obj.getHealth() > 0)
        {
            TriggerTool(tile, player);
            return true;
        }
        loc.terrainFeatures.TryGetValue(tile, out var feature);
        // trees, stump and log
        if (feature is Tree tree && ShouldAxeTree(tree) || 
            feature is ResourceClump { parentSheetIndex.Value: 600 or 602, health.Value: > 0 })
        {
            TriggerTool(tile, player);
            return true;
        }
        return false;
    }

    private static bool TryUseHoe(GameLocation loc, Vector2 tile, Farmer player, StardewValley.Tools.Hoe hoe)
    {
        loc.Objects.TryGetValue(tile, out var obj);
        if (obj is not null && obj.QualifiedItemId is "(O)590" or "(O)SeedSpot")
        {
            TriggerTool(tile, player);
            return true;
        }
        if (Config.AutomaticEnableHoeDirt &&
            loc.doesTileHaveProperty((int)tile.X, (int)tile.Y, "Diggable", "Back") != null &&
            !loc.IsTileBlockedBy(tile))
        {
            BeginHoldingTool(tile, player);
            return true;
        }
        return false;
    }

    private static bool TryUseScythe(GameLocation loc, Vector2 tile, Farmer player, Tool scythe)
    {
        loc.terrainFeatures.TryGetValue(tile, out var feature);
        if (feature is HoeDirt dirt && dirt.readyForHarvest() || feature is Grass)
        {
            TriggerTool(tile, player);
            return true;
        }
        return false;
    }
    
    private static bool ShouldAxeTree(Tree tree) =>
        tree.health.Value > 0 && 
        (Config.AutomaticAxeOnNonGrownTree || tree.growthStage.Value >= Tree.treeStage);

    private static void TriggerTool(Vector2 tile, Farmer player)
    {
        player.FacingDirection = FacingDirection.GetTowardsTile(tile);
        player.BeginUsingTool();
    }
    
    private static void BeginHoldingTool(Vector2 tile, Farmer player)
    {
        player.FacingDirection = FacingDirection.GetTowardsTile(tile);
        ShouldHoldTool.Value = true;
    }
}

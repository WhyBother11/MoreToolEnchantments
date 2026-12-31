using System.Xml.Serialization;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Locations;
using StardewValley.TerrainFeatures;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Automatic")]
[Enchantment]
[Registrable]
public class AutomaticEnchantment : BaseEnchantment
{
    private const int BaseTicks = 5;
    
    private static readonly PerScreen<bool> ShouldHoldTool = new(() => false);
    
    public override bool CanApplyTo(Item item) => item is StardewValley.Tools.Pickaxe or StardewValley.Tools.Axe 
        or StardewValley.Tools.Hoe or StardewValley.Tools.WateringCan;

    public override string GetName() => Helper.Translation.Get("enchantment.automatic.name");

    public static void Register()
    {
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        Helper.Events.Input.ButtonPressed += OnButtonPressed;
    }

    /// <summary>
    /// Send left mouse click if tool holding should be simulated, and check if player's current tool should automatically
    /// be used.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">See <see cref="UpdateTickedEventArgs"/>.</param>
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
                var range = Config.AutomaticEnableHold 
                    ? GetHoldToolRange(player.Tile) : GetDefaultRange(player.Tile);
                foreach (var actionTile in range)
                {
                    if (TryUseHoe(player.currentLocation, actionTile, player, hoe))
                        break;
                }
                break;
            case StardewValley.Tools.WateringCan wateringCan:
                range = Config.AutomaticEnableHold 
                    ? GetHoldToolRange(player.Tile) : GetDefaultRange(player.Tile);
                foreach (var actionTile in range)
                {
                    if (TryUseWateringCan(player.currentLocation, actionTile, player, wateringCan))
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
        if (Config.AutomaticToggleHoldKeys.AnyEquals(e.Button))
            Config.AutomaticEnableHold = !Config.AutomaticEnableHold;
        if (e.Button.IsActionButton() && ShouldHoldTool.Value)
        {
            Helper.Input.Suppress(e.Button);
            Game1.player.EndUsingTool();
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

    private static IEnumerable<Vector2> GetHoldToolRange(Vector2 origin)
    {
        yield return Game1.player.FacingDirection switch
        {
            <= FacingDirection.Up => origin + new Vector2(0, -1),
            FacingDirection.Down => origin + new Vector2(0, 1),
            FacingDirection.Right => origin + new Vector2(1, 0),
            >= FacingDirection.Left => origin + new Vector2(-1, 0)
        };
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
            if (Config.AutomaticEnableHold) 
                BeginHoldingTool(tile, player);
            else TriggerTool(tile, player);
            return true;
        }
        return false;
    }

    private static bool TryUseWateringCan(GameLocation loc, Vector2 tile, Farmer player,
        StardewValley.Tools.WateringCan wateringCan)
    {
        loc.terrainFeatures.TryGetValue(tile, out var feature);
        if (feature is HoeDirt { state.Value: HoeDirt.dry })
        {
            if (Config.AutomaticEnableHold) 
                BeginHoldingTool(tile, player);
            else TriggerTool(tile, player);
            return true;
        }
        var tileX = (int)tile.X;
        var tileY = (int)tile.Y;
        if (loc is VolcanoDungeon dungeon && dungeon.isTileOnMap(tile) && dungeon.waterTiles[tileX, tileY] && 
            !dungeon.cooledLavaTiles.ContainsKey(new Vector2(tileX, tileY)))
        {
            if (Config.AutomaticEnableHold) 
                BeginHoldingTool(tile, player);
            else TriggerTool(tile, player);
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

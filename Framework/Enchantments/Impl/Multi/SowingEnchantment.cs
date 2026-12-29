using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Sowing")]
[Enchantment]
[HarmonyPatch]
public class SowingEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) =>
        item is MeleeWeapon wpn && wpn.isScythe() || item is StardewValley.Tools.WateringCan;

    public override string GetName() => Helper.Translation.Get("enchantment.sowing.name");

    /// <summary>
    /// Prefix for HoeDirt.destroyCrop to save crop instance that is about to be destroyed.
    /// </summary>
    /// <param name="__instance">The <see cref="HoeDirt"/> instance with crop.</param>
    /// <param name="__state">The saved crop state.</param>
    [HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.destroyCrop))]
    [HarmonyPrefix]
    private static void HoeDirt_destroyCrop_Prefix(HoeDirt __instance, ref Crop? __state)
    {
        __state = __instance.crop;
    }

    /// <summary>
    /// Postfix for HoeDirt.destroyCrop to plant crop using seeds from inventory after destroying it.
    /// </summary>
    /// <param name="__instance">The <see cref="HoeDirt"/> instance with crop.</param>
    /// <param name="__state">The saved crop state.</param>
    [HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.destroyCrop))]
    [HarmonyPostfix]
    private static void HoeDirt_destroyCrop_Postfix(HoeDirt __instance, Crop? __state)
    {
        if (__state is null || __state.dead.Value || __instance.crop is not null ||
            !Utility.CurrentToolHasEnchantment<SowingEnchantment>())
            return;
        var seed = __state.isWildSeedCrop() ? __state.whichForageCrop.Value : __state.netSeedIndex.Value;
        if (seed is null) return;
        var seedItem = Game1.player.Items.GetById(seed).FirstOrDefault();
        if (seedItem is null) return;
        seedItem.Stack -= 1;
        if (seedItem.Stack <= 0)
            Game1.player.removeItemFromInventory(seedItem);
        __instance.plant(seed, Game1.player, false);
    }

    /// <summary>
    /// Transpiler for WateringCan.DoFunction to intercept tile watering and plant crop using seeds from inventory.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(StardewValley.Tools.WateringCan), nameof(StardewValley.Tools.WateringCan.DoFunction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction>? WateringCan_DoFunction_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            return matcher
                .HandleWateredTile(HandleWateredTile)
                .Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for sowing seeds from inventory.", e);
            return instructions;
        }
    }

    private static void HandleWateredTile(GameLocation loc, Vector2 tile)
    {
        if (!loc.terrainFeatures.TryGetValue(tile, out var terrainFeature) || 
            terrainFeature is not HoeDirt { crop: not null } hoeDirt)
            return;
        var seedItem = Game1.player.Items.FirstOrDefault(i => i.IsSeeds(out _));
        if (seedItem is null) return;
        hoeDirt.plant(seedItem.ItemId, Game1.player, false);
        seedItem.Stack -= 1;
        if (seedItem.Stack <= 0)
            Game1.player.removeItemFromInventory(seedItem);
    }
}

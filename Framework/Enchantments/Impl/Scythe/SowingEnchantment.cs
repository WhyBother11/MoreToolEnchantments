using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.TerrainFeatures;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;

[XmlType("Mods_WhyBother11_MTEnch_Sowing")]
[Enchantment]
[HarmonyPatch]
public class SowingEnchantment : ScytheEnchantment
{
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
    /// Postfix for HoeDirt.destroyCrop to plant crop using seeds from inventory.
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
}

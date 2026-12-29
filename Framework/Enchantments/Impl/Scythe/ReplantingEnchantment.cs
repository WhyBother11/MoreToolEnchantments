using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;

[XmlType("Mods_WhyBother11_MTEnch_Replanting")]
[Enchantment]
[HarmonyPatch]
public class ReplantingEnchantment : BaseEnchantment
{
    
    public override bool CanApplyTo(Item item) => item is Tool tool && tool.isScythe();
    
    public override string GetName() => Helper.Translation.Get("enchantment.replanting.name");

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
    /// Postfix for HoeDirt.destroyCrop to replant crop if conditions are satisfied.
    /// </summary>
    /// <param name="__instance">The <see cref="HoeDirt"/> instance with crop.</param>
    /// <param name="__state">The saved crop state.</param>
    [HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.destroyCrop))]
    [HarmonyPostfix]
    private static void HoeDirt_destroyCrop_Postfix(HoeDirt __instance, Crop? __state)
    {
        if (__state is null || __state.dead.Value || __instance.crop is not null ||
            !Utility.CurrentToolHasEnchantment<ReplantingEnchantment>() ||
            Game1.random.NextDouble() >= Config.ReplantingChance)
            return;
        var seed = __state.isWildSeedCrop() ? __state.whichForageCrop.Value : __state.netSeedIndex.Value;
        if (seed is null) return;
        __instance.plant(seed, Game1.player, false);
    }
}

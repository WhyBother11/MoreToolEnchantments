using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;

[XmlType("Mods_WhyBother11_MTEnch_RainLover")]
[Enchantment]
[HarmonyPatch]
public class RainLoverEnchantment : FishingRodEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.rain-lover.name");

    /// <summary>
    /// Postfix for Tool.AddEquipmentEffects to add fishing level in tool's equipment effects.
    /// </summary>
    /// <param name="__instance">The tool instance.</param>
    /// <param name="effects">Associated with equipped tool <see cref="BuffEffects"/> instance.</param>
    [HarmonyPatch(typeof(Tool), nameof(Tool.AddEquipmentEffects))]
    [HarmonyPostfix]
    private static void Tool_AddEquipmentEffects_Postfix(Tool __instance, BuffEffects effects)
    {
        if (Game1.player.currentLocation is not null && Game1.player.currentLocation.IsRainingHere() && 
            __instance.hasEnchantmentOfType<RainLoverEnchantment>())
        {
            effects.FishingLevel.Value += Config.RainLoverFishingLevel;
        }
    }

    /// <summary>
    /// Postfix for FishingRod.calculateTimeUntilFishingBite to modify maximum fish nibble time.
    /// </summary>
    /// <param name="__result">The nibble time.</param>
    /// <param name="__instance">The <see cref="StardewValley.Tools.FishingRod"/> instance used to fish.</param>
    /// <returns>The modified nibble time.</returns>
    [HarmonyPatch(typeof(StardewValley.Tools.FishingRod), "calculateTimeUntilFishingBite")]
    [HarmonyPostfix]
    private static float FishingRod_calculateTimeUntilFishingBite_Postfix(float __result,
        StardewValley.Tools.FishingRod __instance)
    {
        if (!Game1.player.currentLocation.IsRainingHere() || !__instance.hasEnchantmentOfType<RainLoverEnchantment>())
            return __result;
        return __result * Config.RainLoverCatchTime;
    }
}

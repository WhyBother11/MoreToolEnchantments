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

    public override void AddEquipmentEffects(BuffEffects effects)
    {
        base.AddEquipmentEffects(effects);
        if (Game1.player.currentLocation.IsRainingHere())
        {
            effects.FishingLevel.Value += Config.RainLoverFishingLevel;
        }
    }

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

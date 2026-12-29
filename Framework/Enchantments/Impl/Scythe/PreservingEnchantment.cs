using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;

[XmlType("Mods_WhyBother11_MTEnch_Preserving")]
[Enchantment]
[HarmonyPatch]
public class PreservingEnchantment : ScytheEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.preserving.name");

    /// <summary>
    /// Prefix for HoeDirt.destroyCrop to try and create crop item based on scyted dead plant.
    /// </summary>
    /// <param name="__instance"><see cref="HoeDirt"/> instance with crop about to be destroyed.</param>
    [HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.destroyCrop))]
    [HarmonyPrefix]
    private static void HoeDirt_destroyCrop_Prefix(HoeDirt __instance)
    {
        if (__instance.crop is not null && __instance.crop.dead.Value && 
            Utility.CurrentToolHasEnchantment<PreservingEnchantment>() && Game1.random.NextDouble() < Config.PreservingChance)
        {
            var crop = __instance.crop;
            var cropItem = crop.programColored.Value 
                ? new ColoredObject(crop.indexOfHarvest.Value, 1, crop.tintColor.Value) 
                : ItemRegistry.Create(crop.indexOfHarvest.Value);
            Game1.createItemDebris(cropItem.getOne(), new Vector2(__instance.Tile.X * 64 + 16, __instance.Tile.Y * 64 + 32), -1);
        }
    }
}

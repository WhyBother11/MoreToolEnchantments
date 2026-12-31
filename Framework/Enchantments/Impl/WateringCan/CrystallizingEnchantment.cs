using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Locations;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.WateringCan;

[XmlType("Mods_WhyBother11_MTEnch_Crystalizing")]
[Enchantment]
[HarmonyPatch]
public class CrystallizingEnchantment : WateringCanEnchantment
{
    
    public override string GetName() => Helper.Translation.Get("enchantment.crystallizing.name");
    
    /// <summary>
    /// Postfix for HoeDirt.performToolAction to try spawning cinder shards if <paramref name="t"/> is watering can and
    /// is about to be used on lava tiles.
    /// </summary>
    /// <param name="__instance">The <see cref="VolcanoDungeon"/> instance.</param>
    /// <param name="t">The tool used.</param>
    /// <param name="tileX">The X tile coordinate for used tool.</param>
    /// <param name="tileY">The Y tile coordinate for used tool.</param>
    [HarmonyPatch(typeof(VolcanoDungeon), nameof(VolcanoDungeon.performToolAction))]
    [HarmonyPrefix]
    private static void VolcanoDungeon_performToolAction_Postfix(VolcanoDungeon __instance, Tool t,
        int tileX, int tileY)
    {
        if (__instance.level.Value != 5 && t is StardewValley.Tools.WateringCan &&
            t.hasEnchantmentOfType<CrystallizingEnchantment>() && __instance.isTileOnMap(new Vector2(tileX, tileY)) && 
            __instance.waterTiles[tileX, tileY] && !__instance.cooledLavaTiles.ContainsKey(new Vector2(tileX, tileY)) &&
            Game1.random.NextDouble() < Config.CrystallizingChance)
        {
            var item = ItemRegistry.Create("(O)848", Game1.random.Next(1, 4));
            Game1.createMultipleItemDebris(item, new Vector2(tileX * 64 + 32, tileY * 64 + 32), -1, __instance);
        }
    }
}

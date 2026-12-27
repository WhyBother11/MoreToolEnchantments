using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Locations;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Pickaxe;

// todo: check GameLocation.OnStoneDestroyed
[XmlType("Mods_WhyBother11_MTEnch_Explosive")]
[Enchantment]
[HarmonyPatch]
public class ExplosiveEnchantment : PickaxeEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.explosive.name");

    [HarmonyPatch(typeof(StardewValley.Tools.Pickaxe), nameof(StardewValley.Tools.Pickaxe.DoFunction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Pickaxe_DoFunction_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: location.OnStoneDestroyed(o.ItemId, tileX, tileY, getLastFarmerToUse())
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldarg_1),
                new CodeMatch(OpCodes.Ldloc_3),
                new CodeMatch(OpCodes.Callvirt, AccessTools.PropertyGetter(typeof(Item), nameof(Item.ItemId))),
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Ldloc_1),
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Tool), nameof(Tool.getLastFarmerToUse))),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(GameLocation), nameof(GameLocation.OnStoneDestroyed)))
            ).ThrowIfNotMatch("Cannot find instructions for action on stone destroyed.")
                .Advance(1);
            // insert: ExplosiveEnchantment.TryTriggerExplosion(location, this, tile)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldloc_0),
                new CodeInstruction(OpCodes.Ldloc_1),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ExplosiveEnchantment), nameof(TryTriggerExplosion)))
            );
            foreach (var codeInstruction in matcher.Instructions())
            {
                File.AppendAllText("/home/dmitry/desktop/pizd.txt", codeInstruction + "\n");
            }
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to trigger explosion.", e);
            return instructions;
        }
    }

    private static void TryTriggerExplosion(GameLocation loc, StardewValley.Tools.Pickaxe pickaxe, int stoneTileX, int stoneTileY)
    {
        if (!pickaxe.hasEnchantmentOfType<ExplosiveEnchantment>() || Game1.random.NextDouble() >= Config.ExplosiveChance)
            return;
        loc.explode(new Vector2(stoneTileX, stoneTileY), 1, pickaxe.getLastFarmerToUse(), damageFarmers: false);
    }
}

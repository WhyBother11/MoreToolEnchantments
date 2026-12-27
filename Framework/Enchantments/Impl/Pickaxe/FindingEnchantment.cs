using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Locations;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Pickaxe;

[XmlType("Mods_WhyBother11_MTEnch_Finding")]
[Enchantment]
[HarmonyPatch]
public class FindingEnchantment : PickaxeEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.finding.name");

    [HarmonyPatch(typeof(MineShaft), nameof(MineShaft.createLadderDown))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> MineShaft_createLadderDown_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: mineRandom.NextDouble() < 0.2
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(MineShaft), nameof(MineShaft.mineRandom))),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(Random), nameof(Random.NextDouble))),
                new CodeMatch(OpCodes.Ldc_R8)
            ).ThrowIfNotMatch("Cannot find instructions for shaft random check.")
                .Advance(1);
            // from: 0.2
            // to: FindingEnchantment.AdjustChance(0.2)
            matcher.Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FindingEnchantment), nameof(AdjustChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to increase shaft chance.", e);
            return instructions;
        }
    }

    private static double AdjustChance(double chance)
    {
        return Utility.CurrentToolHasEnchantment<FindingEnchantment>() 
            ? chance + Config.FindingShaftChance : chance;
    }
}

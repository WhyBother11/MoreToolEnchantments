using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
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

    [HarmonyPatch(typeof(MineShaft), nameof(MineShaft.checkStoneForItems))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> MineShaft_checkStoneForItems_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: double chanceForLadderDown = ...
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Div),
                new CodeMatch(OpCodes.Add),
                new CodeMatch(i => i.opcode == OpCodes.Stloc_S && i.MatchByIndex(6))
            ).ThrowIfNotMatch("Cannot find instructions for calculating ladder chance.")
                .Advance(1);
            // insert: chanceForLadderDown = AdjustLadderChance(chanceForLadderDown)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldloc_S, 6),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FindingEnchantment), nameof(AdjustLadderChance))),
                new CodeInstruction(OpCodes.Stloc_S, 6)
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to increase ladder chance.", e);
            return instructions;
        }
    }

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
            // to: FindingEnchantment.AdjustShaftChance(0.2)
            matcher.Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FindingEnchantment), nameof(AdjustShaftChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to increase shaft chance.", e);
            return instructions;
        }
    }

    private static double AdjustShaftChance(double chance)
    {
        return Utility.CurrentToolHasEnchantment<FindingEnchantment>() 
            ? chance + Config.FindingShaftChance : chance;
    }

    private static double AdjustLadderChance(double chance)
    {
        return Utility.CurrentToolHasEnchantment<FindingEnchantment>() 
            ? chance * Config.FindingLadderMult : chance;
    }
}

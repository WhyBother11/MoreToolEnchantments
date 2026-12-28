using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Pan;

[XmlType("Mods_WhyBother11_MTEnch_GoldRush")]
[Enchantment]
[HarmonyPatch]
public class GoldRushEnchantment : PanEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.gold-rush.name");

    [HarmonyPatch(typeof(StardewValley.Tools.Pan), nameof(StardewValley.Tools.Pan.getPanItems))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Pan_getPanItems_Transpiler(IEnumerable<CodeInstruction> instructions,
        ILGenerator generator)
    {
        try
        {
            var goldOreChance = generator.DeclareLocal(typeof(float));
            var matcher = new CodeMatcher(instructions);
            // match: whichOre = "384";
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldstr, "384")
            ).ThrowIfNotMatch("Cannot find instructions to set panning ore to gold ore.");
            // match: else if (roll < 0.241)
            matcher.MatchStartBackwards(
                new CodeMatch(OpCodes.Ldc_R8)
            ).ThrowIfNotMatch("Cannot find instructions to load gold ore chance.");
            // insert: goldOreChance = 0.241
            matcher.Insert(
                new CodeInstruction(OpCodes.Dup),
                new CodeInstruction(OpCodes.Stloc_S, goldOreChance)
            );
            // from: roll < 0.241
            // to: roll < GoldRushEnchantment.IncreaseChance(0.241, this)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(GoldRushEnchantment), nameof(IncreaseChance)))
            );
            // match: return items
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Ret)
            );
            var labels = matcher.Instruction.ExtractLabels();
            // insert: GoldRushEnchantment.TryAddGoldBar(goldOreChance, this, items, r)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldloc_S, goldOreChance).WithLabels(labels),
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldloc_0),
                new CodeInstruction(OpCodes.Ldloc_S, 4),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(GoldRushEnchantment), nameof(TryAddGoldBar)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to adjust gold ore chance and spawn gold bar.", e);
            return instructions;
        }
    }

    private static double IncreaseChance(double chance, StardewValley.Tools.Pan pan)
    {
        return pan.hasEnchantmentOfType<GoldRushEnchantment>()
            ? chance * Config.GoldRushMult : chance;
    }

    private static void TryAddGoldBar(double chance, StardewValley.Tools.Pan pan, List<Item> items, Random r)
    {
        if (!pan.hasEnchantmentOfType<GoldRushEnchantment>()) return;
        var totalChance = chance * Config.GoldRushMult;
        if (r.NextDouble() < totalChance)
            items.Add(ItemRegistry.Create("336"));
    }
}

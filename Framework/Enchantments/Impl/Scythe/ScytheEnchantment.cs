using System.Reflection.Emit;
using HarmonyLib;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Tools;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;

[HarmonyPatch]
public class ScytheEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) => item is Tool tool && tool.isScythe();
    
    [HarmonyPrepare]
    private static bool ShouldPatch() =>
        !Helper.ModRegistry.IsLoaded("mushymato.ScytheToolEnchantments") && 
        !Helper.ModRegistry.IsLoaded("DaLion.Enchantments") &&
        !Helper.ModRegistry.IsLoaded("Goldenrevolver.EnchantableScythes");

    [HarmonyPatch(typeof(MeleeWeapon), nameof(MeleeWeapon.Forge))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> MeleeWeapon_Forge_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // instructions: if (isScythe())
            var scytheCheck = new CodeMatch[]
            {
                new(OpCodes.Ldarg_0),
                new(OpCodes.Callvirt, AccessTools.Method(typeof(Tool), nameof(Tool.isScythe))),
                new(OpCodes.Brfalse_S)
            };
            matcher.MatchEndForward(scytheCheck)
                .ThrowIfNotMatch("Cannot find instructions for scythe check.");
            var brOp = matcher.Instruction.operand;
            matcher.Start().MatchStartForward(scytheCheck);
            // skip isScythe check
            matcher.Insert(new CodeInstruction(OpCodes.Br, brOp));
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed injecting instructions to enable scythe enchanting.", e);
            return instructions;
        }
    }

    [HarmonyPatch(typeof(MeleeWeapon), nameof(MeleeWeapon.drawTooltip))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> MeleeWeapon_drawTooltip_Transpiler(
        IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // instructions: if (isScythe())
            var scytheCheck = new CodeMatch[]
            {
                new(OpCodes.Ldarg_0),
                new(OpCodes.Callvirt, AccessTools.Method(typeof(Tool), nameof(Tool.isScythe))),
                new(OpCodes.Brtrue)
            };
            matcher.MatchEndForward(scytheCheck)
                .ThrowIfNotMatch("Cannot find instructions for scythe check.")
                .Advance(1);
            var label = generator.DefineLabel();
            matcher.Instruction.labels.Add(label);
            matcher.Start().MatchStartForward(scytheCheck);
            // skip isScythe check
            matcher.Insert(new CodeInstruction(OpCodes.Br, label));
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed injecting instructions to enable scythe tooltip enchantment drawing.", e);
            return instructions;
        }
    }

    [HarmonyPatch(typeof(MeleeWeapon), nameof(MeleeWeapon.getExtraSpaceNeededForTooltipSpecialIcons))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> MeleeWeapon_getExtraSpaceNeededForTooltipSpecialIcons_Transpiler(
        IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: !isScythe()
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(Tool), nameof(Tool.isScythe))),
                new CodeMatch(OpCodes.Brtrue_S)
            );
            // from: !isScythe()
            // to: !ConsumeScytheCheck(isScythe())  [!false]
            matcher.Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ScytheEnchantment), nameof(ConsumeScytheCheck)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed injecting instructions to enable scythe tooltip enchantment drawing.", e);
            return instructions;
        }
    }

    private static bool ConsumeScytheCheck(bool isScythe) => false;
}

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
}

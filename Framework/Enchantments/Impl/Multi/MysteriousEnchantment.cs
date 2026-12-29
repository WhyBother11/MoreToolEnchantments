using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Mysterious")]
[Enchantment]
[HarmonyPatch]
public class MysteriousEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) =>
        item is StardewValley.Tools.Hoe or StardewValley.Tools.Pan or StardewValley.Tools.Axe;

    public override string GetName() => Helper.Translation.Get("enchantment.mysterious.name");

    /// <summary>
    /// Transpiler for GameLocation.digUpArtifactSpot to increase chance of mystery boxes appearing.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.digUpArtifactSpot))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> GameLocation_digUpArtifactSpot_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match close to target code
            matcher.MatchStartForward(new CodeMatch(OpCodes.Ldstr, "sawQiPlane"))
                .ThrowIfNotMatch("Cannot find instructions for loading qi plane mail flag.");
            // match: 0.05 + Game1.player.team.AverageDailyLuck() / 2.0
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldc_R8, 0.05),
                new CodeMatch(OpCodes.Call, AccessTools.PropertyGetter(typeof(Game1), nameof(Game1.player))),
                new CodeMatch(OpCodes.Callvirt, AccessTools.PropertyGetter(typeof(Farmer), nameof(Farmer.team))),
                new CodeMatch(OpCodes.Ldnull),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(FarmerTeam), nameof(FarmerTeam.AverageDailyLuck))),
                new CodeMatch(OpCodes.Ldc_R8, 2.0),
                new CodeMatch(OpCodes.Div),
                new CodeMatch(OpCodes.Add)
            ).ThrowIfNotMatch("Cannot find instructions for calculating mystery box chance.")
                .Advance(1);
            // from: 0.05 + Game1.player.team.AverageDailyLuck() / 2.0
            // to: MysteriousEnchantment.AdjustChance(0.05 + Game1.player.team.AverageDailyLuck() / 2.0)
            matcher.Insert(
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(MysteriousEnchantment), nameof(AdjustChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for multiplying mystery box chance for artifact spot.", e);
            return instructions;
        }
    }
    
    /// <summary>
    /// Transpiler for Pan.getPanItems to increase chance of mystery boxes appearing.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(StardewValley.Tools.Pan), nameof(StardewValley.Tools.Pan.getPanItems))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Pan_getPanItems_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: Utility.tryRollMysteryBox(0.05, random)
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldc_R8, 0.05),
                new CodeMatch(i => i.opcode == OpCodes.Ldloc_S && i.MatchByIndex(4)),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(SUtility), nameof(SUtility.tryRollMysteryBox)))
            ).ThrowIfNotMatch("Cannot find instructions for rolling mystery box.")
                .Advance(1);
            // from: Utility.tryRollMysteryBox(0.05, random)
            // to: Utility.tryRollMysteryBox(MysteriousEnchantment.AdjustChance(0.05), random)
            matcher.Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MysteriousEnchantment), nameof(AdjustChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for multiplying mystery box chance for pan.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Transpiler for Tree.performToolAction to increase chance of mystery boxes appearing when chopping trees.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(Tree), nameof(Tree.performToolAction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Tree_performToolAction_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldc_R8, 0.005),
                new CodeMatch(OpCodes.Ldnull),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(SUtility), nameof(SUtility.tryRollMysteryBox)))
            ).ThrowIfNotMatch("Cannot find instructions for rolling mystery box.")
                .Advance(1);
            matcher.Insert(
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(MysteriousEnchantment), nameof(AdjustChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for multiplying mystery box chance for chopping trees.", e);
            return instructions;
        }
    }

    [HarmonyPatch(typeof(StardewValley.Tools.FishingRod), nameof(StardewValley.Tools.FishingRod.openTreasureMenuEndFunction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> FishingRod_openTreasureMenuEndFunction_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: Utility.tryRollMysteryBox(...)
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldnull),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(SUtility), nameof(SUtility.tryRollMysteryBox)))
            );
            // from: Utility.tryRollMysteryBox(0.08 + Game1.player.team.AverageDailyLuck() / 5.0)
            // to: Utility.tryRollMysteryBox(MysteriousEnchantment.AdjustChance(0.08 + Game1.player.team.AverageDailyLuck() / 5.0)))
            matcher.Insert(
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(MysteriousEnchantment), nameof(AdjustChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for multiplying mystery box chance for treasure chests.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Modify chance of mystery box appearing.
    /// </summary>
    /// <param name="chance">The mystery box chance.</param>
    /// <returns>The modified mystery box chance.</returns>
    private static double AdjustChance(double chance)
    {
        return Utility.CurrentToolHasEnchantment<MysteriousEnchantment>() 
            ? chance * Config.MysteriousChanceMult : chance;
    }
}

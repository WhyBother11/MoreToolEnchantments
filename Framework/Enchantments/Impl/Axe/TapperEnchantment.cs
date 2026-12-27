using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Axe;

[XmlType("Mods_WhyBother11_MTEnch_Tapper")]
[Enchantment]
[HarmonyPatch]
public class TapperEnchantment : AxeEnchantment
{
    
    private static readonly PerScreen<List<Tree>> ValidFallingTrees = new(() => new List<Tree>());
    
    public override string GetName() => Helper.Translation.Get("enchantment.tapper.name");
    
    /// <summary>
    /// Prefix for Tree.performTreeFall to check if tree was chopped by tool with this enchantment and add it to list of
    /// trees to spawn debris for.
    /// </summary>
    /// <param name="__instance">The falling tree.</param>
    /// <param name="t">The player's tool, if any.</param>
    [HarmonyPatch(typeof(Tree), "performTreeFall")]
    [HarmonyPrefix]
    private static void Tree_performTreeFall_Prefix(Tree __instance, Tool? t)
    {
        if (t is not null && t.hasEnchantmentOfType<FungalEnchantment>())
            ValidFallingTrees.Value.Add(__instance);
    }

    /// <summary>
    /// Transpiler for Tree.tickUpdate to spawn tapper product debris once tree fully have fallen.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(Tree), nameof(Tree.tickUpdate))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Tree_tickUpdate_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            return matcher.HandleTreeFallDrops(OnTreeFall)
                .Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for tapper product debris spawn.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Get tapper product of tree and spawn debris of it.
    /// </summary>
    /// <param name="tree">The fallen tree instance.</param>
    /// <param name="tile">The tile of tree.</param>
    private static void OnTreeFall(Tree tree, Vector2 tile)
    {
        if (!ValidFallingTrees.Value.Contains(tree) ||
            Game1.random.NextDouble() >= Config.TapperChance) return;
        var tapperMethod = Helper.Reflection.GetMethod(tree, "TryGetTapperOutput");
        SObject? tapperOutput = null;
        var args = new object?[] { tree.GetData().TapItems, null, Game1.random, 0f, tapperOutput, 0 };
        tapperMethod.Invoke(args);
        var tapperProduct = (SObject?) args[4];
        if (tapperProduct is null)
            return;
        var debrisTile = new Vector2(tile.X + (tree.shakeLeft.Value ? -4 : 4), tile.Y);
        DelayedAction.functionAfterDelay(
            () => Game1.createMultipleObjectDebris(tapperProduct.QualifiedItemId, (int)debrisTile.X, (int)debrisTile.Y, 
                tapperProduct.Stack, tree.Location), 
            100);
    }
}

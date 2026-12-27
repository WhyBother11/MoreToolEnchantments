using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;
using StardewValley.TerrainFeatures;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Axe;

[XmlType("Mods_WhyBother11_MTEnch_Fungal")]
[Enchantment]
[HarmonyPatch]
public class FungalEnchantment : AxeEnchantment
{

    private static readonly PerScreen<List<Tree>> ValidFallingTrees = new(() => new List<Tree>());
    
    public override string GetName() => Helper.Translation.Get("enchantment.fungal.name");
    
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
    /// Transpiler for Tree.tickUpdate to spawn mushroom debris.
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
    /// Try to spawn mushroom tree seed and one of mushroom with mushroom log logic.
    /// </summary>
    /// <param name="tree">The fallen tree instance.</param>
    /// <param name="tile">The tile of tree.</param>
    private static void OnTreeFall(Tree tree, Vector2 tile)
    {
        if (!ValidFallingTrees.Value.Contains(tree)) return;
        var debrisTile = new Vector2(tile.X + (tree.shakeLeft.Value ? -4 : 4), tile.Y);
        if (Game1.random.NextDouble() < Config.FungalMushroomChance)
        {
            var mushroom = SimulateMushroomLogForDrops(tree);
            DelayedAction.functionAfterDelay(
                () => Game1.createMultipleObjectDebris(mushroom.QualifiedItemId, (int)debrisTile.X, (int)debrisTile.Y, 
                    mushroom.Stack, tree.Location), 
                100);
        }
        if (Game1.random.NextDouble() < Config.FungalSeedChance)
        {
            var seed = ItemRegistry.Create("(O)891");
            DelayedAction.functionAfterDelay(
                () => Game1.createMultipleObjectDebris(seed.QualifiedItemId, (int)debrisTile.X, (int)debrisTile.Y, 
                    1, tree.Location), 
                100);
        }
        ValidFallingTrees.Value.Remove(tree);
    }

    private static Item SimulateMushroomLogForDrops(Tree tree)
    {
        var nearbyTrees = new List<Tree>();
        for (var i = 0; i < 5; i++)
        {
            nearbyTrees.Add(tree);
        }
        var mushroomPossibilities = new List<string>();
        foreach (var t in nearbyTrees)
        {
            var mushroomType = (Game1.random.NextBool(0.05) ? "(O)422" : (Game1.random.NextBool(0.15) ? "(O)420" : "(O)404"));
            switch (t.treeType.Value)
            {
                case "2":
                    mushroomType = (Game1.random.NextBool(0.1) ? "(O)422" : "(O)420");
                    break;
                case "1":
                    mushroomType = "(O)257";
                    break;
                case "3":
                    mushroomType = "(O)281";
                    break;
                case "13":
                    mushroomType = "(O)422";
                    break;
            }
            mushroomPossibilities.Add(mushroomType);
        }
        for (var i = 0; i < Math.Max(1, (int)(nearbyTrees.Count * 0.75f)); i++)
        {
            mushroomPossibilities.Add(Game1.random.NextBool(0.05) ? "(O)422" : (Game1.random.NextBool(0.15) ? "(O)420" : "(O)404"));
        }
        var amount = Math.Max(1, Math.Min(3, Game1.random.Next(1, 3) * (nearbyTrees.Count / 2)));
        return ItemRegistry.Create(Game1.random.ChooseFrom(mushroomPossibilities), amount);
    }
}

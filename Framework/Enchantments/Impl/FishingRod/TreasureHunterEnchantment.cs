using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;

[XmlType("Mods_WhyBother11_MTEnch_TreasureHunter")]
[Enchantment]
[HarmonyPatch]
public class TreasureHunterEnchantment : FishingRodEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.treasure-hunter.name");

    /// <summary>
    /// Transpiler for FishingRod.startMinigameEndFunction to adjust treasure chance.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(StardewValley.Tools.FishingRod), nameof(StardewValley.Tools.FishingRod.startMinigameEndFunction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> FishingRod_startMinigameEndFunction_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: Game1.random.NextDouble() < baseChanceForTreasure
            // in: num = ((Game1.random.NextDouble() < baseChanceForTreasure + (double)who.LuckLevel * 0.005 + ((baitId == "(O)703") ? baseChanceForTreasure : 0.0) + extraTreasureChance + who.DailyLuck / 2.0 + (who.professions.Contains(9) ? baseChanceForTreasure : 0.0)) ? 1 : 0);
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldsfld, AccessTools.Field(typeof(Game1), nameof(Game1.random))),
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(Random), nameof(Random.NextDouble))),
                new CodeMatch(OpCodes.Ldsfld, 
                    AccessTools.Field(typeof(StardewValley.Tools.FishingRod), nameof(StardewValley.Tools.FishingRod.baseChanceForTreasure))),
                new CodeMatch()
            );
            // match: '? 1 : 0' at the end
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Clt)
            );
            // insert: ... + TreasureHunterEnchantment.GetChance(this)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(TreasureHunterEnchantment), nameof(GetExtraChance))),
                new CodeInstruction(OpCodes.Add)
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to increase treasure chance.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Transpiler for FishingRod.openTreasureMenuEndFunction to add fish roe.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(StardewValley.Tools.FishingRod),
        nameof(StardewValley.Tools.FishingRod.openTreasureMenuEndFunction))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> FishingRod_openTreasureMenuEndFunction_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: treasures.Add(CreateFish());
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldloc_1),
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Call, AccessTools.Method(
                    typeof(StardewValley.Tools.FishingRod), "CreateFish")),
                new CodeMatch(OpCodes.Callvirt)
            ).ThrowIfNotMatch("Cannot find instructions for creating fish item.")
                .Advance(1);
            var labels = matcher.Instruction.ExtractLabels();
            // insert: TreasureHunterEnchantment.AddRoe(this, treasures)
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(labels),
                new CodeInstruction(OpCodes.Ldloc_1),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(TreasureHunterEnchantment), nameof(AddRoe)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to add fish roe to treasure chest.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Get extra chance for treasure chest appearing.
    /// </summary>
    /// <param name="rod">The <see cref="StardewValley.Tools.FishingRod"/> instance.</param>
    /// <returns>The extra chance.</returns>
    private static double GetExtraChance(StardewValley.Tools.FishingRod rod) => 
        rod.hasEnchantmentOfType<TreasureHunterEnchantment>() ? Config.TreasureHunterChance : 0.0;

    /// <summary>
    /// Add roe item to the treasure chest items.
    /// </summary>
    /// <param name="rod">The <see cref="StardewValley.Tools.FishingRod"/> instance.</param>
    /// <param name="treasures">The list of items in treasure chest.</param>
    private static void AddRoe(StardewValley.Tools.FishingRod rod, List<Item> treasures)
    {
        if (!rod.hasEnchantmentOfType<TreasureHunterEnchantment>()) return;
        var createFishMethod = Helper.Reflection.GetMethod(rod, "CreateFish");
        var fish = createFishMethod.Invoke<Item>();
        var objectData = ItemRegistry.GetObjectTypeDefinition();
        var basePrice = Game1.objectData[rod.whichFish.LocalItemId].Price;
        var floatAmount = (float)Config.TreasureHunterBasePrice / basePrice;
        if (objectData.CanHaveRoe(fish) && Game1.random.NextDouble() < floatAmount)
        {
            var roe = objectData.CreateFlavoredRoe(fish as SObject);
            roe.Stack = floatAmount <= 1f 
                ? 1 : Math.Min(Config.TreasureHunterMaxRoeAmount, (int)Math.Round(floatAmount));
            treasures.Add(roe);
        }
    }
}

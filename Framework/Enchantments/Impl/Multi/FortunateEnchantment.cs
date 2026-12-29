using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Fortunate")]
[Enchantment]
[HarmonyPatch]
public class FortunateEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) => item is StardewValley.Tools.Pickaxe or StardewValley.Tools.Pan;

    public override string GetName() => Helper.Translation.Get("enchantment.fortunate.name");

    /// <summary>
    /// Transpiler for GameLocation.breakStone to find every object debris spawning, check the spawned item and add extra
    /// debris, if necessary.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(GameLocation), "breakStone")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> GameLocation_breakStone_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            while (true)
            {
                // find every createMultipleObjectDebris call
                matcher.MatchEndForward(
                    new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Game1), nameof(Game1.createMultipleObjectDebris),
                        new []{ typeof(string), typeof(int), typeof(int), typeof(int), typeof(long), typeof(GameLocation) }))
                );
                if (matcher.IsInvalid) break;
                // get object id for every createMultipleObjectDebris call
                matcher.MatchStartBackwards(
                    new CodeMatch(OpCodes.Ldstr));
                var objectId = (string) matcher.Instruction.operand;
                matcher.MatchEndForward(
                    new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Game1), nameof(Game1.createMultipleObjectDebris),
                        new []{ typeof(string), typeof(int), typeof(int), typeof(int), typeof(long), typeof(GameLocation) }))
                ).Advance(1);
                matcher.Insert(
                    new CodeInstruction(OpCodes.Ldstr, objectId),
                    new CodeInstruction(OpCodes.Ldarg_2),
                    new CodeInstruction(OpCodes.Ldarg_3),
                    new CodeInstruction(OpCodes.Ldarg_S, 5),
                    new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(FortunateEnchantment), nameof(TrySpawnExtraItemDebris)))
                );
            }
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to spawn extra ores or gem.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Postfix for Pan.getPanItems to adjust quantity of panned items, if necessary.
    /// </summary>
    /// <param name="location">The location of panning spot.</param>
    /// <param name="who">The player who panned.</param>
    /// <param name="__result">The result list of panned items.</param>
    [HarmonyPatch(typeof(StardewValley.Tools.Pan), nameof(StardewValley.Tools.Pan.getPanItems))]
    [HarmonyPostfix]
    private static void Pan_getPanItems_Postfix(GameLocation location, Farmer who, List<Item> __result)
    {
        var random = SUtility.CreateRandom(location.orePanPoint.X, location.orePanPoint.Y * 1000.0, Game1.stats.DaysPlayed, 
            who.stats.Get("TimesPanned") * 77);
        if (!Utility.CurrentToolHasEnchantment<FortunateEnchantment>()) return;
        foreach (var item in __result)
        {
            if (random.NextDouble() >= Config.FortunateChance)
                continue;
            if (item.HasContextTag("ore_item"))
                item.Stack += random.NextBool() ? 1 : 2;
            if (item is SObject { Category: SObject.GemCategory })
                item.Stack += 1;
        }
    }

    /// <summary>
    /// Try to spawn extra debris if <paramref name="itemId"/> corresponds to ore or gem item.
    /// </summary>
    /// <param name="itemId">The item ID used to spawn debris.</param>
    /// <param name="x">The debris X coordinate.</param>
    /// <param name="y">The debris Y coordinate.</param>
    /// <param name="r">The random to use.</param>
    private static void TrySpawnExtraItemDebris(string itemId, int x, int y, Random r)
    {
        if (!Utility.CurrentToolHasEnchantment<FortunateEnchantment>() ||
            r.NextDouble() >= Config.FortunateChance) return;
        var item = ItemRegistry.Create(itemId);
        if (item.HasContextTag("ore_item")) 
            Game1.createMultipleObjectDebris(ItemRegistry.QualifyItemId(itemId), x, y, r.NextBool() ? 1 : 2);
        if (item is SObject { Category: SObject.GemCategory })
            Game1.createMultipleObjectDebris(ItemRegistry.QualifyItemId(itemId), x, y, 1);
    }
}

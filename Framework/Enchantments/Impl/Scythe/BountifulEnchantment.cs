using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Objects;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;

[XmlType("Mods_WhyBother11_MTEnch_Bountiful")]
[Enchantment]
[HarmonyPatch]
public class BountifulEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) => item is Tool tool && tool.isScythe();
    
    public override string GetName() => Helper.Translation.Get("enchantment.bountiful.name");

    [HarmonyPatch(typeof(Crop), nameof(Crop.harvest))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Crop_harvest_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: harvestMethod == HarvestMethod.Scythe
            matcher.MatchStartForward(
                new CodeMatch(i => i.opcode == OpCodes.Ldloc_S && i.MatchByIndex(17)),
                new CodeMatch(OpCodes.Ldc_I4_1),
                new CodeMatch(OpCodes.Ceq)
            ).ThrowIfNotMatch("Cannot find instructions for harvest method equality to scythe.");
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Game1), nameof(Game1.createItemDebris))),
                new CodeMatch(OpCodes.Pop)
            ).ThrowIfNotMatch("Cannot find instructions for harvest method equality to scythe.")
                .Advance(1);
            // insert: BountifulEnchantment.TrySpawnCropDebris(this, r)
            var labels = matcher.Instruction.ExtractLabels();
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(labels),
                new CodeInstruction(OpCodes.Ldloc_S, 10),
                new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(BountifulEnchantment), nameof(TrySpawnCropDebris)))
            );
            foreach (var codeInstruction in matcher.Instructions())
            {
                File.AppendAllText("/home/dmitry/desktop/brobro.txt", codeInstruction + "\n");
            }
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions to try get extra harvest.", e);
            return instructions;
        }
    }

    private static void TrySpawnCropDebris(Crop crop, Random r, int xTile, int yTile)
    {
        if (!Utility.CurrentToolHasEnchantment<BountifulEnchantment>() || r.NextDouble() >= Config.BountifulChance)
            return;
        var cropId = crop.indexOfHarvest.Value;
        var cropItem = crop.programColored.Value 
            ? new ColoredObject(cropId, 1, crop.tintColor.Value) 
            : ItemRegistry.Create(cropId);
        Game1.createItemDebris(cropItem, new Vector2(xTile * 64 + 32, yTile * 64 + 32), -1);
    }
}

using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;
using StardewValley.GameData.Locations;
using StardewValley.GameData.Objects;
using StardewValley.Internal;
using StardewValley.ItemTypeDefinitions;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Hoe;

[XmlType("Mods_WhyBother11_MTEnch_Paleontologist")]
[Enchantment]
[HarmonyPatch]
public class PaleontologistEnchantment : HoeEnchantment
{
    
    public override string GetName() => Helper.Translation.Get("enchantment.paleontologist.name");

    /// <summary>
    /// Transpiler for GameLocation.digUpArtifactSpot to increase chance for bone fragment for dug artifact spot.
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
            // match: drop.Chance
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldfld),
                new CodeMatch(OpCodes.Callvirt, AccessTools.PropertyGetter(typeof(ArtifactSpotDropData), nameof(ArtifactSpotDropData.Chance)))
            ).ThrowIfNotMatch("Cannot find instructions for getting artifact spot drop data chance.");
            var fieldInfo = (FieldInfo) matcher.Instruction.operand;
            matcher.Advance(2);
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldloc_S, 10),
                new CodeInstruction(OpCodes.Ldfld, fieldInfo),
                new CodeInstruction(OpCodes.Ldarg_3),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PaleontologistEnchantment), nameof(AdjustBoneFragmentChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for increasing chance for bone fragments.", e);
            return instructions;
        }
    }

    [HarmonyPatch(typeof(ItemQueryResolver.DefaultResolvers),
        nameof(ItemQueryResolver.DefaultResolvers.RANDOM_ARTIFACT_FOR_DIG_SPOT))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> ItemQueryResolver_DefaultResolvers_RANDOM_ARTIFACT_FOR_DIG_SPOT(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match: random.NextBool((float)chanceMultiplier * chance)
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Ldloc_2),
                new CodeMatch(OpCodes.Conv_R4),
                new CodeMatch(i => i.opcode == OpCodes.Ldloc_S && i.MatchByIndex(6)),
                new CodeMatch(OpCodes.Mul),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(RandomExtensions), nameof(RandomExtensions.NextBool), 
                    new [] { typeof(Random), typeof(float) })) 
            ).ThrowIfNotMatch("Cannot find instructions for multiplying base chance.");
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldloc_S, 4),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(PaleontologistEnchantment), nameof(AdjustBoneArtifactChance)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for increasing chance of bone artifacts.", e);
            return instructions;
        }
    }

    private static double AdjustBoneFragmentChance(double chance, ArtifactSpotDropData data, Farmer who)
    {
        if (who.CurrentTool is null || !who.CurrentTool.hasEnchantmentOfType<PaleontologistEnchantment>() ||
            data.ItemId is not "(O)881")
            return chance;
        return chance * Config.PaleontologistChanceMult;
    }

    private static double AdjustBoneArtifactChance(double chance, ParsedItemData data, ItemQueryContext context)
    {
        var player = context.Player ?? Game1.player;
        if (player.CurrentTool is null || !player.CurrentTool.hasEnchantmentOfType<PaleontologistEnchantment>() ||
            data.RawData is not ObjectData objectData ||
            !objectData.ContextTags.Contains("bone_item") && data.ItemId is not "107")
        {
            return chance;
        }
        return chance * Config.PaleontologistChanceMult;
    }
}

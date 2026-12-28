using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Restoring")]
[Enchantment]
[HarmonyPatch]
public class RestoringEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) => item is StardewValley.Tools.Hoe or StardewValley.Tools.Pan;

    public override string GetName() => Helper.Translation.Get("enchantment.restoring.name");
    
    /// <summary>
    /// Transpiler for GameLocation.digUpArtifactSpot to increase artifact quality.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.digUpArtifactSpot))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> GameLocation_digUpArtifactSpot_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            return matcher
                .HandleArtifactSpotItem(IncreaseArtifactQuality)
                .Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for extra doll artifacts.", e);
            return instructions;
        }
    }

    [HarmonyPatch(typeof(StardewValley.Tools.Pan), nameof(StardewValley.Tools.Pan.getPanItems))]
    [HarmonyPostfix]
    private static void Pan_getPanItems_Postfix(StardewValley.Tools.Pan __instance, List<Item> __result)
    {
        if (__instance.hasEnchantmentOfType<RestoringEnchantment>()) return;
        foreach (var item in __result)
        {
            if (!item.IsArtifact(out var artifact)) continue;
            IncreaseQuality(artifact);
        }
    }

    public static void IncreaseArtifactQuality(Item item, GameLocation loc, int tileX, int tileY)
    {
        if (!item.IsArtifact(out var artifact) || !Utility.CurrentToolHasEnchantment<RestoringEnchantment>()) return;
        IncreaseQuality(artifact);
    }

    private static void IncreaseQuality(Item artifact)
    {
        if (artifact.Quality < SObject.highQuality && Game1.random.NextDouble() < Config.RestoringGoldChance)
        {
            artifact.Quality = SObject.highQuality;
            return;
        }
        if (artifact.Quality < SObject.medQuality && Game1.random.NextDouble() < Config.RestoringSilverChance)
        {
            artifact.Quality = SObject.medQuality;
        }
    }
}

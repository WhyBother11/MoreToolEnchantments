using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Tools;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Multi;

[XmlType("Mods_WhyBother11_MTEnch_Restoring")]
[Enchantment]
[HarmonyPatch]
public class RestoringEnchantment : BaseEnchantment
{
    public override bool CanApplyTo(Item item) => item is StardewValley.Tools.Hoe or Pan;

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

    public static void IncreaseArtifactQuality(Item item, GameLocation loc, int tileX, int tileY)
    {
        if (!item.IsArtifact(out var artifact) || !Utility.CurrentToolHasEnchantment<RestoringEnchantment>()) return;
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

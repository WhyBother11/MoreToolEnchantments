using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Hoe;

[XmlType("Mods_WhyBother11_MTEnch_DollLover")]
[Enchantment]
[HarmonyPatch]
public class DollLoverEnchantment : HoeEnchantment
{

    private const string StrangeDoll1QualifiedId = "(O)126";
    private const string StrangeDoll2QualifiedId = "(O)127";
    private const string AncientDollQualifiedId = "(O)103";
    
    public override string GetName() => Helper.Translation.Get("enchantment.doll-lover.name");

    /// <summary>
    /// Transpiler for GameLocation.digUpArtifactSpot to spawn dolls for dug artifact spot.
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
                .HandleArtifactSpotItem(SpawnDoll)
                .Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed to inject instructions for extra doll artifacts.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Try to spawn one of the dolls.
    /// </summary>
    /// <param name="item">The item from artifact spot.</param>
    /// <param name="loc">The location of artifact spot.</param>
    /// <param name="tileX">The X coordinate for spawn tile.</param>
    /// <param name="tileY">The Y coordinate for spawn tile.</param>
    private static void SpawnDoll(Item item, GameLocation loc, int tileX, int tileY)
    {
        if (!item.IsArtifact(out _) || !Utility.CurrentToolHasEnchantment<DollLoverEnchantment>())
            return;
        var position = new Vector2(tileX * Game1.tileSize, tileY * Game1.tileSize);
        if (Game1.random.NextDouble() < Config.DollLoverStrangeChance)
        {
            var doll = Game1.random.NextBool()
                ? ItemRegistry.Create(StrangeDoll1QualifiedId)
                : ItemRegistry.Create(StrangeDoll2QualifiedId);
            Game1.createItemDebris(doll, position, Game1.random.Next(4), loc);
            return;
        }
        if (Game1.random.NextDouble() < Config.DollLoverAncientChance)
        {
            var doll = ItemRegistry.Create(AncientDollQualifiedId);
            Game1.createItemDebris(doll, position, Game1.random.Next(4), loc);
        }
    }
}

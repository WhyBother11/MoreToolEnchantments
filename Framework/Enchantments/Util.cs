using System.Reflection.Emit;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;

namespace MoreToolEnchantments.Framework.Enchantments;

public delegate void ArtifactSpotItemHandler(Item item, GameLocation loc, int tileX, int tileY);

public delegate void FallenTreeHandler(Tree tree, Vector2 tile);

public delegate void WateredTileHandler(GameLocation loc, Vector2 tile);

public static class Util
{
    public static CodeMatcher HandleArtifactSpotItem(this CodeMatcher matcher, ArtifactSpotItemHandler handler)
    {
        // match: if (item == null) { continue; }
        matcher.MatchEndForward(
            new CodeMatch(i => i.opcode == OpCodes.Ldloc_S && i.MatchByIndex(11)),
            new CodeMatch(OpCodes.Brfalse)
        ).ThrowIfNotMatch("Cannot find instructions for item null check.")
            .Advance(1);
        // insert: handler.Invoke(item)
        var labels = matcher.Instruction.ExtractLabels();
        matcher.Insert(
            new CodeInstruction(OpCodes.Ldloc_S, 11).WithLabels(labels),
            new CodeInstruction(OpCodes.Ldarg_0),
            new CodeInstruction(OpCodes.Ldarg_1),
            new CodeInstruction(OpCodes.Ldarg_2),
            new CodeInstruction(OpCodes.Call, handler.Method)
        );
        return matcher;
    }

    public static CodeMatcher HandleTreeFallDrops(this CodeMatcher matcher, FallenTreeHandler handler)
    {
        // match around: location.localSound("leafrustle")
        matcher.MatchStartForward(
            new CodeMatch(OpCodes.Ldstr, "leafrustle")
        ).ThrowIfNotMatch("Cannot find instructions to play 'leafrustle' sound.");
        // match: if ((double)Math.Abs(shakeRotation) > Math.PI / 2.0)
        matcher.MatchEndForward(
            new CodeMatch(OpCodes.Ldarg_0),
            new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(Tree), nameof(Tree.shakeRotation))),
            new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Math), nameof(Math.Abs), new []{ typeof(float) })),
            new CodeMatch(OpCodes.Conv_R8),
            new CodeMatch(OpCodes.Ldc_R8, Math.PI / 2.0),
            new CodeMatch(OpCodes.Ble_Un)
        ).ThrowIfNotMatch("Cannot find instructions for falling tree rotation check.");
        var labels = matcher.Advance(1).Instruction.ExtractLabels();
        // insert: handler.Invoke(this, tile)
        matcher.Insert(
            new CodeInstruction(OpCodes.Ldarg_0).WithLabels(labels),
            new CodeInstruction(OpCodes.Ldloc_1),
            new CodeInstruction(OpCodes.Call, handler.Method)
        );
        return matcher;
    }
    
    [HarmonyPatch(typeof(WateringCan), nameof(WateringCan.DoFunction))]
    [HarmonyTranspiler]
    public static CodeMatcher HandleWateredTile(this CodeMatcher matcher, WateredTileHandler handler)
    {
        // match: location.performToolAction(this, (int)tileLocation.X, (int)tileLocation.Y);
        matcher.MatchEndForward(
            new CodeMatch(OpCodes.Callvirt,
                AccessTools.Method(typeof(GameLocation), nameof(GameLocation.performToolAction))),
            new CodeMatch(OpCodes.Pop)
        ).ThrowIfNotMatch("Cannot find instructions for performing tool action on location tile.")
            .Advance(1);
        // insert handler.Invoke(location, tileLocation)
        matcher.Insert(
            new CodeInstruction(OpCodes.Ldarg_1),
            new CodeInstruction(OpCodes.Ldloc_S, 5),
            new CodeInstruction(OpCodes.Call, handler.Method)
        );
        return matcher;
    }
}

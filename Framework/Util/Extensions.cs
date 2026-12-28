using System.Diagnostics.CodeAnalysis;
using StardewValley;

namespace MoreToolEnchantments.Framework.Util;

public static class Extensions
{
    public static bool IsArtifact(this Item item, [MaybeNullWhen(false)] out SObject artifact)
    {
        if (item is not SObject { Type: "Arch" } obj)
        {
            artifact = null;
            return false;
        }
        artifact = obj;
        return true;
    }

    public static bool IsSeeds(this Item item, [MaybeNullWhen(false)] out SObject seeds)
    {
        if (item is not SObject { Type: "Seeds" } obj)
        {
            seeds = null;
            return false;
        }
        seeds = obj;
        return true;
    }
}

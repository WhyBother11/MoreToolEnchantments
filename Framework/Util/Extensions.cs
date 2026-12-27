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
}

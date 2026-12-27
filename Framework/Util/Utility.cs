using System.Reflection.Emit;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Framework.Util;

public static class Utility
{
    /// <summary>
    /// Prepend mod id to given <paramref name="str"/>.
    /// </summary>
    /// <param name="str">String to prepend id to.</param>
    /// <returns><paramref name="str"/> with prepended mod id.</returns>
    public static string PrependId(this string str) => $"{Id}_{str}";
    
    public static bool MatchByIndex(this CodeInstruction codeInstruction, int index)
    {
        if (codeInstruction.operand is int idx) return idx == index;
        if (codeInstruction.operand is byte bIdx) return bIdx == (byte) index;
        if (codeInstruction.operand is LocalBuilder lb) return lb.LocalIndex == index;
        throw new ArgumentException($"Operand {codeInstruction.operand.GetType()} is not supported");
    }

    public static bool CurrentToolHasEnchantment<T>() where T : BaseEnchantment
    {
        var tool = Game1.player.CurrentTool;
        return tool is not null && tool.hasEnchantmentOfType<T>();
    }
    
    /// <summary>
    /// Check if any button combination in <paramref name="keybinds"/> equals given <paramref name="buttons"/>, ignoring
    /// order of pressed buttons.
    /// </summary>
    /// <param name="keybinds">The keybinds.</param>
    /// <param name="buttons">The pressed buttons.</param>
    /// <returns>Whether <paramref name="buttons"/> are included in <paramref name="keybinds"/>.</returns>
    public static bool AnyEquals(this KeybindList keybinds, params SButton[] buttons)
    {
        foreach (var keybind in keybinds.Keybinds)
        {
            if (keybind.Buttons.ToHashSet().SequenceEqual(buttons))
            {
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// Check if any button combination in <paramref name="keybinds"/> equals given <paramref name="buttons"/>, ignoring
    /// order of pressed buttons.
    /// </summary>
    /// <param name="keybinds">The keybinds.</param>
    /// <param name="buttons">The pressed buttons.</param>
    /// <returns>Whether <paramref name="buttons"/> are included in <paramref name="keybinds"/>.</returns>
    public static bool AnyEquals(this KeybindList keybinds, List<SButton> buttons)
    {
        return keybinds.AnyEquals(buttons.ToArray());
    }
}

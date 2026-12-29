using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Framework.Commands.Impl;

[Command]
public class RemoveCommand : ICommand
{
    public string Name => "remove";
    
    public string Documentation =>
        @"
Removed enchantments as specified.

Usage: wb11.mtench remove [thisTool] [all]

- thisTool: bool value, whether enchantments should be removed only for currently selected tool. Default to false.
- all: bool value, whether all enchantments should be removed, otherwise removes only this mod's enchantments. Defaults to false.
        ";

    public void Execute(string command, string[] args)
    {
        ArgUtility.TryGetOptionalBool(args, 0, out var thisTool, out _);
        ArgUtility.TryGetOptionalBool(args, 1, out var all, out _);
        if (thisTool)
        {
            var tool = Game1.player.CurrentTool;
            if (tool is null) return;
            foreach (var enchantment in tool.enchantments)
            {
                TryRemove(enchantment, tool);
            }
            return;
        }
        SUtility.ForEachItem(item =>
        {
            if (item is not Tool tool) return true;
            foreach (var enchantment in tool.enchantments)
            {
                TryRemove(enchantment, tool);
            }
            return true;
        });
        return;
        void TryRemove(BaseEnchantment enchantment, Tool tool)
        {
            if (enchantment.IsForge() || enchantment.IsSecondaryEnchantment()) return;
            if (!all && !Enchantments.Enchantments.ModEnchantments.Contains(enchantment))
                return;
            tool.RemoveEnchantment(enchantment);
        }
    }
}

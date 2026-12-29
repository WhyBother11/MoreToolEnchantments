using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;

namespace MoreToolEnchantments.Framework.Commands.Impl;

[Command]
public class RerollCommand : ICommand
{
    public string Name => "reroll";
    
    public string Documentation =>
        @"
Reroll enchantments as specified, into other ones.

Usage: wb11.mtench reroll [thisTool] [all] [excludeMod]

- thisTool: bool value, whether enchantments should be rerolled only for currently selected tool. Default to false.
- all: bool value, whether all enchantments should be rerolled, otherwise rerolls only this mod's enchantments. Defaults to false.
- excludeMod: bool value, whether this mod's enchantments should be excluded when rerolling. Defaults to true.
        ";

    public void Execute(string command, string[] args)
    {
        ArgUtility.TryGetOptionalBool(args, 0, out var thisTool, out _);
        ArgUtility.TryGetOptionalBool(args, 1, out var all, out _);
        ArgUtility.TryGetOptionalBool(args, 2, out var excludeMod, out _, true);
        if (thisTool)
        {
            var tool = Game1.player.CurrentTool;
            if (tool is null) return;
            foreach (var enchantment in tool.enchantments)
            {
                TryReroll(enchantment, tool);
            }
            return;
        }
        SUtility.ForEachItem(item =>
        {
            if (item is not Tool tool) return true;
            foreach (var enchantment in tool.enchantments)
            {
                TryReroll(enchantment, tool);
            }
            return true;
        });
        return;
        void TryReroll(BaseEnchantment enchantment, Tool tool)
        {
            if (enchantment.IsForge() || enchantment.IsSecondaryEnchantment()) return;
            if (!all && !Enchantments.Enchantments.ModEnchantments.Contains(enchantment))
                return;
            var availableEnchantments = BaseEnchantment.GetAvailableEnchantmentsForItem(tool);
            if (excludeMod)
                availableEnchantments = availableEnchantments
                    .Where(e => !Enchantments.Enchantments.ModEnchantments.Contains(e))
                    .ToList();
            tool.RemoveEnchantment(enchantment);
            if (!availableEnchantments.Any()) return;
            tool.AddEnchantment(Game1.random.ChooseFrom(availableEnchantments));
        }
    }
}

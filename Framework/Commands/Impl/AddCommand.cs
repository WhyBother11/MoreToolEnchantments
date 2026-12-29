using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Extensions;

namespace MoreToolEnchantments.Framework.Commands.Impl;

[Command]
public class AddCommand : ICommand
{
    public string Name => "add";
    
    public string Documentation =>
        @"
Add enchantments as specified on tools that don't have one.

Usage: wb11.mtench add [thisTool] [excludeMod]

- thisTool: bool value, whether enchantments should be added only for currently selected tool. Default to false.
- excludeMod: bool value, whether this mod's enchantments should be excluded when adding. Defaults to false.
        ";

    public void Execute(string command, string[] args)
    {
        ArgUtility.TryGetOptionalBool(args, 0, out var thisTool, out _);
        ArgUtility.TryGetOptionalBool(args, 1, out var excludeMod, out _);
        if (thisTool)
        {
            var tool = Game1.player.CurrentTool;
            if (tool is null) return;
            TryAdd(tool);
            return;
        }
        SUtility.ForEachItem(item =>
        {
            if (item is not Tool tool) return true;
            TryAdd(tool);
            return true;
        });
        return;
        void TryAdd(Tool tool)
        {
            var enchantments = tool.enchantments
                .Where(e => !e.IsForge() && !e.IsSecondaryEnchantment())
                .ToList();
            if (enchantments.Any()) return;
            var availableEnchantments = BaseEnchantment.GetAvailableEnchantmentsForItem(tool);
            if (excludeMod)
                availableEnchantments = availableEnchantments
                    .Where(e => !Enchantments.Enchantments.ModEnchantments.Contains(e))
                    .ToList();
            if (!availableEnchantments.Any()) return;
            tool.AddEnchantment(Game1.random.ChooseFrom(availableEnchantments));
        }
    }
}
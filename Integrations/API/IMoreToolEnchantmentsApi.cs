using StardewValley;

namespace MoreToolEnchantments.Integrations.API;

public interface IMoreToolEnchantmentsApi
{
    
    /// <summary>
    /// Get the config of the mod (needed ModConfig fields should also be copied into some interface).
    /// </summary>
    public ModConfig Config { get; }
    
    /// <summary>
    /// Whether <paramref name="tool"/> has enchantment with name equal to <paramref name="enchantmentName"/>. The enchantment
    /// name is just the name of corresponding class with no 'Enchantment' part. For example, to get whether tool has
    /// DollLoverEnchantment, one should pass 'DollLover' as <paramref name="enchantmentName"/>.
    /// </summary>
    /// <param name="tool">The tool to check.</param>
    /// <param name="enchantmentName">The name of enchantment.</param>
    /// <returns>Whether tool has given enchantment.</returns>
    public bool HasEnchantment(Tool tool, string enchantmentName);
}

using System.Xml.Serialization;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Menus;
using Utility = MoreToolEnchantments.Framework.Util.Utility;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;

[XmlType("Mods_WhyBother11_MTEnch_Relaxing")]
[Enchantment]
[Registrable]
public class RelaxingEnchantment : FishingRodEnchantment
{
    public override string GetName() => Helper.Translation.Get("enchantment.relaxing.name");

    public static void Register()
    {
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked_RestoreStamina;
    }

    /// <summary>
    /// Add stamina to player, if necessary.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">See <see cref="UpdateTickedEventArgs"/>.</param>
    private static void OnUpdateTicked_RestoreStamina(object? sender, UpdateTickedEventArgs e)
    {
        var player = Game1.player;
        if (!e.IsMultipleOf(30) || !player.UsingTool || !Utility.CurrentToolHasEnchantment<RelaxingEnchantment>() ||
            Game1.activeClickableMenu is BobberBar)
            return;
        player.Stamina += Config.RelaxingRestoreStamina;
    }
}

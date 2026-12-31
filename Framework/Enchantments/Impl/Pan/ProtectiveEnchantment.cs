using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.GameData.Buffs;
using StardewValley.Menus;
using StardewValley.Monsters;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.Pan;

[XmlType("Mods_WhyBother11_MTEnch_Protective")]
[Enchantment]
[HarmonyPatch]
[Registrable]
public class ProtectiveEnchantment : PanEnchantment
{
    private static readonly string HasEnchantmentModDataKey = "ProtectiveEnchantment".PrependId();
    private const string HasEnchantmentModDataValue = "true";

    private static readonly string ProtectedBuffId = "Protected".PrependId();

    private static readonly PerScreen<int> ProtectiveProcTimer = new (() => 0);

    private const int BaseTicks = 20;
    
    public override string GetName() => Helper.Translation.Get("enchantment.protective.name");
    
    public static void Register()
    {
        Helper.Events.Content.AssetRequested += OnAssetRequested;
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked_UpdateTimer;
    }

    private static void OnUpdateTicked_UpdateTimer(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        if (ProtectiveProcTimer.Value > 0)
            ProtectiveProcTimer.Value -= BaseTicks;
    }
    
    /// <summary>
    /// Add Protected buff data to Data/Buffs.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">See <see cref="AssetRequestedEventArgs"/>.</param>
    private static void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Buffs"))
        {
            e.Edit(asset =>
            {
                var editor = asset.AsDictionary<string, BuffData>();
                editor.Data[ProtectedBuffId] = new BuffData
                {
                    DisplayName = Helper.Translation.Get("buff.protected.name"),
                    Description = Helper.Translation.Get("buff.protected.description"),
                    Duration = -2,
                    IconTexture = Path.Combine("TileSheets", "BuffsIcons"),
                    IconSpriteIndex = 10,
                    Effects = new BuffAttributesData
                    {
                        Defense = Config.ProtectiveDefenseBonus,
                        Immunity = Config.ProtectiveImmunityBonus
                    }
                };
            });
        }
    }

    /// <summary>
    /// Postfix for Utility.PerformSpecialItemPlaceReplacement to check if item to be placed in inventory slot is one of
    /// pans.
    /// </summary>
    /// <param name="placedItem">The placed in inventory slot item.</param>
    /// <param name="__result"></param>
    [HarmonyPatch(typeof(SUtility), nameof(SUtility.PerformSpecialItemPlaceReplacement))]
    [HarmonyPostfix]
    private static void Utility_PerformSpecialItemPlaceReplacement_Postfix(Item? placedItem, Item? __result)
    {
        if (placedItem?.QualifiedItemId is "(T)Pan" or "(T)SteelPan" or "(T)GoldPan" or "(T)IridiumPan" &&
            __result is not null && placedItem is StardewValley.Tools.Pan pan && pan.hasEnchantmentOfType<ProtectiveEnchantment>())
        {
            __result.modData[HasEnchantmentModDataKey] = HasEnchantmentModDataValue;
        }
    }

    /// <summary>
    /// Postfix for Item.onEquip to add Protected buff if pan hat is equipped.
    /// </summary>
    /// <param name="__instance">The equipped item.</param>
    /// <param name="who">The player who equipped item.</param>
    [HarmonyPatch(typeof(Item), nameof(Item.onEquip))]
    [HarmonyPostfix]
    private static void Item_onEquip_Postfix(Item __instance, Farmer who)
    {
        if (__instance.modData.TryGetValue(HasEnchantmentModDataKey, out var value) && 
            value is HasEnchantmentModDataValue)
        {
            who.applyBuff(ProtectedBuffId);
        }
    }
    
    /// <summary>
    /// Postfix for Item.onUnequip to remove Protected buff if pan hat is unequipped.
    /// </summary>
    /// <param name="__instance">The unequipped item.</param>
    /// <param name="who">The player who unequipped item.</param>
    [HarmonyPatch(typeof(Item), nameof(Item.onUnequip))]
    [HarmonyPostfix]
    private static void Item_onUnequip_Postfix(Item __instance, Farmer who)
    {
        if (__instance.modData.TryGetValue(HasEnchantmentModDataKey, out var value) && 
            value is HasEnchantmentModDataValue)
        {
            who.buffs.Remove(ProtectedBuffId);
            __instance.modData[HasEnchantmentModDataKey] = null;
        }
    }

    /// <summary>
    /// Prefix for Farmer.takeDamage to try to nullify and reflect the received damage.
    /// </summary>
    /// <param name="__instance">The farmer about to be damaged.</param>
    /// <param name="damage">The damage amount.</param>
    /// <param name="damager">The attacking monster, if any.</param>
    /// <returns>Whether original method should be run.</returns>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.takeDamage))]
    [HarmonyPrefix]
    private static bool Farmer_takeDamage_Prefix(Farmer __instance, int damage, Monster? damager)
    {
        if (Game1.eventUp || __instance.IsDedicatedPlayer || __instance.FarmerSprite.isPassingOut() || 
            (__instance.isInBed.Value && Game1.activeClickableMenu != null && Game1.activeClickableMenu is ReadyCheckDialog))
        {
            // the game would exit any way
            return false;
        }
        if (ProtectiveProcTimer.Value > 0 || damager is null || !__instance.hasBuff(ProtectedBuffId))
            return true;
        ProtectiveProcTimer.Value = (int)(Config.ProtectiveProcCooldown * 60);
        __instance.playNearbySoundAll("parry");
        Rumble.rumble(0.75f, 150f);
        var adjustedDamage = (int)(damage * Config.ProtectiveProcDamageMult);
        damager.Health -= adjustedDamage;
        var loc = damager.currentLocation;
        if (damager.Health <= 0)
        {
            damager.deathAnimation();
        }
        loc.removeDamageDebris(damager);
        loc.debris.Add(new Debris(adjustedDamage, 
            new Vector2(damager.GetBoundingBox().Center.X + 16, damager.GetBoundingBox().Center.Y), 
            new Color(255, 130, 0), 1f, damager));
        __instance.temporarilyInvincible = true;
        __instance.flashDuringThisTemporaryInvincibility = false;
        __instance.temporaryInvincibilityTimer = 0;
        __instance.currentTemporaryInvincibilityDuration = 1200;
        return false;
    }
}

using System.Xml.Serialization;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.GameData.Buffs;
using StardewValley.Locations;
using StardewValley.TerrainFeatures;

namespace MoreToolEnchantments.Framework.Enchantments.Impl.WateringCan;

[XmlType("Mods_WhyBother11_MTEnch_Speedy")]
[Enchantment]
[HarmonyPatch]
[Registrable]
public class SpeedyEnchantment : WateringCanEnchantment
{

    public static readonly string SpeedyBuffId = "Speedy".PrependId();
    
    public override string GetName() => Helper.Translation.Get("enchantment.speedy.name");

    public static void Register()
    {
        Helper.Events.Content.AssetRequested += OnAssetRequested;
    }

    private static void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Buffs"))
        {
            e.Edit(asset =>
            {
                var editor = asset.AsDictionary<string, BuffData>();
                editor.Data[SpeedyBuffId] = new BuffData
                {
                    DisplayName = Helper.Translation.Get("buff.speedy.name"),
                    Description = Helper.Translation.Get("buff.speedy.description"),
                    Duration = (int)(Config.SpeedyDuration * 1000),
                    IconTexture = Path.Combine("TileSheets", "BuffsIcons"),
                    IconSpriteIndex = 9,
                    Effects = new BuffAttributesData { Speed = Config.SpeedySpeed }
                };
            });
        }
    }

    [HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.performToolAction))]
    [HarmonyPostfix]
    private static void HoeDirt_performToolAction_Postfix(Tool t)
    {
        if (t.hasEnchantmentOfType<SpeedyEnchantment>())
        {
            Game1.player.applyBuff(SpeedyBuffId);
        }
    }

    [HarmonyPatch(typeof(VolcanoDungeon), nameof(VolcanoDungeon.performToolAction))]
    [HarmonyPrefix]
    private static void VolcanoDungeon_performToolAction_Postfix(VolcanoDungeon __instance, Tool t,
        int tileX, int tileY)
    {
        if (__instance.level.Value != 5 && t is StardewValley.Tools.WateringCan &&
            t.hasEnchantmentOfType<SpeedyEnchantment>() && __instance.isTileOnMap(new Vector2(tileX, tileY)) && 
            __instance.waterTiles[tileX, tileY] && !__instance.cooledLavaTiles.ContainsKey(new Vector2(tileX, tileY)))
        {
            Game1.player.applyBuff(SpeedyBuffId);
        }
    }
}

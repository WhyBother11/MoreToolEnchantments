using System.Reflection;
using HarmonyLib;
using MoreToolEnchantments.Framework.Enchantments.Impl.Axe;
using MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;
using MoreToolEnchantments.Framework.Enchantments.Impl.Hoe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Multi;
using MoreToolEnchantments.Framework.Enchantments.Impl.Pickaxe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;
using MoreToolEnchantments.Framework.Util;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Menus;
using StardewValley.Tools;
using PreservingEnchantment = StardewValley.Enchantments.PreservingEnchantment;

namespace MoreToolEnchantments.Framework.Enchantments;

[LaunchRegistrable]
[HarmonyPatch]
public static class Enchantments
{
    #nullable disable
    public static List<BaseEnchantment> ModEnchantments { get; set; } = new ();
    #nullable restore

    public static void Register()
    {
        foreach (var enchantment in Assembly.GetExecutingAssembly().GetTypes()
                     .Where(t => t.IsDefined(typeof(Enchantment))))
        {
            ModEnchantments.Add((BaseEnchantment)Activator.CreateInstance(enchantment)!);
            SpaceCoreApi.RegisterSerializerType(enchantment);
        }
    }

    public static void OnEnchantmentToggled()
    {
        var field = Helper.Reflection.GetField<List<BaseEnchantment>?>(typeof(BaseEnchantment), "_enchantments");
        var list = field.GetValue();
        list = null;
    }

    /// <summary>
    /// Postfix for BaseEnchantment.GetAvailableEnchantments to add mod enchantments if needed.
    /// </summary>
    /// <param name="__result">The result list of enchantments.</param>
    [HarmonyPatch(typeof(BaseEnchantment), nameof(BaseEnchantment.GetAvailableEnchantments))]
    [HarmonyPostfix]
    private static void BaseEnchantment_GetAvailableEnchantments_Postfix(ref List<BaseEnchantment> __result)
    {
        var field = Helper.Reflection.GetField<List<BaseEnchantment>?>(typeof(BaseEnchantment), "_enchantments");
        if (field.GetValue() is null)
        {
            Log.Error("NUUUUUUULL");
            __result.AddRange(ModEnchantments.FilterOutDisabled());
        }
    }

    private static List<BaseEnchantment> FilterOutDisabled(this List<BaseEnchantment> enchantments)
    {
        var copy = new List<BaseEnchantment>();
        foreach (var enchantment in enchantments)
        {
            switch (enchantment)
            {
                case TapperEnchantment when Config.IncludeTapper:
                case FungalEnchantment when Config.IncludeFungal:
                case RainLoverEnchantment when Config.IncludeRainLover:
                case TreasureHunterEnchantment when Config.IncludeTreasureHunter:
                case RelaxingEnchantment when Config.IncludeRelaxing:    
                case DollLoverEnchantment when Config.IncludeDollLover:
                case PaleontologistEnchantment when Config.IncludePaleontologist:
                case ExplosiveEnchantment when Config.IncludeExplosive:
                case FindingEnchantment when Config.IncludeFinding:    
                case PreservingEnchantment when Config.IncludePreserving:
                case ReplantingEnchantment when Config.IncludeReplanting:
                case SowingEnchantment when Config.IncludeSowing:    
                case AutomaticEnchantment when Config.IncludeAutomatic:    
                case RestoringEnchantment when Config.IncludeRestoring:    
                case MysteriousEnchantment when Config.IncludeMysterious:
                case FortunateEnchantment when Config.IncludeFortunate:
                    copy.Add(enchantment);
                    break;
            }
        }
        return copy;
    }
}

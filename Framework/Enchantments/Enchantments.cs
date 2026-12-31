using System.Reflection;
using HarmonyLib;
using MoreToolEnchantments.Framework.Enchantments.Impl.Axe;
using MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;
using MoreToolEnchantments.Framework.Enchantments.Impl.Hoe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Multi;
using MoreToolEnchantments.Framework.Enchantments.Impl.Pan;
using MoreToolEnchantments.Framework.Enchantments.Impl.Pickaxe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;
using MoreToolEnchantments.Framework.Enchantments.Impl.WateringCan;
using MoreToolEnchantments.Framework.Util;
using StardewValley.Enchantments;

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
        field.SetValue(null);
    }
    
    /// <summary>
    /// Prefix for BaseEnchantment.GetAvailableEnchantments to save whether enchantment list is null.
    /// </summary>
    /// <param name="__result">The result list of enchantments.</param>
    [HarmonyPatch(typeof(BaseEnchantment), nameof(BaseEnchantment.GetAvailableEnchantments))]
    [HarmonyPrefix]
    private static void BaseEnchantment_GetAvailableEnchantments_Prefix(ref List<BaseEnchantment> __result, ref bool __state)
    {
        var field = Helper.Reflection.GetField<List<BaseEnchantment>?>(typeof(BaseEnchantment), "_enchantments");
        __state = field.GetValue() is null;
    }

    /// <summary>
    /// Postfix for BaseEnchantment.GetAvailableEnchantments to add mod enchantments if needed.
    /// </summary>
    /// <param name="__result">The result list of enchantments.</param>
    [HarmonyPatch(typeof(BaseEnchantment), nameof(BaseEnchantment.GetAvailableEnchantments))]
    [HarmonyPostfix]
    private static void BaseEnchantment_GetAvailableEnchantments_Postfix(ref List<BaseEnchantment> __result, bool __state)
    {
        if (__state) 
            __result.AddRange(ModEnchantments.FilterOutDisabled());
    }

    private static List<BaseEnchantment> FilterOutDisabled(this List<BaseEnchantment> enchantments)
    {
        var copy = new List<BaseEnchantment>();
        foreach (var enchantment in enchantments)
        {
            switch (enchantment)
            {
                case FungalEnchantment when Config.IncludeFungal:
                case TapperEnchantment when Config.IncludeTapper:
                case RainLoverEnchantment when Config.IncludeRainLover:
                case RelaxingEnchantment when Config.IncludeRelaxing:
                case TreasureHunterEnchantment when Config.IncludeTreasureHunter:
                case DollLoverEnchantment when Config.IncludeDollLover:
                case PaleontologistEnchantment when Config.IncludePaleontologist:
                case GoldRushEnchantment when Config.IncludeGoldRush:
                case ProtectiveEnchantment when Config.IncludeProtective:
                case ExplosiveEnchantment when Config.IncludeExplosive:
                case FindingEnchantment when Config.IncludeFinding:
                case BountifulEnchantment when Config.IncludeBountiful:
                case RevivingEnchantments when Config.IncludeReviving:
                case ReplantingEnchantment when Config.IncludeReplanting:
                case CrystallizingEnchantment when Config.IncludeCrystallizing:
                case SpeedyEnchantment when Config.IncludeSpeedy:
                case AutomaticEnchantment when Config.IncludeAutomatic:
                case FortunateEnchantment when Config.IncludeFortunate:
                case MysteriousEnchantment when Config.IncludeMysterious:
                case RestoringEnchantment when Config.IncludeRestoring:
                case SowingEnchantment when Config.IncludeSowing:   
                    copy.Add(enchantment);
                    break;
            }
        }
        return copy;
    }
}

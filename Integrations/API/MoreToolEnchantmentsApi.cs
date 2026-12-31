using MoreToolEnchantments.Framework.Enchantments.Impl.Axe;
using MoreToolEnchantments.Framework.Enchantments.Impl.FishingRod;
using MoreToolEnchantments.Framework.Enchantments.Impl.Hoe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Multi;
using MoreToolEnchantments.Framework.Enchantments.Impl.Pan;
using MoreToolEnchantments.Framework.Enchantments.Impl.Pickaxe;
using MoreToolEnchantments.Framework.Enchantments.Impl.Scythe;
using MoreToolEnchantments.Framework.Enchantments.Impl.WateringCan;
using StardewValley;
using StardewValley.Enchantments;

namespace MoreToolEnchantments.Integrations.API;

public class MoreToolEnchantmentsApi : IMoreToolEnchantmentsApi
{
    public ModConfig Config => ModBindings.Config;

    public bool HasEnchantment(Tool tool, string enchantmentName)
    {
        return enchantmentName switch
        {
            "Fungal" => tool.hasEnchantmentOfType<FungalEnchantment>(),
            "Tapper" => tool.hasEnchantmentOfType<TapperEnchantment>(),
            "RainLover" => tool.hasEnchantmentOfType<RainLoverEnchantment>(),
            "Relaxing" => tool.hasEnchantmentOfType<RelaxingEnchantment>(),
            "TreasureHunter" => tool.hasEnchantmentOfType<TreasureHunterEnchantment>(),
            "DollLover" => tool.hasEnchantmentOfType<DollLoverEnchantment>(),
            "Paleontologist" => tool.hasEnchantmentOfType<PaleontologistEnchantment>(),
            "GoldRush" => tool.hasEnchantmentOfType<GoldRushEnchantment>(),
            "Protective" => tool.hasEnchantmentOfType<ProtectiveEnchantment>(),
            "Explosive" => tool.hasEnchantmentOfType<ExplosiveEnchantment>(),
            "Finding" => tool.hasEnchantmentOfType<FindingEnchantment>(),
            "Bountiful" => tool.hasEnchantmentOfType<BountifulEnchantment>(),
            "Replanting" => tool.hasEnchantmentOfType<ReplantingEnchantment>(),
            "Reviving" => tool.hasEnchantmentOfType<RevivingEnchantments>(),
            "Crystallizing" => tool.hasEnchantmentOfType<CrystallizingEnchantment>(),
            "Speedy" => tool.hasEnchantmentOfType<SpeedyEnchantment>(),
            "Automatic" => tool.hasEnchantmentOfType<AutomaticEnchantment>(),
            "Fortunate" => tool.hasEnchantmentOfType<FortunateEnchantment>(),
            "Mysterious" => tool.hasEnchantmentOfType<MysteriousEnchantment>(),
            "Restoring" => tool.hasEnchantmentOfType<RestoringEnchantment>(),
            "Sowing" => tool.hasEnchantmentOfType<SowingEnchantment>(),
            _ => LogUnknown()
        };
        bool LogUnknown()
        {
            Log.Error($"Unknown enchantment: '{enchantmentName}', defaulting to false.");
            return false;
        }
    }
}

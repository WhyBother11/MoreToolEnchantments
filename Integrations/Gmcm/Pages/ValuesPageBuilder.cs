namespace MoreToolEnchantments.Integrations.Gmcm.Pages;

public static class ValuesPageBuilder
{
    public static void Build()
    {
        GmcmApi.AddPage(Manifest, "ValuesPage", () => Helper.Translation.Get("config.values-page.title"));
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.fungal.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.FungalMushroomChance,
            value => Config.FungalMushroomChance = value,
            () => Helper.Translation.Get("config.option.values.fungal.mushroom.chance"),
            () => Helper.Translation.Get("config.option.values.fungal.mushroom.chance.tooltip"),
            0f, 1f, 0.005f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.FungalSeedChance,
            value => Config.FungalSeedChance = value,
            () => Helper.Translation.Get("config.option.values.fungal.mushroom-seed.chance"),
            () => Helper.Translation.Get("config.option.values.fungal.mushroom-seed.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.tapper.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.TapperChance,
            value => Config.TapperChance = value,
            () => Helper.Translation.Get("config.option.values.tapper.chance"),
            () => Helper.Translation.Get("config.option.values.tapper.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.rain-lover.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => Config.RainLoverFishingLevel,
            value => Config.RainLoverFishingLevel = (int)value,
            () => Helper.Translation.Get("config.option.values.rain-lover.fishing-level"),
            () => Helper.Translation.Get("config.option.values.rain-lover.fishing-level.tooltip"),
            0f, 10f, 1f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => Config.RainLoverCatchTime,
            value => Config.RainLoverCatchTime = value,
            () => Helper.Translation.Get("config.option.values.rain-lover.time-reduction"),
            () => Helper.Translation.Get("config.option.values.rain-lover.time-reduction.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.relaxing.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => Config.RelaxingRestoreStamina,
            value => Config.RelaxingRestoreStamina = (int)value,
            () => Helper.Translation.Get("config.option.values.relaxing.amount"),
            () => Helper.Translation.Get("config.option.values.relaxing.amount.tooltip"),
            0f, 10f, 1f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.treasure-hunter.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.TreasureHunterChance,
            value => Config.TreasureHunterChance = value,
            () => Helper.Translation.Get("config.option.values.treasure-hunter.chance"),
            () => Helper.Translation.Get("config.option.values.treasure-hunter.chance.tooltip"),
            0f, 1f, 0.005f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => Config.TreasureHunterBasePrice,
            value => Config.TreasureHunterBasePrice = (int)value,
            () => Helper.Translation.Get("config.option.values.treasure-hunter.roe.base-price"),
            () => Helper.Translation.Get("config.option.values.treasure-hunter.roe.base-price.tooltip"),
            25, 5000, 25
        );
        GmcmApi.AddNumberOption(Manifest,
            () => Config.TreasureHunterMaxRoeAmount,
            value => Config.TreasureHunterMaxRoeAmount = (int)value,
            () => Helper.Translation.Get("config.option.values.treasure-hunter.roe.max-amount"),
            () => Helper.Translation.Get("config.option.values.treasure-hunter.roe.max-amount.tooltip"),
            0, 20, 1
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.doll-lover.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.DollLoverStrangeChance,
            value => Config.DollLoverStrangeChance = value,
            () => Helper.Translation.Get("config.option.values.doll-lover.strange.chance"),
            () => Helper.Translation.Get("config.option.values.doll-lover.strange.chance.tooltip"),
            0f, 1f, 0.005f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.DollLoverAncientChance,
            value => Config.DollLoverAncientChance = value,
            () => Helper.Translation.Get("config.option.values.doll-lover.ancient.chance"),
            () => Helper.Translation.Get("config.option.values.doll-lover.ancient.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.paleontologist.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.PaleontologistChanceMult,
            value => Config.PaleontologistChanceMult = value,
            () => Helper.Translation.Get("config.option.values.paleontologist.mult"),
            () => Helper.Translation.Get("config.option.values.paleontologist.mult.tooltip"),
            0f, 10f, 0.05f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.gold-rush.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.GoldRushMult,
            value => Config.GoldRushMult = value,
            () => Helper.Translation.Get("config.option.values.gold-rush.mult"),
            () => Helper.Translation.Get("config.option.values.gold-rush.mult.tooltip"),
            0f, 10f, 0.05f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.protective.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => Config.ProtectiveDefenseBonus,
            value => Config.ProtectiveDefenseBonus = (int) value,
            () => Helper.Translation.Get("config.option.values.protective.defense"),
            () => Helper.Translation.Get("config.option.values.protective.defense.tooltip"),
            0, 20, 1
        );
        GmcmApi.AddNumberOption(Manifest,
            () => Config.ProtectiveImmunityBonus,
            value => Config.ProtectiveImmunityBonus = (int) value,
            () => Helper.Translation.Get("config.option.values.protective.immunity"),
            () => Helper.Translation.Get("config.option.values.protective.immunity.tooltip"),
            0, 10, 1
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.ProtectiveProcCooldown,
            value => Config.ProtectiveProcCooldown = value,
            () => Helper.Translation.Get("config.option.values.protective.proc.cooldown"),
            () => Helper.Translation.Get("config.option.values.protective.proc.cooldown.tooltip"),
            0, 200, 0.5f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.ProtectiveProcDamageMult,
            value => Config.ProtectiveProcDamageMult = (int) value,
            () => Helper.Translation.Get("config.option.values.protective.proc.damage-mult"),
            () => Helper.Translation.Get("config.option.values.protective.proc.damage-mult.tooltip"),
            0f, 10f, 0.05f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.explosive.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.ExplosiveChance,
            value => Config.ExplosiveChance = value,
            () => Helper.Translation.Get("config.option.values.explosive.chance"),
            () => Helper.Translation.Get("config.option.values.explosive.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.finding.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.FindingShaftChance,
            value => Config.FindingShaftChance = value,
            () => Helper.Translation.Get("config.option.values.finding.shaft.chance"),
            () => Helper.Translation.Get("config.option.values.finding.shaft.chance.tooltip"),
            0f, 1f, 0.005f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.FindingLadderMult,
            value => Config.FindingLadderMult = value,
            () => Helper.Translation.Get("config.option.values.finding.ladder.mult"),
            () => Helper.Translation.Get("config.option.values.finding.ladder.mult.tooltip"),
            0f, 10f, 0.05f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.bountiful.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.BountifulChance,
            value => Config.BountifulChance = value,
            () => Helper.Translation.Get("config.option.values.bountiful.chance"),
            () => Helper.Translation.Get("config.option.values.bountiful.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.replanting.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.ReplantingChance,
            value => Config.ReplantingChance = value,
            () => Helper.Translation.Get("config.option.values.replanting.chance"),
            () => Helper.Translation.Get("config.option.values.replanting.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.reviving.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.RevivingChance,
            value => Config.RevivingChance = value,
            () => Helper.Translation.Get("config.option.values.reviving.chance"),
            () => Helper.Translation.Get("config.option.values.reviving.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.crystallizing.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.CrystallizingChance,
            value => Config.CrystallizingChance = value,
            () => Helper.Translation.Get("config.option.values.crystallizing.chance"),
            () => Helper.Translation.Get("config.option.values.crystallizing.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.speedy.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => Config.SpeedySpeed,
            value => Config.SpeedySpeed = value,
            () => Helper.Translation.Get("config.option.values.speedy.speed"),
            () => Helper.Translation.Get("config.option.values.speedy.speed.tooltip"),
            0f, 10f, 0.05f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => Config.SpeedyDuration,
            value => Config.SpeedyDuration = value,
            () => Helper.Translation.Get("config.option.values.speedy.speed.duration"),
            () => Helper.Translation.Get("config.option.values.speedy.speed.duration.tooltip"),
            0f, 100f, 0.5f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.automatic.name"));
        GmcmApi.AddBoolOption(Manifest,
            () => Config.AutomaticEnableAll,
            value => Config.AutomaticEnableAll = value,
            () => Helper.Translation.Get("config.option.values.automatic.enable.all"),
            () => Helper.Translation.Get("config.option.values.automatic.enable.all.tooltip")
        );
        GmcmApi.AddBoolOption(Manifest,
            () => Config.AutomaticEnableHoeDirt,
            value => Config.AutomaticEnableHoeDirt = value,
            () => Helper.Translation.Get("config.option.values.automatic.enable.hoe-dirt"),
            () => Helper.Translation.Get("config.option.values.automatic.enable.hoe-dirt.tooltip")
        );
        GmcmApi.AddBoolOption(Manifest,
            () => Config.AutomaticEnableHold,
            value => Config.AutomaticEnableHold = value,
            () => Helper.Translation.Get("config.option.values.automatic.enable.hold"),
            () => Helper.Translation.Get("config.option.values.automatic.enable.hold.tooltip")
        );
        GmcmApi.AddBoolOption(Manifest,
            () => Config.AutomaticAxeOnNonGrownTree,
            value => Config.AutomaticAxeOnNonGrownTree = value,
            () => Helper.Translation.Get("config.option.values.automatic.enable.axe-nongrown"),
            () => Helper.Translation.Get("config.option.values.automatic.enable.axe-nongrown.tooltip")
        );
        GmcmApi.AddKeybindList(Manifest,
            () => Config.AutomaticToggleKeys,
            value => Config.AutomaticToggleKeys = value,
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.all"),
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.all.tooltip")
        );
        GmcmApi.AddKeybindList(Manifest,
            () => Config.AutomaticToggleHoeDirtKeys,
            value => Config.AutomaticToggleHoeDirtKeys = value,
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.hoe-dirt"),
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.hoe-dirt.tooltip")
        );
        GmcmApi.AddKeybindList(Manifest,
            () => Config.AutomaticToggleHoldKeys,
            value => Config.AutomaticToggleHoldKeys = value,
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.hold"),
            () => Helper.Translation.Get("config.option.values.automatic.keys.enable.hold.tooltip")
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.fortunate.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.FortunateChance,
            value => Config.FortunateChance = value,
            () => Helper.Translation.Get("config.option.values.fortunate.chance"),
            () => Helper.Translation.Get("config.option.values.fortunate.chance.tooltip"),
            0f, 1f, 0.005f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.mysterious.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.MysteriousChanceMult,
            value => Config.MysteriousChanceMult = value,
            () => Helper.Translation.Get("config.option.values.mysterious.mult"),
            () => Helper.Translation.Get("config.option.values.mysterious.mult.tooltip"),
            0f, 10f, 0.05f
        );
        
        GmcmApi.AddSubHeader(Manifest, () => Helper.Translation.Get("enchantment.restoring.name"));
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.RestoringGoldChance,
            value => Config.RestoringGoldChance = value,
            () => Helper.Translation.Get("config.option.values.restoring.gold.chance"),
            () => Helper.Translation.Get("config.option.values.restoring.gold.chance.tooltip"),
            0f, 1f, 0.005f
        );
        GmcmApi.AddNumberOption(Manifest,
            () => (float)Config.RestoringSilverChance,
            value => Config.RestoringSilverChance = value,
            () => Helper.Translation.Get("config.option.values.restoring.silver.chance"),
            () => Helper.Translation.Get("config.option.values.restoring.silver.chance.tooltip"),
            0f, 1f, 0.005f
        );
    }
}

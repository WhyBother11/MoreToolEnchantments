using StardewModdingAPI.Utilities;

namespace MoreToolEnchantments;

public class ModConfig
{
    // Axe
    public bool IncludeTapper { get; set; } = true;
    
    public bool IncludeFungal { get; set; } = true;
    
    // Fishing Rod
    public bool IncludeRainLover { get; set; } = true;
    
    public bool IncludeTreasureHunter { get; set; } = true;
    
    public bool IncludeRelaxing { get; set; } = true;
    
    // Hoe
    public bool IncludeDollLover { get; set; } = true;
    
    public bool IncludePaleontologist { get; set; } = true;
    
    // Pan
    public bool IncludeGoldRush { get; set; } = true;
    
    public bool IncludeProtective { get; set; } = true;
    
    // Pickaxe
    public bool IncludeExplosive { get; set; } = true;
    
    public bool IncludeFinding { get; set; } = true;
    
    // Scythe
    public bool IncludeBountiful { get; set; } = true;
    
    public bool IncludeReplanting { get; set; } = true;
    
    public bool IncludeReviving { get; set; } = true;
    
    // Watering Can
    public bool IncludeCrystallizing { get; set; } = true;
    
    public bool IncludeSpeedy { get; set; } = true;
    
    // Multi
    public bool IncludeAutomatic { get; set; } = true;
    
    public bool IncludeFortunate { get; set; } = true;
    
    public bool IncludeMysterious { get; set; } = true;
    
    public bool IncludeRestoring { get; set; } = true;
    
    public bool IncludeSowing { get; set; } = true;
    
    // Axe
    public double FungalMushroomChance { get; set; } = 0.15;
    
    public double FungalSeedChance { get; set; } = 0.01;
    
    public double TapperChance { get; set; } = 0.1;
    
    // Fishing Rod
    public int RainLoverFishingLevel { get; set; } = 1;

    public float RainLoverCatchTime { get; set; } = 0.66f;

    public int RelaxingRestoreStamina { get; set; } = 2;
    
    public double TreasureHunterChance { get; set; } = 0.15;

    public int TreasureHunterBasePrice { get; set; } = 400;
    
    public int TreasureHunterMaxRoeAmount { get; set; } = 5;
    
    // Hoe
    public double DollLoverAncientChance { get; set; } = 0.5;

    public double DollLoverStrangeChance { get; set; } = 0.05;

    public double PaleontologistChanceMult { get; set; } = 4.0;
    
    // Pan
    public double GoldRushMult { get; set; } = 2;

    public int ProtectiveDefenseBonus { get; set; } = 2;
    
    public int ProtectiveImmunityBonus { get; set; } = 2;

    public double ProtectiveProcCooldown { get; set; } = 60.0;
    
    public double ProtectiveProcDamageMult { get; set; } = 2.0;
    
    // Pickaxe
    public double ExplosiveChance { get; set; } = 0.1;
    
    public double FindingShaftChance { get; set; } = 0.1;

    public double FindingLadderMult { get; set; } = 1.25;
    
    // Scythe
    public double BountifulChance { get; set; } = 0.15;
    
    public double ReplantingChance { get; set; } = 0.15;
    
    public double RevivingChance { get; set; } = 0.5;
    
    // Watering Can
    public double CrystallizingChance { get; set; } = 0.02;
    
    public float SpeedySpeed { get; set; } = 0.75f;

    public float SpeedyDuration { get; set; } = 60;
    
    // Multi
    public bool AutomaticEnableAll { get; set; } = true;
    
    public bool AutomaticEnableHoeDirt { get; set; } = false;
    
    public bool AutomaticEnableHold { get; set; } = true;
    
    public bool AutomaticAxeOnNonGrownTree { get; set; } = false;

    public KeybindList AutomaticToggleKeys { get; set; } = KeybindList.Parse("Y");
    
    public KeybindList AutomaticToggleHoeDirtKeys { get; set; } = KeybindList.Parse("U");
    
    public KeybindList AutomaticToggleHoldKeys { get; set; } = KeybindList.Parse("H");
    
    public double FortunateChance { get; set; } = 0.25;
    
    public double MysteriousChanceMult { get; set; } = 3.0;
    
    public double RestoringSilverChance { get; set; } = 0.25;
    
    public double RestoringGoldChance { get; set; } = 0.2;
}

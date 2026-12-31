namespace MoreToolEnchantments.Integrations.Gmcm.Pages;

public static class IncludePageBuilder
{
    public static void Build()
    {
        GmcmApi.AddPage(Manifest, "IncludePage", () => Helper.Translation.Get("config.include-page.title"));
        GmcmApi.AddParagraph(Manifest, () => Helper.Translation.Get("config.include-page.text"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFungal, 
            value => Config.IncludeFungal = value,
            () => Helper.Translation.Get("config.option.include.fungal"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeTapper, 
            value => Config.IncludeTapper = value,
            () => Helper.Translation.Get("config.option.include.tapper"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRainLover, 
            value => Config.IncludeRainLover = value,
            () => Helper.Translation.Get("config.option.include.rain-lover"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRelaxing, 
            value => Config.IncludeRelaxing = value,
            () => Helper.Translation.Get("config.option.include.relaxing"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeTreasureHunter, 
            value => Config.IncludeTreasureHunter = value,
            () => Helper.Translation.Get("config.option.include.treasure-hunter"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeDollLover, 
            value => Config.IncludeDollLover = value,
            () => Helper.Translation.Get("config.option.include.doll-lover"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludePaleontologist, 
            value => Config.IncludePaleontologist = value,
            () => Helper.Translation.Get("config.option.include.paleontologist"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeGoldRush, 
            value => Config.IncludeGoldRush = value,
            () => Helper.Translation.Get("config.option.include.gold-rush"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeProtective, 
            value => Config.IncludeProtective = value,
            () => Helper.Translation.Get("config.option.include.protective"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeExplosive, 
            value => Config.IncludeExplosive = value,
            () => Helper.Translation.Get("config.option.include.explosive"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFinding, 
            value => Config.IncludeFinding = value,
            () => Helper.Translation.Get("config.option.include.finding"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeBountiful, 
            value => Config.IncludeBountiful = value,
            () => Helper.Translation.Get("config.option.include.bountiful"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeReplanting, 
            value => Config.IncludeReplanting = value,
            () => Helper.Translation.Get("config.option.include.replanting"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeReviving, 
            value => Config.IncludeReviving = value,
            () => Helper.Translation.Get("config.option.include.reviving"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeCrystallizing, 
            value => Config.IncludeCrystallizing = value,
            () => Helper.Translation.Get("config.option.include.crystallizing"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeSpeedy, 
            value => Config.IncludeSpeedy = value,
            () => Helper.Translation.Get("config.option.include.speedy"));
        
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeAutomatic, 
            value => Config.IncludeAutomatic = value,
            () => Helper.Translation.Get("config.option.include.automatic"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFortunate, 
            value => Config.IncludeFortunate = value,
            () => Helper.Translation.Get("config.option.include.fortunate"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeMysterious, 
            value => Config.IncludeMysterious = value,
            () => Helper.Translation.Get("config.option.include.mysterious"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRestoring, 
            value => Config.IncludeRestoring = value,
            () => Helper.Translation.Get("config.option.include.restoring"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeSowing, 
            value => Config.IncludeSowing = value,
            () => Helper.Translation.Get("config.option.include.sowing"));
    }
}

using MoreToolEnchantments.Framework.Enchantments;
using StardewValley.TerrainFeatures;

namespace MoreToolEnchantments.Integrations.Gmcm.Pages;

public static class IncludePageBuilder
{
    public static void Build()
    {
        GmcmApi.AddPage(Manifest, "IncludePage", () => Helper.Translation.Get("config.include-page.title"));
        GmcmApi.AddParagraph(Manifest, () => Helper.Translation.Get("config.include-page.text"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFungal, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeFungal = value;
            },
            () => Helper.Translation.Get("config.option.include.fungal"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeTapper, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeTapper = value;
            },
            () => Helper.Translation.Get("config.option.include.tapper"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRainLover, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeRainLover = value;
            },
            () => Helper.Translation.Get("config.option.include.rain-lover"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRelaxing, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeRelaxing = value;
            },
            () => Helper.Translation.Get("config.option.include.relaxing"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeTreasureHunter, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeTreasureHunter = value;
            },
            () => Helper.Translation.Get("config.option.include.treasure-hunter"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeDollLover, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeDollLover = value;
            },
            () => Helper.Translation.Get("config.option.include.doll-lover"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludePaleontologist, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludePaleontologist = value;
            },
            () => Helper.Translation.Get("config.option.include.paleontologist"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeGoldRush, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeGoldRush = value;
            },
            () => Helper.Translation.Get("config.option.include.gold-rush"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeExplosive, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeExplosive = value;
            },
            () => Helper.Translation.Get("config.option.include.explosive"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFinding, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeFinding = value;
            },
            () => Helper.Translation.Get("config.option.include.finding"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludePreserving, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludePreserving = value;
            },
            () => Helper.Translation.Get("config.option.include.preserving"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeReplanting, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeReplanting = value;
            },
            () => Helper.Translation.Get("config.option.include.replanting"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeSpeedy, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeSpeedy = value;
            },
            () => Helper.Translation.Get("config.option.include.speedy"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeAutomatic, value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeAutomatic = value;
            },
            () => Helper.Translation.Get("config.option.include.automatic"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeFortunate, value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeFortunate = value;
            },
            () => Helper.Translation.Get("config.option.include.fortunate"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeMysterious, value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeMysterious = value;
            },
            () => Helper.Translation.Get("config.option.include.mysterious"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeRestoring, 
            value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeRestoring = value;
            },
            () => Helper.Translation.Get("config.option.include.restoring"));
        GmcmApi.AddBoolOption(Manifest, () => Config.IncludeSowing, value =>
            {
                Enchantments.OnEnchantmentToggled();
                Config.IncludeSowing = value;
            },
            () => Helper.Translation.Get("config.option.include.sowing"));
    }
}

namespace MoreToolEnchantments.Integrations.Gmcm.Pages;

public static class MainPageBuilder
{
    public static void Build()
    {
        //GmcmApi.AddPage(Manifest, "MainPage", () => Helper.Translation.Get("config.main-page.title"));
        GmcmApi.AddParagraph(Manifest, () => "AAA OBIZIANI BEGEMOTS");
        GmcmApi.AddPageLink(Manifest, "IncludePage", 
            () => Helper.Translation.Get("config.main-page.link.include-page"),
            () => Helper.Translation.Get("config.main-page.link.include-page.tooltip"));
        GmcmApi.AddPageLink(Manifest, "ValuesPage",
            () => Helper.Translation.Get("config.main-page.link.values-page"),
            () => Helper.Translation.Get("config.main-page.link.values-page.tooltip"));
        IncludePageBuilder.Build();
        ValuesPageBuilder.Build();
    }
}
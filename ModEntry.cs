using System.Reflection;
using HarmonyLib;
using MoreToolEnchantments.Framework.Enchantments;
using MoreToolEnchantments.Framework.Util;
using MoreToolEnchantments.Integrations;
using MoreToolEnchantments.Integrations.API;
using MoreToolEnchantments.Integrations.Gmcm;
using MoreToolEnchantments.Integrations.Gmcm.Pages;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace MoreToolEnchantments;

public class ModEntry : Mod
{
    #nullable disable
    public static ModEntry Instance { get; private set; }
    
    public ModLog Log { get; private set; }
    
    public ISpaceCoreApi SpaceCoreApi { get; private set; }
    
    public IGenericModConfigMenuApi GmcmApi { get; private set; }
    
    public ModConfig Config { get; private set; }
    #nullable restore

    public override void Entry(IModHelper helper)
    {
        Instance = this;
        Log = new ModLog(Monitor);
        Config = Helper.ReadConfig<ModConfig>();
        Harmony harmony = new(ModManifest.UniqueID);
        harmony.PatchAll();
        
        var registrableClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(Registrable)));
        Register(registrableClasses);

        Helper.Events.GameLoop.GameLaunched += OnGameLaunched;
    }

    public override object GetApi() => new MoreToolEnchantmentsApi();

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        InitSpaceCoreApi();
        InitGmcmApi();
        var registrableClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(LaunchRegistrable)));
        Register(registrableClasses);
    }

    private void InitSpaceCoreApi()
    {
        SpaceCoreApi = Helper.ModRegistry.GetApi<ISpaceCoreApi>("spacechase0.SpaceCore")!;
    }

    private void InitGmcmApi()
    {
        var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
        if (configMenu is null)
            return;
        GmcmApi = configMenu;
        configMenu.Register(
            mod: ModManifest,
            reset: () =>
            {
                Enchantments.OnEnchantmentToggled();
                Config = new ModConfig();
            },
            save: () =>
            {
                Enchantments.OnEnchantmentToggled();
                Helper.WriteConfig(Config);
            });
        MainPageBuilder.Build();
    }
    
    private static void Register(IEnumerable<Type> types)
    {
        foreach (var type in types)
        {
            var registerMethod = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "Register");
            registerMethod.Invoke(null, null);
        }
    }
}

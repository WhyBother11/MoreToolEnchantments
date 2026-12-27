using System.Reflection;
using HarmonyLib;
using MoreToolEnchantments.Framework.Util;
using MoreToolEnchantments.Integrations;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace MoreToolEnchantments;

public class ModEntry : Mod
{
    #nullable disable
    public static ModEntry Instance { get; private set; }
    
    public ModLog Log { get; private set; }
    
    public ISpaceCoreApi SpaceCoreApi { get; private set; }
    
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

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        InitSpaceCoreApi();
        var registrableClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(LaunchRegistrable)));
        Register(registrableClasses);
    }

    private void InitSpaceCoreApi()
    {
        SpaceCoreApi = Helper.ModRegistry.GetApi<ISpaceCoreApi>("spacechase0.SpaceCore")!;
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

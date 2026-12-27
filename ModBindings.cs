global using static MoreToolEnchantments.ModBindings;
global using Color = Microsoft.Xna.Framework.Color;
global using Rectangle = Microsoft.Xna.Framework.Rectangle;
global using Vector2 = Microsoft.Xna.Framework.Vector2;
global using SUtility = StardewValley.Utility;
global using SObject = StardewValley.Object;
using MoreToolEnchantments.Integrations;
using MoreToolEnchantments.Integrations.Gmcm;
using StardewModdingAPI;

namespace MoreToolEnchantments;

public static class ModBindings
{
    public static IModHelper Helper => ModEntry.Instance.Helper;
    
    public static IManifest Manifest => ModEntry.Instance.ModManifest;
    
    public static ModLog Log => ModEntry.Instance.Log;
    
    public static ModConfig Config => ModEntry.Instance.Config;
    
    public static string Id => ModEntry.Instance.ModManifest.UniqueID;
    
    public static ISpaceCoreApi SpaceCoreApi => ModEntry.Instance.SpaceCoreApi;
    
    public static IGenericModConfigMenuApi GmcmApi => ModEntry.Instance.GmcmApi;
}

using StardewValley;

namespace MoreToolEnchantments.Framework.Util;

public static class FacingDirection
{
    public const int Up = 0;
    public const int Right = 1;
    public const int Down = 2;
    public const int Left = 3;

    public static int GetTowardsTile(Vector2 tile)
    {
        var player = Game1.player;
        var deltaX = tile.X - player.Tile.X;
        var deltaY = tile.Y - player.Tile.Y;
        return deltaY switch
        {
            < 0 => Up,
            > 0 => Down,
            _ when deltaX < 0 => Left,
            _ when deltaX > 0 => Right,
            _ => player.FacingDirection
        };
    }
}

using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ObjectData;
using TileHelper.Content;

namespace TileHelper.Common;

/// <summary> Provides a selection of tile related helper methods. </summary>
public static class Helpers
{
    /// <summary> Gets the top-leftmost tile of the multitile at the provided coordinates, based on <see cref="Tile.TileFrameX"/> and <see cref="Tile.TileFrameY"/>, and <see cref="TileObjectData.TopLeft(int, int)"/>. </summary>
    public static (int, int) GetTopLeft(int i, int j)
    {
        Point16 result = TileObjectData.TopLeft(i, j);
        return (result.X, result.Y);
    }

    /// <summary> Safely gets the <see cref="ModItem"/> associated with the provided <paramref name="blockType"/>. </summary>
    public static bool TryGetBlockItem(ModBlockType blockType, out ModItem modItem) => blockType.Mod.TryFind(blockType.Name + "Item", out modItem);

    /// <summary> Gets the draw position of the tile at the provided coordinates. </summary>
    public static Vector2 GetTilePosition(int i, int j)
    {
        TileObjectData data = TileObjectData.GetTileData(Main.tile[i, j]);
        Vector2 drawOffset = (data == null) ? Vector2.Zero : new Vector2(data.DrawXOffset, data.DrawYOffset);

        return new Vector2(i, j) * 16 - Main.screenPosition + (Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange)) + drawOffset;
    }

    /// <summary> Conveniently gets <see cref="ModTexturedType.Texture"/> + "_Glow" alongside the provided <paramref name="color"/>, white if null. </summary>
    public static GlowmaskTile.Glowmask RequestGlowmask(ModTexturedType modType, GlowmaskTile.CoordinateColor color = null) => new(ModContent.Request<Texture2D>(modType.Texture + "_Glow"), color);

    /// <summary> Attempts to get the glowmask from the tile at the provided coordinates. </summary>
    public static bool TryGetGlowmask(int i, int j, out Texture2D texture, out Color color)
    {
        if (TileHelperSets.TileGlowmask[Main.tile[i, j].TileType] is GlowmaskTile.Glowmask glowmask && glowmask != default)
        {
            texture = glowmask.Texture.Value;
            color = glowmask.Color?.Invoke(i, j) ?? Color.White;

            return true;
        }

        texture = default;
        color = default;

        return false;
    }

    /// <summary> Gets the current texture to be used by <paramref name="tile"/>, with respect to <see cref="Tile.TileColor"/>. </summary>
    public static Texture2D GetTileTextureValue(Tile tile)
    {
        Texture2D texture = TextureAssets.Tile[tile.TileType].Value;

        if (tile.TileColor != PaintID.None)
        {
            Texture2D painted = Main.instance.TilePaintSystem.TryGetTileAndRequestIfNotReady(tile.TileType, 0, tile.TileColor);
            texture = painted ?? texture;
        }

        return texture;
    }

    /// <summary> Creates a new <see cref="AutoloadedPlaceable"/> for <paramref name="modTile"/>. </summary>
    public static bool CreateTileItem(ModTile modTile) => modTile.Mod.AddContent(new AutoloadedPlaceable(modTile));

    /// <summary> Creates a new <see cref="AutoloadedPlaceable"/> for <paramref name="modWall"/>. </summary>
    public static bool CreateWallItem(ModWall modWall) => modWall.Mod.AddContent(new AutoloadedPlaceable(modWall));
}
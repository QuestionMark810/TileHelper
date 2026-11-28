using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;
using TileHelper.Common;
using static TileHelper.Common.ILightTile;

namespace TileHelper.Content.Tiles;

/// <summary> A default candelabra tile. </summary>
[FurnitureType]
public class CandelabraTile : FurnitureTile, ILightTile
{
    /// <inheritdoc/>
    public LightingSettings Settings { get; set; }

    /// <inheritdoc/>
    public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLighted[Type] = true;
		Main.tileLavaDeath[Type] = true;

		TileHelperSets.TileGlowmask[Type] = Helpers.RequestGlowmask(this);

		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.Origin = new Point16(1, 1);
		TileObjectData.newTile.CoordinateHeights = [16, 18];
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile(Type);

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
		AddMapEntry(MapColor, Language.GetText("ItemName.Candelabra"));

		AdjTiles = [TileID.Candelabras];

        base.SetStaticDefaults();
	}

    /// <inheritdoc/>
    public override void HitWire(int i, int j)
	{
        TileObjectData data = TileObjectData.GetTileData(Type, 0);
		int width = data.CoordinateFullWidth;

		//Move to the multitile's top left
		(i, j) = (i - Framing.GetTileSafely(i, j).TileFrameY / 18, j - Framing.GetTileSafely(i, j).TileFrameX % width / 18);

		for (int y = 0; y < 2; y++)
		{
			for (int x = 0; x < 2; x++)
			{
				var tile = Framing.GetTileSafely(i + x, j + y);
				tile.TileFrameX += (short)(tile.TileFrameX < width ? width : -width);

				Wiring.SkipWire(i + x, j + y);
			}
		}

		NetMessage.SendTileSquare(-1, i, j, data.Width, data.Height);
	}

    /// <inheritdoc/>
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		Tile tile = Main.tile[i, j];

		if (tile.TileFrameX == 18 && tile.TileFrameY == 0)
        {
            Vector3 light = Settings.Light;
            (r, g, b) = (light.X, light.Y, light.Z);
        }
    }

	/// <inheritdoc/>
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) => PostDrawGlowmask(spriteBatch, i, j, Settings.Distorted);
}
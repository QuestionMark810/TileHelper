using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;
using TileHelper.Common;
using static TileHelper.Common.ILightTile;

namespace TileHelper.Content.Tiles;

/// <summary> A default lamp tile. </summary>
[FurnitureType]
public class LampTile : FurnitureTile, ILightTile
{
    /// <inheritdoc/>
    public LightingSettings Settings { get; set; }

    /// <inheritdoc/>
    public bool DistortGlow { get; set; } = true;

    /// <inheritdoc/>
    public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLighted[Type] = true;
		Main.tileLavaDeath[Type] = true;

        TileHelperSets.TileGlowmask[Type] = Helpers.RequestGlowmask(this);

        TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.Origin = new Point16(0, 2);
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.CoordinateHeights = [16, 16, 18];
		TileObjectData.addTile(Type);

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
		AddMapEntry(MapColor, Language.GetText("ItemName.LampPost"));

		AdjTiles = [TileID.Lamps];

        base.SetStaticDefaults();
	}

    /// <inheritdoc/>
    public override void HitWire(int i, int j)
	{
        TileObjectData data = TileObjectData.GetTileData(Type, 0);
		int width = data.CoordinateFullWidth;

		j -= Framing.GetTileSafely(i, j).TileFrameY / 18; //Move to the multitile's top

		for (int h = 0; h < 3; h++)
		{
			var tile = Framing.GetTileSafely(i, j + h);
			tile.TileFrameX += (short)(tile.TileFrameX < width ? width : -width);

			Wiring.SkipWire(i, j + h);
		}

		NetMessage.SendTileSquare(-1, i, j, data.Width, data.Height);
	}

    /// <inheritdoc/>
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		Tile tile = Main.tile[i, j];

		if (tile.TileFrameX < 18 && tile.TileFrameY == 0)
        {
            Vector3 light = Settings.Light;
            (r, g, b) = (light.X, light.Y, light.Z);
        }
    }

	/// <inheritdoc/>
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) => ILightTile.PostDrawGlowmask(spriteBatch, i, j, DistortGlow);
}

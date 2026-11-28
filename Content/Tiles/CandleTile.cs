using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;
using TileHelper.Common;
using static TileHelper.Common.ILightTile;

namespace TileHelper.Content.Tiles;

/// <summary> A default candle tile. </summary>
[FurnitureType]
public class CandleTile : FurnitureTile, ILightTile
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

        TileObjectData.newTile.CopyFrom(TileObjectData.StyleOnTable1x1);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile(Type);

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);
		AddMapEntry(MapColor, Language.GetText("ItemName.Candle"));

		AdjTiles = [TileID.Candles];

        base.SetStaticDefaults();
	}

    /// <inheritdoc/>
    public override bool RightClick(int i, int j)
	{
		HitWire(i, j);
		return true;
	}

    /// <inheritdoc/>
    public override void MouseOver(int i, int j)
	{
		Player Player = Main.LocalPlayer;
		Player.noThrow = 2;
		Player.cursorItemIconEnabled = true;
		Player.cursorItemIconID = ItemType;
	}

    /// <inheritdoc/>
    public override void HitWire(int i, int j)
	{
		var tile = Framing.GetTileSafely(i, j);
		tile.TileFrameX = (short)(tile.TileFrameX == 0 ? 18 : 0);

		NetMessage.SendTileSquare(-1, i, j);
	}

    /// <inheritdoc/>
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		Tile tile = Main.tile[i, j];

		if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
		{
			Vector3 light = Settings.Light;
            (r, g, b) = (light.X, light.Y, light.Z);
        }
	}

	/// <inheritdoc/>
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch) => PostDrawGlowmask(spriteBatch, i, j, Settings.Distorted);
}
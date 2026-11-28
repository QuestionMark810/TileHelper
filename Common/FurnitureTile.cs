using System;
using Terraria.GameContent.Drawing;
using Terraria.ObjectData;

namespace TileHelper.Common;

/// <summary> Considers the annotated type a template furniture type for autoloading. </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class FurnitureTypeAttribute : Attribute;

/// <summary> Indicates tile types which emit light and use a glowmask by extension. </summary>
public interface ILightTile
{
    /// <summary> </summary>
    /// <param name="Light"> The light level to be emitted by this tile. </param>
    /// <param name="Distorted"> Whether this tile's glowmask should be distorted, like vanilla flame visuals. </param>
    public readonly record struct LightingSettings(Vector3 Light, bool Distorted = true);

    /// <summary> The lighting configuration of this tile. </summary>
    public LightingSettings Settings { get; set; }

    /// <summary> Draws a glowmask with optional distortion.<br/>
    /// Intended for use in <see cref="ModBlockType.PostDraw"/>. </summary>
    public static void PostDrawGlowmask(SpriteBatch spriteBatch, int i, int j, bool distorted = false)
    {
        Tile tile = Main.tile[i, j];

        if (!TileDrawing.IsVisible(tile) || !Helpers.TryGetGlowmask(i, j, out Texture2D texture, out Color color))
            return;

        TileObjectData data = TileObjectData.GetTileData(tile);
        int coordHeight = tile.TileFrameY / data.CoordinateFullHeight;
        int height = coordHeight < data.CoordinateHeights.Length ? data.CoordinateHeights[coordHeight] : 1;
        Rectangle source = new(tile.TileFrameX, tile.TileFrameY, 16, height);

        if (distorted)
        {
            ulong randSeed = Main.TileFrameSeed ^ (ulong)((long)j << 32 | (uint)i);
            for (int c = 0; c < 7; c++) //Draw our glowmask with a randomized position
            {
                float shakeX = Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
                float shakeY = Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;
                Vector2 offset = new(shakeX, shakeY);

                spriteBatch.Draw(texture, Helpers.GetTilePosition(i, j) + offset, source, (color with { A = 0 }) * 0.4f, 0, Vector2.Zero, 1, SpriteEffects.None, 0f);
            }
        }
        else
        {
            spriteBatch.Draw(texture, Helpers.GetTilePosition(i, j), source, Color.White, 0, Vector2.Zero, 1, SpriteEffects.None, 0);
        }
    }
}

public abstract class FurnitureTile : ModTile
{
    /// <summary> The most common color for furniture tiles on the map. </summary>
    public static readonly Color MapColor = new(190, 140, 110);

    /// <summary> The item type dropped by this tile. </summary>
    public int ItemType => TileLoader.GetItemDropFromTypeAndStyle(Type);

    /// <summary> The name of this furniture tile's type, corresponding to a class annoted by <see cref="FurnitureTypeAttribute"/> For example, 
    /// <code>nameof(BathtubTile)</code></summary>
    public string FurnitureName
    {
        get
        {
            if (_furnitureName == null)
            {
                Type currentType = GetType();

                while (currentType == null || Attribute.GetCustomAttribute(currentType, typeof(FurnitureTypeAttribute), false) == null)
                    currentType = currentType.BaseType; //Crawl down the inheritance chain until a furniture type is found

                _furnitureName = (currentType == null) ? Name : currentType.Name; //Cache
            }

            return _furnitureName;
        }
    }

    /// <inheritdoc/>
    public override string Name => _name ?? base.Name;

    /// <inheritdoc/>
    public override string Texture => _texture ?? base.Texture;

    private string _furnitureName;
    private string _name;
    private string _texture;

    /// <summary> Overrides the texture and name of this ModTile. </summary>
    internal void SetFullName(string fullName)
    {
        string[] split = fullName.Split('.');

        _name = split[split.Length - 1];
        _texture = fullName.Replace('.', '/');
    }

    /// <inheritdoc/>
    public override void SetStaticDefaults()
    {
        if (Helpers.TryGetBlockItem(this, out ModItem modItem))
            RegisterItemDrop(modItem.Type);
    }
}
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Archonate.Content.Tiles.CraftingStations
{
    public class DemonSteelForge : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 215;
            MineResist = 6f;
            Main.tileSolid[Type] = false;
            Main.tileSolidTop[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileFrameImportant[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(89, 79, 79));
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.CoordinateHeights = [16, 18];
            TileObjectData.addTile(Type);
        }
    }
}
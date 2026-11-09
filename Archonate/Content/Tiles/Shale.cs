using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Tiles
{
    public class Shale : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 45;
            MineResist = 2f;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(100, 100, 120));
            Main.tileLighted[Type] = true;
            Main.tileMergeDirt[Type] = true;
        }

        public override void PostTileFrame(int i, int j, int up, int down, int left, int right, int upLeft, int upRight, int downLeft, int downRight)
        {
            Tile current = Main.tile[i, j];
            switch((i-j)%3)
            {
                case 0:
                    current.TileFrameX += 288;
                    break;
                case 2:
                    current.TileFrameX += 576;
                    break;
            }
        }
    }
}
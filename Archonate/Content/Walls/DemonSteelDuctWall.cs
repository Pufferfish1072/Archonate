using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Walls
{
    public class DemonSteelDuctWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(240, 136, 0));
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1.20f;
            g = 0.68f;
            b = 0;
        }
        public override bool WallFrame(int i, int j, bool randomizeFrame, ref int style, ref int frameNumber)
        {
            Tile tile = Main.tile[i, j];
            if ((Main.tile[i - 1, j].WallType == this.Type || Main.tile[i - 1, j].WallType == 0)
                && (Main.tile[i, j - 1].WallType == this.Type || Main.tile[i, j - 1].WallType == 0)
                && (Main.tile[i + 1, j].WallType == this.Type || Main.tile[i + 1, j].WallType == 0)
                && (Main.tile[i, j + 1].WallType == this.Type || Main.tile[i, j + 1].WallType == 0))
            {
                return true;
            }
            else if(Main.tile[i - 1, j].WallType != 0
                && Main.tile[i, j - 1].WallType != 0
                && Main.tile[i + 1, j].WallType != 0
                && Main.tile[i, j + 1].WallType != 0)
            {
                tile.WallFrameY = 180;
                if (Main.tile[i - 1, j].WallType == this.Type)
                {
                    if (Main.tile[i + 1, j].WallType == this.Type)
                    {
                        tile.WallFrameX = 180;
                    }
                    else
                    {
                        tile.WallFrameX = 0;
                    }
                }
                else if (Main.tile[i, j - 1].WallType == this.Type)
                {
                    if (Main.tile[i, j + 1].WallType == this.Type)
                    {
                        tile.WallFrameX = 216;
                    }
                    else
                    {
                        tile.WallFrameX = 36;
                    }
                }
                else if (Main.tile[i + 1, j].WallType == this.Type)
                {
                    if (Main.tile[i - 1, j].WallType == this.Type)
                    {
                        tile.WallFrameX = 180;
                    }
                    else
                    {
                        tile.WallFrameX = 108;
                    }
                }
                else if (Main.tile[i, j + 1].WallType == this.Type)
                {
                    if (Main.tile[i, j - 1].WallType == this.Type)
                    {
                        tile.WallFrameX = 216;
                    }
                    else
                    {
                        tile.WallFrameX = 72;
                    }
                }
                else
                {
                    tile.WallFrameX = 252;
                }
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
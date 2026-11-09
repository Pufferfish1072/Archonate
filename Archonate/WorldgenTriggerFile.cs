using System;
using System.Drawing;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Enums;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Archonate
{
    public class WorldgenTrigger : ModSystem
    {
        Random random = new Random();
        public static bool JustPressed(Keys key)
        {
            return Main.keyState.IsKeyDown(key) && !Main.oldKeyState.IsKeyDown(key);
        }
        public override void PostUpdateWorld()
        {
            if (JustPressed(Keys.D1))
                SpawnWorldgen((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
        }

        private void SpawnWorldgen(int x, int y)
        {
            Dust.QuickBox(new Vector2(x, y) * 16, new Vector2(x + 1, y + 1) * 16, 2, Microsoft.Xna.Framework.Color.YellowGreen, null);

            // Code to test placed here:
            Microsoft.Xna.Framework.Point start = new Microsoft.Xna.Framework.Point(x, y);
            WorldUtils.Gen(start, new MountainShape(8, 18), new Actions.SetTile((ushort)ModContent.TileType<Content.Tiles.Shale>()));
            WorldUtils.Gen(start, new MountainShape(8,18), new Actions.SetFrames());
        }
    }

    public class MountainShape : GenShape
    {
        Random random = new Random();
        int height;
        int width;
        public MountainShape(int width, int height)
        {
            this.width = width;
            this.height = -height;
        }

        public override bool Perform(Microsoft.Xna.Framework.Point origin, GenAction action)
        {
            int i = 0;
            int j = 0;
            int dx = 0;
            int dy = -1;
            int peaks = random.Next(3,9);
            Microsoft.Xna.Framework.Point[] peakCoords = new Microsoft.Xna.Framework.Point[peaks];
            for(int n = 0; n < peaks; n++)
            {
                j = 0;
                peakCoords[n] = new Microsoft.Xna.Framework.Point((n-(int) (peaks/2)) * 2 * (int) (width / peaks) + random.Next(-width / 10, width / 10), random.Next(height, height / 4));
                if (!UnitApply(action, origin, origin.X + peakCoords[n].X, origin.Y + peakCoords[n].Y) && _quitOnFail)
                    return false;
                while(j < origin.Y)
                {
                    j--;
                    if (!UnitApply(action, origin, origin.X + peakCoords[n].X, origin.Y + peakCoords[n].Y) && _quitOnFail)
                        return false;
                }
            }
            while (j > height && Math.Abs(i) <= width)
            {
                
                //if (!UnitApply(action, origin, origin.X + i, origin.Y + j) && _quitOnFail)
                    //return false;
                //dx = random.Next(-1,2);
                (i,j) = (i+dx,j+dy);
            }
            return true;
        }
    }
}
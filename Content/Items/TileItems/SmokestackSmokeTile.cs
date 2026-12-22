using Archonate.Content.Tiles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Items.TileItems
{
    internal class SmokestackSmokeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 20;
            MineResist = 1f;
            Main.tileSolid[Type] = false;
            Main.tileBlockLight[Type] = false;
            Main.tileLighted[Type] = false;
        }

        public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
        {
            Gore.NewGore(null, new Vector2(i, j), new Vector2(Main.rand.Next(-1,2)/10, -1), 99);
        }
    }
}

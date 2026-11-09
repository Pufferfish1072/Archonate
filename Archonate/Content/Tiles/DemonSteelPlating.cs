using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Tiles
{
    public class DemonSteelPlating : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 215;
            MineResist = 4f;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(49,39,39));
        }
    }
}
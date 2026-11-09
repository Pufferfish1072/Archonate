using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Tiles
{
    public class DemonSteelDuct : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 215;
            MineResist = 4f;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(240, 136, 0));
            Main.tileLighted[Type] = true;
        }
        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 1.20f;
            g = 0.68f;
            b = 0;
        }
    }
}
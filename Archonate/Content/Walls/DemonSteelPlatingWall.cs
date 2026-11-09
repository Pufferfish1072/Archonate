using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Walls
{
    public class DemonSteelPlatingWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            AddMapEntry(new Microsoft.Xna.Framework.Color(29, 19, 19));
        }
    }
}
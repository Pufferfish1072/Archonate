using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Archonate.Content.Tiles
{
    public class DemonSteelIngot : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 215;
            MineResist = 4f;
            Main.tileSolid[Type] = true;
            Main.tileSolidTop[Type] = true;
            Main.tileBlockLight[Type] = false;
            Main.tileFrameImportant[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            TileObjectData.addTile(Type);
            AddMapEntry(new Microsoft.Xna.Framework.Color(49, 39, 39));
        }
    }
}
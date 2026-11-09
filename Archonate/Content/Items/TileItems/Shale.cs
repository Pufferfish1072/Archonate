using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Items.TileItems
{
    public class Shale : ModItem
    { 
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Shale>(), 0);
            Item.value = 0;
        }
    }
}
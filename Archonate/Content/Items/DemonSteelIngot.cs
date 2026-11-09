using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelIngot : ModItem
    {
        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.value = 16000;
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.DemonSteelIngot>(), 0);
        }
    }
}
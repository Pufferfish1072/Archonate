using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelForge : ModItem
    {
        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.value = 64000;
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>(), 0);
        }
    }
}
using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelPlatform : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.DemonSteelPlatform>(), 0);
            Item.value = 120;
        }
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelPlating>())
                .Register();
        }
    }
}
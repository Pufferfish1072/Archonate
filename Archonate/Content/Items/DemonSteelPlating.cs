using Archonate.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelPlating : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.DemonSteelPlating>(), 0);
            Item.value = 240;
        }
        public override void AddRecipes()
        {
            CreateRecipe(50)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelIngot>())
                .Register();

            CreateRecipe(1)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelPlatform>(), 2)
                .Register();
        }
    }
}
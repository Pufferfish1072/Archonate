using Archonate.Content.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelPlatingWall : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<Walls.DemonSteelPlatingWall>());
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelPlating>())
                .Register();
        }
    }
}
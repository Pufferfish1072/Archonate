using Archonate.Content.Walls;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelDuctWall : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<Walls.DemonSteelDuctWall>());
            Item.value = 60;
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelDuct>())
                .Register();
        }
    }
}
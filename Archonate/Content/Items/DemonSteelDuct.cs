using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class DemonSteelDuct : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.DemonSteelDuct>(), 0);
            Item.value = 240;
        }
        public override void AddRecipes()
        {
            CreateRecipe(50)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelIngot>())
                .AddIngredient(ModContent.ItemType<MoltenCore>())
                .Register();
        }
    }
}
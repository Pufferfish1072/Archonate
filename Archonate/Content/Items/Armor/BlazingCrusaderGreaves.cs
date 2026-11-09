using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Legs)]
    public class BlazingCrusaderGreaves : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = 165000;
            Item.width = 11;
            Item.height = 6;
            Item.defense = 16;
        }
        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelIngot>(), 9)
                .AddIngredient(ModContent.ItemType<MoltenCore>(), 3)
                .Register();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.07f;
            player.moveSpeed += 0.1f;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<BlazingCrusaderBreastplate>() && head.type == ModContent.ItemType<BlazingCrusaderHelm>();
        }
    }
}
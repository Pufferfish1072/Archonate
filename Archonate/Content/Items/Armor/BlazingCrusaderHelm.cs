using System.Security.Cryptography.X509Certificates;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;
using Archonate.Content.Buffs;

namespace Archonate.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Head)]
    public class BlazingCrusaderHelm : ModItem
    {
        public readonly int meleeDamageBonus = 7;
        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawHead[Item.headSlot] = false;
        }
        public override void SetDefaults()
        {
            Item.value = 180000;
            Item.width = 9;
            Item.height = 11;
            Item.defense = 21;
        }
        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelIngot>(), 12)
                .AddIngredient(ModContent.ItemType<MoltenCore>(), 4)
                .Register();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += meleeDamageBonus / 100f;
            player.GetModPlayer<InflictOnFirePlayer>().helmEquipped = true;
        }
        //public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(meleeDamageBonus);
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<BlazingCrusaderBreastplate>() && legs.type == ModContent.ItemType<BlazingCrusaderGreaves>();
        }
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<InflictOnFirePlayer>().setWorn = true;
            //player.GetModPlayer<BlazingShoulderRamPlayer>().setWorn = true;
            player.setBonus = "Debuffs inflicted by this armor set's effects now deal\n5% of your DPS as damage, upped to 7.5% when both are applied.";
        }
    }
    public class InflictOnFirePlayer : ModPlayer
    {
        public bool helmEquipped = false;
        public bool setWorn = false;
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.DamageType.CountsAsClass(DamageClass.Melee) && helmEquipped == true)
            {
                if (setWorn == true)
                {
                    target.AddBuff(ModContent.BuffType<BlazingCrusaderFire>(), 120);
                }
                else
                {
                    target.AddBuff(BuffID.OnFire, 120);
                }
            }
        }
        public override void ResetEffects()
        {
            helmEquipped = false;
        }
    }
}
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Terraria.GameInput;
using System.Security.Cryptography.Xml;
using System;
using System.Numerics;
using System.Drawing;
using MonoMod.Cil;
using Archonate.Content.Buffs;
using System.Security.Policy;

namespace Archonate.Content.Items.Armor
{
    [AutoloadEquip(EquipType.Body)]
    public class BlazingCrusaderBreastplate : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = 204000;
            Item.width = 13;
            Item.height = 11;
            Item.defense = 22;
        }
        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddTile(ModContent.TileType<Tiles.CraftingStations.DemonSteelForge>())
                .AddIngredient(ModContent.ItemType<DemonSteelIngot>(), 15)
                .AddIngredient(ModContent.ItemType<MoltenCore>(), 5)
                .Register();
        }
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.1f;
            player.GetCritChance(DamageClass.Melee) += 8;
        }
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == ModContent.ItemType<BlazingCrusaderHelm>() && legs.type == ModContent.ItemType<BlazingCrusaderGreaves>();
        }
    }

    //public class BlazingShoulderRamPlayer : ModPlayer
    //{
    //    public bool breastplateEquipped = false;
    //    public bool setWorn = false;
    //    bool alreadyHit = false;
    //    private int dashVelocity = 0;
    //    private int dashCooldown = 15;
    //    private int dashTimer = 0;
    //    Random randomizer = new Random();
    //    private Microsoft.Xna.Framework.Vector2 dustPosition;
    //    private Microsoft.Xna.Framework.Vector2 playerVelocityWithDash = new Microsoft.Xna.Framework.Vector2(0, 0);
    //    Microsoft.Xna.Framework.Rectangle playerHitBox;
    //    public override void ResetEffects()
    //    {
    //        breastplateEquipped = false;
    //    }
    //    public override void ProcessTriggers(TriggersSet triggersSet)
    //    {
    //        if (dashCooldown > 0 && dashTimer == 0)
    //        {
    //            dashCooldown--;
    //        }
    //        if (CalamityKeybinds.DashHotkey.JustPressed == true && dashCooldown == 0 && breastplateEquipped == true)
    //        {
    //            playerHitBox = new Microsoft.Xna.Framework.Rectangle((int) Player.position.X, (int) Player.position.Y, Player.width, Player.height);
    //            if (Player.controlLeft)
    //            {
    //                dashVelocity = -10;
    //                playerVelocityWithDash.X = dashVelocity;
    //                Player.velocity.X = playerVelocityWithDash.X;
    //                dashCooldown = 15;
    //                dashTimer = 15;
                    
    //            }
    //            else if (Player.controlRight)
    //            {
    //                dashVelocity = 10;
    //                playerVelocityWithDash.X = dashVelocity;
    //                Player.velocity.X = playerVelocityWithDash.X;
    //                dashCooldown = 15;
    //                dashTimer = 15;
    //            }
    //        }
    //        if (dashTimer > 0)
    //        {
    //            dashTimer--;
    //            for (int i = 0; i < 6; i++)
    //            {
    //                dustPosition.X = Player.position.X + randomizer.Next(1,8);
    //                dustPosition.Y = Player.position.Y + randomizer.Next(1, 40);
    //                Dust.NewDust(dustPosition,4,4,DustID.Torch);
    //            }
    //            playerHitBox.X = (int)Player.position.X;
    //            playerHitBox.Y = (int)Player.position.Y;
    //            foreach(NPC target in Main.ActiveNPCs)
    //            {
    //                if (playerHitBox.Intersects(target.getRect()))
    //                {
    //                    if (!target.dontTakeDamage && !target.friendly && alreadyHit == false)
    //                    {
    //                        int damage = (int)Player.GetTotalDamage(DamageClass.Melee).ApplyTo(180);
    //                        float knockback = Player.GetTotalKnockback(DamageClass.Melee).ApplyTo(1.2f);
    //                        bool rollCrit = Main.rand.Next(100) < Player.GetTotalCritChance(DamageClass.Melee);
    //                        Player.ApplyDamageToNPC(target, damage, knockback, Player.direction, rollCrit);
    //                        if (setWorn == true)
    //                        {
    //                            target.AddBuff(ModContent.BuffType<BlazingCrusaderHellfire>(), 1200);
    //                        }
    //                        else
    //                        {
    //                            target.AddBuff(BuffID.OnFire3, 120);
    //                        }
    //                        Player.GiveImmuneTimeForCollisionAttack(15);
    //                        alreadyHit = true;
    //                    }
    //                }
    //            }
    //        }
    //        if(dashTimer == 0)
    //        {
    //            alreadyHit = false;
    //        }
    //    }
    //}
}
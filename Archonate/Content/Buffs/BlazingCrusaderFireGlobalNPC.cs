using Archonate.Content.Buffs;
using Terraria.ModLoader;
using Terraria;
using System;

public class BlazingCrusaderFireGlobalNPC : GlobalNPC
{
    public static int debuffDamage;
    public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
    {
        return true;
    }
    public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
    {
        debuffDamage = (int)(0.1 * player.HeldItem.damage * (60f / player.itemTimeMax) * (1 + (player.HeldItem.crit / 100f)));
        if (debuffDamage < 2)
        {
            debuffDamage = 2;
        }
    }
    public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
    {
        if (hit.DamageType == DamageClass.Melee)
        {
            projectile.TryGetOwner(out var owner);
            debuffDamage = (int)(0.1 * owner.HeldItem.damage * (60f / owner.itemTimeMax) * (1 + (owner.HeldItem.crit / 100f)));
            if(debuffDamage < 2)
            {
                debuffDamage = 2;
            }
        }
    }
    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        damage = 0;
        if (npc.HasBuff<BlazingCrusaderFire>())
        {
            if (npc.HasBuff<BlazingCrusaderHellfire>())
            {
                int tempDamage = (int)(debuffDamage * 1.5);
                npc.lifeRegen -= tempDamage;
                damage += tempDamage / 2;
            }
            else
            {
                npc.lifeRegen -= debuffDamage;
                damage += debuffDamage / 2;
            }
        }
        if (npc.HasBuff<BlazingCrusaderHellfire>())
        {
            if (npc.HasBuff<BlazingCrusaderFire>())
            {
                int tempDamage = (int)(debuffDamage * 1.5);
                npc.lifeRegen -= tempDamage;
                damage += tempDamage / 2;
            }
            else
            {
                npc.lifeRegen -= debuffDamage;
                damage += debuffDamage / 2;
            }
        }
    }
}
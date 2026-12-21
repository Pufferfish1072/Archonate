using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Archonate.Content.DashEffects
{
    //public class BlazingShoulderRamDashEffect : PlayerDashEffect
    //{
    //    public static new string ID = "Blazing Shoulder Ram";
    //    public override DashCollisionType CollisionType => DashCollisionType.ShieldSlam;
    //    public override bool IsOmnidirectional => false;
    //    public bool alreadyHit = false;
    //    public override float CalculateDashSpeed(Player player)
    //    {
    //        return 20f;
    //    }
    //    public override void OnDashEffects(Player player)
    //    {
    //        alreadyHit = false;
    //    }
    //    public override void MidDashEffects(Player player, ref float dashSpeed, ref float dashSpeedDecelerationFactor, ref float runSpeedDecelerationFactor)
    //    {
    //        timeRemaining += 1;
    //    }

    //    public override void OnHitEffects(Player player, NPC npc, IEntitySource source, ref DashHitContext hitContext)
    //    {
    //        if(!alreadyHit)
    //        {
    //            alreadyHit = true;
    //        }
    //        if (player.velocity.X != 0f)
    //        {
    //            hitContext.HitDirection = Math.Sign(player.velocity.X);
    //        }
    //        else
    //        {
    //            hitContext.HitDirection = player.direction;
    //        }
    //        hitContext.PlayerImmunityFrames = 15;
    //        hitContext.damageClass = DamageClass.Melee;
    //        hitContext.BaseDamage = 200;
    //        hitContext.BaseKnockback = 1f;
    //    }
    //}
}
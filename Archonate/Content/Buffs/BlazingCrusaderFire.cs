using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Archonate.Content.Buffs
{
    public class BlazingCrusaderFire : ModBuff
    {
        Random randomizer = new Random();
        Microsoft.Xna.Framework.Vector2 dustPosition = new Microsoft.Xna.Framework.Vector2(0, 0);
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            if(npc.lifeRegen > 0)
            {
                npc.lifeRegen = 0;
            }
            dustPosition.X = npc.position.X + randomizer.Next(1,npc.width);
            dustPosition.Y = npc.position.Y + randomizer.Next(1, npc.height);
            Dust.NewDust(dustPosition, 4, 4, DustID.Torch);
        }
    }
}
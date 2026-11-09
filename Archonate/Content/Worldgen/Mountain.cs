using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework.Input;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using Terraria.Enums;
using Terraria.WorldBuilding;
using Terraria.Localization;

namespace Archonate.Content.Worldgen
{
    public class MountainGen : ModSystem
    {
        public static LocalizedText MountainPassMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            MountainPassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(MountainPassMessage)}"));
        }
    }

    /*public class MountainPass : GenPass
    {
        
    }*/
}
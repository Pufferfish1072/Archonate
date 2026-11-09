using Terraria.ModLoader;

namespace Archonate.Content.Items
{
    public class MoltenCore : ModItem
    {
        public override void SetDefaults()
        {
            Item.maxStack = 9999;
            Item.value = 42000;
        }
    }
}
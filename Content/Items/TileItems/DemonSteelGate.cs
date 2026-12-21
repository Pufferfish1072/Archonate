using Terraria;
using Terraria.ModLoader;

namespace Archonate.Content.Items.TileItems
{
    public class DemonSteelGate : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Doors.DemonSteelGateClosed>(), 0);
            Item.value = 2400;
        }
    }
}

using Steamworks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.WorldBuilding;
using Archonate.Content.Items.TileItems;

namespace Archonate.Content.Tiles.Doors
{
    public class DemonSteelGateClosed : ModTile
    {
        public override void SetStaticDefaults()
        {
            MinPick = 215;
            MineResist = 8f;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileFrameImportant[Type] = true;

            TileID.Sets.DrawTileInSolidLayer[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.NotReallySolid[Type] = true;

            AddMapEntry(new Microsoft.Xna.Framework.Color(89, 79, 79), Language.GetText("MapObject.Door"));

            TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
            TileObjectData.newTile.Width = 1;
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.Origin = new Terraria.DataStructures.Point16(0, 0);
            TileObjectData.newTile.CoordinateHeights = [16,16,16,16,16];
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.UsesCustomCanPlace = true;
            TileObjectData.addTile(Type);
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.noThrow = 2;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<DemonSteelGate>();
        }

        public override bool RightClick(int i, int j)
        {
            int x = TileObjectData.TopLeft(i, j).X;
            int y = TileObjectData.TopLeft(i, j).Y;
            for (int k = y; k < y + 5; k++)
            {
                WorldUtils.ClearTile(x, k);
            }
            WorldGen.PlaceTile(x, y, ModContent.TileType<DemonSteelGateOpen>());
            return true;
        }

        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
        {
            return true;
        }
    }
}

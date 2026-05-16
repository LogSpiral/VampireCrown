using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace VampireCrown
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class VampireCrown : Mod
    {

    }
    [AutoloadEquip(EquipType.Face)]
    public class VampireCrownItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;

            base.SetDefaults();
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<VCPlayer>().HasCrown = true;
            player.GetModPlayer<VCPlayer>().ShowCrown = !hideVisual;

            base.UpdateAccessory(player, hideVisual);
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.VampireBanner, 10).AddIngredient(ItemID.BrokenBatWing).AddTile(TileID.MythrilAnvil).Register();
            base.AddRecipes();
        }

    }
    public class VCPlayer : ModPlayer
    {
        public bool HasCrown;
        public bool ShowCrown;
        public override void ResetEffects()
        {
            HasCrown = false;
            ShowCrown = false;
            base.ResetEffects();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (HasCrown && target.CanBeChasedBy())
                Projectile.NewProjectile(Player.GetSource_OnHit(target), target.Center, Main.rand.NextVector2Unit() * Main.rand.NextFloat(0, 16), ProjectileID.VampireHeal, 0, 0, Player.whoAmI, Player.whoAmI, Math.Clamp(damageDone * .01f, 1, 3));
            base.OnHitNPC(target, hit, damageDone);
        }
    }
    public class VCDrawLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            var mplr = drawInfo.drawPlayer?.GetModPlayer<VCPlayer>();
            return mplr?.ShowCrown == true;
        }
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            //Vector2 pos = drawInfo.drawPlayer.Center - Main.screenPosition + drawInfo.drawPlayer.gfxOffY * Vector2.UnitY;
            Vector2 pos = drawInfo.Position - Main.screenPosition;

            pos = new Vector2((int)pos.X, (int)pos.Y) + new Vector2(-4, -12 + (drawInfo.drawPlayer.gravDir == 1 ? 0 : (drawInfo.headOnlyRender ? 6 : 48)));
            pos.Y += (drawInfo.drawPlayer.bodyFrame.Y / 56) switch
            {
                7 or 8 or 9 or 14 or 15 or 16 => -2,
                _ => 0
            } * drawInfo.drawPlayer.gravDir;
            var data = new DrawData(ModContent.Request<Texture2D>("VampireCrown/VampireCrownItem_Equipped", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value, pos, null, drawInfo.colorArmorHead, 0, default, 1f, drawInfo.playerEffect, 0);
            data.shader = drawInfo.cFace;
            drawInfo.DrawDataCache.Add(data);
        }
    }
}

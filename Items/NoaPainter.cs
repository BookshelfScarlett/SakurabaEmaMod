using SakurabaEmaMod.Globals.Class;
using SakurabaEmaMod.Globals.Enums;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Projs;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Items
{
    public class NoaPainter : CharactorItem
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override short SetCharactor => ManosabaGirlID.JougasakiNoah;
        public override string Texture => GetAsset("Items");
        public override bool AllowPrefix(int pre) => false;
        public int FlavorTooltipIndex = -1;
        public override void ExSD()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ProjectileType<NoaPainterProj>();
            Item.shootSpeed = 12f;
            Item.channel = true;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            //遍历一遍寻找需要绘制的特殊台词位置的索引
            //这里需要把对应的原罪名与原罪文本直接植入到物品名的下方，让其看起来比较协调
            FlavorTooltipIndex = tooltips.FindIndex(line => line.Name == "ItemName" && line.Mod == "Terraria");
            //通过本地化路径获取相应的内容，一个是原罪名，第二个为原罪文本
            string value = ManosabaMethods.ToLangValue(this.GetLocalizedValue("SinnerType"));
            string realTooltipValue = ManosabaMethods.ToLangValue(this.GetLocalizedValue("SinnerTooltip"));
            //实例化TooltipLine，这里的名字不能乱写，需要作为后面绘制特殊效果用的一个索引
            TooltipLine flavorTooltip = new TooltipLine(Mod, "SinnerTypeName", value);
            TooltipLine realTooltip = new TooltipLine(Mod, "SinnerTooltipName", realTooltipValue);
            //植入Tooltip。
            tooltips.Insert(FlavorTooltipIndex + 1, flavorTooltip);
            tooltips.Insert(FlavorTooltipIndex + 2, realTooltip);
        }
        public override bool CanShoot(Player player)
        {
            return base.CanShoot(player);
        }
    }
}

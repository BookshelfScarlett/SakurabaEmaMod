using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SakurabaEmaMod.Core.Configs;
using SakurabaEmaMod.Globals.Enums;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Globals.SideTextPanel;
using SakurabaEmaMod.Rarity;
using SakurabaEmaMod.Rarity.RarityDrawHandler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Globals.Class
{
    public struct SideTextColor(Color textColor, Color titleColor, Color textEdgeColor, Color titleEdgeColor, Color backgroundColor, Color backgroundEdgeColor)
    {
        public Color TextColor = textColor;
        public Color TitleColor = titleColor;
        public Color TextEdgeColor = textEdgeColor;
        public Color TitleEdgeColor = titleEdgeColor;
        public Color BackgroundColor = backgroundColor;
        public Color BackgroundEdgeColor = backgroundEdgeColor;
    }

    public abstract class CharactorVanityAlt : ModItem, ILocalizedModType
    {
        /// <summary>
        /// shorthand
        /// </summary>
        public ManosabaClientConfig Configs = ManosabaClientConfig.Instance;
        public override string LocalizationCategory => "Items";
        /// <summary>
        /// 必须实现的东西
        /// <br>用于表示这个物品的归属人</br>
        /// </summary>
        protected abstract Charactor SetCharactor { get; }
        protected virtual bool IsVanityItem => true;
        public string TexturePath => $"SakurabaEmaMod/Assets/Texture/CharactorSets/{CharactorManager.ConvertToName(SetCharactor)}/";
        public override string Texture => $"{TexturePath}Item";
        public virtual SideTextColor VanityData { get; set; }
        public override void SetDefaults()
        {
            Item.width = Item.height = 32;
            Item.rare = RarityType<EmptyRarity>();
            Item.vanity = true;
            Item.accessory = true;
            ExSD();
        }
        public override void SetStaticDefaults()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            if (IsVanityItem)
            {
                int equipSlotHead = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
                int equipSlotBody = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
                int equipSlotLegs = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);

                ArmorIDs.Head.Sets.DrawHead[equipSlotHead] = false;
                ArmorIDs.Body.Sets.HidesTopSkin[equipSlotBody] = true;
                ArmorIDs.Body.Sets.HidesArms[equipSlotBody] = true;
                ArmorIDs.Legs.Sets.HidesBottomSkin[equipSlotLegs] = true;
            }
            ExSSD();
        }
        public virtual void ExSSD() { }
        public virtual void ExSD() { }
        public override void Load()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            if (IsVanityItem)
            {
                EquipLoader.AddEquipTexture(Mod, TexturePath + "Head", EquipType.Head, this);
                EquipLoader.AddEquipTexture(Mod, TexturePath + "Body", EquipType.Body, this);
                EquipLoader.AddEquipTexture(Mod, TexturePath + "Legs", EquipType.Legs, this);
            }
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (!hideVisual)
            {
                player.ManosabaMod().ManosabaGirl = SetCharactor.ConvertToShortID();
            }
        }
        public override void UpdateVanity(Player player)
        {
            player.ManosabaMod().ManosabaGirl = SetCharactor.ConvertToShortID();
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            //遍历一遍寻找需要绘制的特殊台词位置的索引
            //这里需要把对应的原罪名与原罪文本直接植入到物品名的下方，让其看起来比较协调
            if (ManosabaClientConfig.Instance.TraditionalTooltipShowcase)
            {
                int FlavorTooltipIndex = tooltips.FindIndex(line => line.Name == "ItemName" && line.Mod == "Terraria");
                //通过本地化路径获取相应的内容，一个是原罪名，第二个为原罪文本
                string value = ManosabaMethods.ToLangValue(this.GetLocalizedValue("SinnerType"));
                string realTooltipValue = ManosabaMethods.ToLangValue(this.GetLocalizedValue("SinnerTooltip"));
                string[] textBundle = realTooltipValue.Split('\n');
                //实例化TooltipLine，这里的名字不能乱写，需要作为后面绘制特殊效果用的一个索引
                TooltipLine flavorTooltip = new TooltipLine(Mod, "SinnerTypeName", value);
                //植入Tooltip。
                tooltips.Insert(FlavorTooltipIndex + 1, flavorTooltip);
                for (int i = 0; i < textBundle.Length; i++)
                {
                    TooltipLine realTooltip = new TooltipLine(Mod, "SinnerTooltipName" + i, textBundle[i]);
                    tooltips.Insert(FlavorTooltipIndex + 2+i, realTooltip);
                }
            }
        }
        public override bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
        {
            string sinnerType = this.GetLocalizedValue("SinnerType");
            string sinnerTooltip = this.GetLocalizedValue("SinnerTooltip");
            List<SideTextPanelData> list = [SideTextPanelMethods.RegisterToPanel(sinnerType, "1", VanityData.TitleColor, true)];
            string[] textBundle = sinnerTooltip.Split('\n');
            for (int i = 0; i < textBundle.Length; i++)
            {
                list.Add(SideTextPanelMethods.RegisterToPanel(textBundle[i], "PanelTooltip" + i, VanityData.TextColor, false));
            }
            if (ManosabaClientConfig.Instance.NoCharactorAvatar)
            {
                SideTextPanelMethods.DrawSideTextEdgePanelWithTitleEdge(lines, list, x, y, VanityData.TextEdgeColor, VanityData.TitleEdgeColor, true, .85f, VanityData.BackgroundColor, VanityData.BackgroundEdgeColor, default, 0, true);
            }
            else
            {
                if (!ManosabaClientConfig.Instance.TraditionalTooltipShowcase)
                {
                    Texture2D AvatorTexture = Request<Texture2D>(TexturePath + "Avatar").Value;
                    List<SideTextPanelData> list2 = [SideTextPanelMethods.RegisterToPanel("0", "PanelTexture", default, false, 1, -1, AvatorTexture)];
                    IReadOnlyList<SideTextPanelData>[] array = [list, list2];
                    SideTextPanelMethods.DrawMultipleSideTextEdgePanel(lines, array, x, y, VanityData.TextEdgeColor, VanityData.TitleEdgeColor, true, .85f, VanityData.BackgroundColor, VanityData.BackgroundEdgeColor, VanityData.TitleColor, 0, true);
                }
                else
                {
                    Texture2D AvatorTexture = Request<Texture2D>(TexturePath + "Avatar").Value;
                    List<SideTextPanelData> list2 = [SideTextPanelMethods.RegisterToPanel("0", "PanelTexture", default, false, 1, -1, AvatorTexture)];
                    //IReadOnlyList<SideTextPanelData>[] array = [list, list2];
                    SideTextPanelMethods.DrawSideTextEdgePanelWithTitleEdge(lines, list2, x, y,Color.White,Color.White, true, .85f, VanityData.BackgroundColor, VanityData.BackgroundEdgeColor,default, 0, true);

                }
            }
            return base.PreDrawTooltip(lines, ref x, ref y);
        }
        public override void PostDrawTooltipLine(DrawableTooltipLine line)
        {
            if (line.IsItemName())
                RarityDrawHelper.OverrideItemName(line, SetCharactor);
            if ((line.Name == "Equipable" || line.Name == "Vanity") && line.Mod == "Terraria")
                RarityDrawHelper.OverrideOtherTooltip(line, SetCharactor);
            if(line.Name.Contains("Tooltip")&&line.Mod=="Terraria")
            {
                RarityDrawHelper.OverrideOtherTooltip(line, SetCharactor);

            }
            if (!ManosabaClientConfig.Instance.TraditionalTooltipShowcase)
                return;
            if(line.Name=="SinnerTypeName"&&line.Mod==Mod.Name)
            {
                RarityDrawHelper.QuickSetupRarityBackground(line,VanityData.BackgroundColor);
                RarityDrawHelper.OverrideOtherTooltip(line, SetCharactor);

            }
            if(line.Name.Contains("SinnerTooltipName")&&line.Mod==Mod.Name)
            {
                RarityDrawHelper.OverrideOtherTooltip(line, SetCharactor);

            }
        }
        public override void PostUpdate()
        {
            if (Configs.ParticleDontEmitLight)
                Lighting.AddLight(Item.Center, TorchID.White);
        }
    }
}

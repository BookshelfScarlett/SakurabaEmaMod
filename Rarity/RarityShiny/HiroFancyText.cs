using Microsoft.Xna.Framework;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Rarity.RarityDrawHandler;
using SakurabaEmaMod.Rarity.RarityParticles;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Rarity.RarityShiny
{
    public static class HiroFancyText
    {
        public static void DrawItemName(DrawableTooltipLine line)
        {
            RarityDrawHelper.DrawCustomTooltipLine(line, Color.Red, Color.Lerp(Color.Crimson, Color.Red, 0.4f), Color.Black);
        }
        public static void UpdateItemNameParticle(DrawableTooltipLine line, ref List<RaritySparkle> raritySparkles)
        {
            Vector2 textSize = line.Font.MeasureString(line.Text);
            //在这里手动创建新的粒子，然后我们再将其添加进需要的表单内
            //因为没有实际使用一个总的粒子列表来控制所有的粒子绘制，因此这里都是要进行手动操作的
            if (Main.rand.NextBool(10))
            {
                float scale = Main.rand.NextFloat(0.10f * 0.5f, 0.10f) * 0.8f;
                int lifetime = 80;
                Vector2 position = Main.rand.NextVector2FromRectangle(new(-(int)(textSize.X * 0.5f), -(int)(textSize.Y * 0.3f), (int)textSize.X, (int)(textSize.Y * 0.35f)));
                Vector2 velocity = -Vector2.UnitY * Main.rand.NextFloat(1.5f, 2.15f);
                SakuraPetals sakuraPetals = new(position, velocity, RandLerpColor(Color.Crimson, Color.DarkRed).ToAddColor(), lifetime, RandRotTwoPi, 1f, scale, 0.1f, true);
                raritySparkles.Add(sakuraPetals);
            }

        }
        public static void DrawFlavorName(DrawableTooltipLine line)
        {
            RarityDrawHelper.DrawCustomTooltipLine(line, Color.Black, Color.Lerp(Color.Crimson, Color.Red, 0.4f));
        }
    }
}

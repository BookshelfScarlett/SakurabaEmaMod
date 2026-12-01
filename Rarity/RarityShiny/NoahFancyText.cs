using Microsoft.Xna.Framework;
using SakurabaEmaMod.Rarity.RarityDrawHandler;
using SakurabaEmaMod.Rarity.RarityParticles;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Rarity.RarityShiny
{
    public static class NoahFancyText
    {
        public static void DrawItemName(DrawableTooltipLine line)
        {
            RarityDrawHelper.DrawCustomTooltipLine(line, Color.Silver, Color.Lerp(Color.White, Color.Silver, 0f), Color.Black, 0.8f);
        }
        public static void UpdateItemNameParticle(DrawableTooltipLine line, ref List<RaritySparkle> raritySparkles)
        {
            Vector2 textSize = line.Font.MeasureString(line.Text);
            //在这里手动创建新的粒子，然后我们再将其添加进需要的表单内
            //因为没有实际使用一个总的粒子列表来控制所有的粒子绘制，因此这里都是要进行手动操作的
            if (Main.rand.NextBool(10))
            {
                float scale = Main.rand.NextFloat(0.40f * 0.5f, 0.40f) * 0.4f;
                int lifetime = 80;
                Vector2 position = Main.rand.NextVector2FromRectangle(new(-(int)(textSize.X * 0.5f), -(int)(textSize.Y * 0.7f), (int)textSize.X, (int)(textSize.Y * 0.35f)));
                Vector2 velocity = Vector2.UnitY * Main.rand.NextFloat(0.5f, 1.15f) * 0.41f;
                RarityFullCircle rarityFullCircle = new RarityFullCircle(position, velocity, RandLerpColor(Color.Black, Color.White), lifetime, scale);
                raritySparkles.Add(rarityFullCircle);
            }
            //最后在通用的方法内进行更新
            //RarityDrawHelper.UpdateTooltipParticles(tooltipLine, ref particleList);

        }
        public static void DrawFlavorName(DrawableTooltipLine line)
        {
            RarityDrawHelper.DrawCustomTooltipLine(line, Color.Black, Color.White);

        }
    }
}

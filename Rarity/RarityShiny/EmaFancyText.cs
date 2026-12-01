using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Rarity.RarityDrawHandler;
using SakurabaEmaMod.Rarity.RarityParticles;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Rarity.RarityShiny
{
    public static class EmaFancyText
    {
        public static void DrawItemName(DrawableTooltipLine line)
        {
            //先更新需要的背景图
            line.QuickSetupRarityBackground(Color.Pink);
            //最后画出渐变需要的效果
            DynamicSpriteFont font = line.Font;
            float xa = 0;
            Color strokeColor = Color.White;
            Color targetStrokeColor = Color.Pink;
            Color namecolor = Color.Lerp(Color.Violet, Color.Pink, .35f) * .95f;
            Color targetColor = Color.Lerp(Color.Violet, Color.DeepPink, .5f) * .75f;
            int totalLength = line.Text.Length;
            for (int i = 0; i < totalLength; i++)
            {
                float pro = (i / (float)totalLength);
                string text = line.Text[i].ToString();
                Vector2 size = line.Font.MeasureString(text);
                int cj = (int)(Math.Cos(Main.timeForVisualEffects * 1f / 14 - i * 1) * 15);
                Color color = Color.Lerp(new(namecolor.R + cj, namecolor.G + cj, namecolor.B + cj, namecolor.A),
                    new Color(targetColor.R, targetColor.G + cj, targetColor.B + cj, targetColor.A), EaseInOutQuad(i / (float)totalLength));
                color.R = (byte)(int)Clamp(color.R, 0, 255);
                color.G = (byte)(int)Clamp(color.G, 0, 255);
                color.B = (byte)(int)Clamp(color.B, 0, 255);
                for (int j = 0; j < 8; j++)
                {
                    Color stroke = Color.Lerp(strokeColor, targetStrokeColor, pro);
                    Vector2 textPos = new Vector2(line.X + xa, line.Y) + (TwoPi / 8f * j).ToRotationVector2() * 1.1f;
                    Main.spriteBatch.DrawString(font, text, textPos,
                        stroke, 0, Vector2.Zero, 1f, SpriteEffects.None, 0);
                }
                Main.spriteBatch.DrawString(font, text, new Vector2(line.X + xa, line.Y), color);
                xa += size.X;
            }

            //RarityDrawHelper.DrawCustomTooltipLine(line, Color.HotPink, Color.White, Color.HotPink);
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
                Vector2 velocity = -Vector2.UnitY * Main.rand.NextBool().ToDirectionInt() * Main.rand.NextFloat(0.15f, .215f);
                SakuraPetals sakuraPetals = new(position, velocity, RandLerpColor(Color.LightPink, Color.HotPink).ToAddColor(0), lifetime, RandRotTwoPi, 1.5f, scale, 0.1f, true);
                raritySparkles.Add(sakuraPetals);
            }

        }
        public static void DrawFlavorName(DrawableTooltipLine line)
        {
            //最后画出渐变需要的效果
            DynamicSpriteFont font = line.Font;
            float xa = 0;
            Color namecolor= Color.White;
            Color targetColor = Color.Lerp(Color.LightPink,Color.White,.75f);
            Color strokeColor= Color.Lerp(Color.HotPink, Color.Black, .35f) * .95f;
            Color targetStrokeColor = Color.Lerp(Color.Violet, Color.DeepPink, .25f) * .75f;
            int totalLength = line.Text.Length;
            for (int i = 0; i < totalLength; i++)
            {
                float pro = (i / (float)totalLength);
                string text = line.Text[i].ToString();
                Vector2 size = line.Font.MeasureString(text);
                int cj = (int)(Math.Cos(Main.timeForVisualEffects * 1f / 14 - i * 1) * 15);
                Color color = Color.Lerp(new(namecolor.R + cj, namecolor.G + cj, namecolor.B + cj, namecolor.A),
                    new Color(targetColor.R, targetColor.G + cj, targetColor.B + cj, targetColor.A), EaseInOutQuad(i / (float)totalLength));
                color.R = (byte)(int)Clamp(color.R, 0, 255);
                color.G = (byte)(int)Clamp(color.G, 0, 255);
                color.B = (byte)(int)Clamp(color.B, 0, 255);
                for (int j = 0; j < 8; j++)
                {
                    Color stroke = Color.Lerp(strokeColor, targetStrokeColor, pro);
                    Vector2 textPos = new Vector2(line.X + xa, line.Y) + (TwoPi / 8f * j).ToRotationVector2() * 1.1f;
                    Main.spriteBatch.DrawString(font, text, textPos,
                        stroke, 0, Vector2.Zero, 1f, SpriteEffects.None, 0);
                }
                Main.spriteBatch.DrawString(font, text, new Vector2(line.X + xa, line.Y), color);
                xa += size.X;
            }


        }
    }
}

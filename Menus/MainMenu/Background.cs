using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Menus.Managemments;
using System.Collections.Generic;
using Terraria;

namespace SakurabaEmaMod.Menus.MainMenu
{
    public class ManosabaBackground
    {
        public static float DrawTimer = 0;
        public static float Progress = 0;
        static SpriteBatch SB { get => Main.spriteBatch; }
        /// <summary>
        /// 默认艾玛背景
        /// </summary>
        public static Texture2D UseTex = ManosabaMenuAssets.Still_Ema.Texture.Value;
        public static bool CanChangeMenu = false;
        public static float TheScaleRatios = 0f;
        public static float BackgroundFading = 0f;
        public static void Update()
        {
            UseTex = GetBackgroundOnNeed();
            TheScaleRatios = Lerp(TheScaleRatios, 1f, 0.04f);
            if (TheScaleRatios > 0.98f)
                TheScaleRatios = 1f;
        }
        public static int CurrentBackgroundID = ManosabaMenuID.Ema;
        private static readonly Dictionary<int, int> _menuIDMap = new()
        {
            { ManosabaMenuID.Ema, ManosabaMenuID.Ema },
            { ManosabaMenuID.Hiro, ManosabaMenuID.Hiro },
            { ManosabaMenuID.Anan, ManosabaMenuID.Anan },
            { ManosabaMenuID.Noah, ManosabaMenuID.Noah},
            { ManosabaMenuID.HannaSherry, ManosabaMenuID.HannaSherry},
            { ManosabaMenuID.YukiMeruru, ManosabaMenuID.YukiMeruru },
            { ManosabaMenuID.Margo, ManosabaMenuID.Margo },
        };
        private static readonly Dictionary<int, int> _menuIDMapMinimal = new()
        {
            { ManosabaMenuID.Ema, ManosabaMenuID.Ema },
            { ManosabaMenuID.Hiro, ManosabaMenuID.Hiro },
            { ManosabaMenuID.Anan, ManosabaMenuID.Anan },

        };


        public static Texture2D GetBackgroundOnNeed()
        {
            //这里需要给一个允许更改menu的标记
            //不允许更改menu的时候直接返回默认的text值
            //最主要是为了避免不断地复写json文件导致的性能问题
            if (!CanChangeMenu)
                return UseTex;
            //读取这个Mod文件名，看看是否存在我们需要的名字
            //如果不存在，其余状态下默认返回艾玛的背景。
            CanChangeMenu = false;
            int targetID;
            if (UsingMinimalLoading)
            {
                targetID = _menuIDMapMinimal.TryGetValue(CurrentBackgroundID, out var id) ? id : ManosabaMenuID.Ema;

            }
            else
            {
                targetID = _menuIDMap.TryGetValue(CurrentBackgroundID, out var id) ? id : ManosabaMenuID.Ema;
            }
            ManosabaMenuSystem.Instance.ReimplementJson(targetID);
            return ManosabaMenuAssets.ManosabaBackgroundList[CurrentBackgroundID].Texture.Value;
        }
        public static void DrawBackgound()
        {
            Texture2D backGround = UseTex;
            //这里会引用到update的更新
            //需要手动放缩背景的贴图大小。
            float scaleRatios;
            float targetValue = 0.491f;
            float beginValue = 0.54f;
            if (CurrentBackgroundID > ManosabaMenuID.Margo)
            {
                targetValue = 0.85f;
                beginValue = 1.2f;
            }
            scaleRatios = Clamp(Lerp(beginValue, targetValue, TheScaleRatios), targetValue, beginValue);
            //背景切换。
            SB.Draw(backGround, ManosabaMethods.ScreenCenter(), null, Color.White, 0, backGround.Size() / 2, scaleRatios, 0, 0);
            Rectangle rectangle = new(0, 0, Main.screenWidth, Main.screenHeight);
            Texture2D mask = ManosabaMenuAssets.Main_Mask.Texture.Value;
            Main.spriteBatch.Draw(mask, rectangle, Color.White * Logo.LogoScaleRatios);
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using SakurabaEmaMod.Assets.Register;
using SakurabaEmaMod.Core.Hud;
using SakurabaEmaMod.Globals.Methods;
using SakurabaEmaMod.Menus.AltMenu;
using SakurabaEmaMod.Menus.Class;
using SakurabaEmaMod.Menus.Managemments;
using System;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace SakurabaEmaMod.Menus.MainMenu
{
    public class LoadGame : ManosabaButtonClass
    {
        public static float GeneralWidthOffset = 0f;
        public override bool ShouldDrawText => false;
        public override Texture2D ChosenTexture => ManosabaMenuAssets.Main_LoadGameChosen.Texture.Value;
        public override Texture2D UnChosenTexture => ManosabaMenuAssets.Main_LoadGameUnChosen.Texture.Value;
        public override Vector2 Center => new Vector2(250f, Main.screenHeight - 150f);
        public override int TargetMenuID => MenuID.None;
        public override float ButtonScale => 0.85f;
        public override Rectangle Hitbox => Utils.CenteredRectangle(Position, new Vector2(300, 200));
        public override void OnMouseLeftRelease()
        {
            //播放BloomPV的时候做掉这里避免眼疾手快时意外退出
            if (PVs.BloomVideo.PlayBloom)
                return;

            //需要进入alt的二级ui
            //这里还没设置，待会做二级ui的时候开始弄
            if (!ManosabaHudManager.ActiveDepth[2])
            {
                SoundEngine.PlaySound(ManosabaSounds.Menu_MainChoice);
                ManosabaMenuUpdate.GeneralFadingRatios = 0;
                LoadHud.IsEnable = true;
            }
        }
        public override void DrawString(SpriteBatch sb, Vector2 spritePosition)
        {
            bool isCN = Language.ActiveCulture.Name.Equals("zh-Hans");
            if (!isCN)
                return;

            string textValue = Mod.GetLocalizationKey("Menu.ButtonOption").ToLangValue();
            //实际绘制
            DynamicSpriteFont dynamicSpriteFont = ManosabaFonts.等线.Value;
            Vector2 scale = new(1);
            Vector2 Size = ChatManager.GetStringSize(dynamicSpriteFont, textValue, scale);
            Vector2 ori = Size / 2;
            //绘制的位置一定程度上需要偏移
            //考虑到这里只有一个横条按钮需要用到这个文本。直接硬编码
            Vector2 textPos = spritePosition + Vector2.UnitY * 10f + Vector2.UnitX * -6f;
            ChatManager.DrawColorCodedString(sb, dynamicSpriteFont, textValue, textPos, Color.White * Opacity, 0, ori, scale);
        }


    }
    /// <summary>
    /// 画廊，目前用于跳转成就界面
    /// </summary>
    public class Gallery : ManosabaButtonClass
    {
        public override bool ShouldDrawText => false;
        public override Texture2D ChosenTexture => ManosabaMenuAssets.Main_GalleryChosen.Texture.Value;
        public override Texture2D UnChosenTexture => ManosabaMenuAssets.Main_GalleryUnChosen.Texture.Value;
        public override Vector2 Center => new Vector2(Main.screenWidth / 2 - 300f, Main.screenHeight - 75f);
        //成就的iD名呢？
        public override int TargetMenuID => MenuID.None;
        public override float ButtonScale => 0.65f;
        public override Rectangle Hitbox => base.Hitbox;
        public override void OnMouseLeftRelease()
        {
            //播放BloomPV的时候做掉这里避免眼疾手快时意外退出
            if (PVs.BloomVideo.PlayBloom)
                return;

            //这里还没设置，待会做二级ui的时候开始弄
            if (!ManosabaHudManager.ActiveDepth[2])
            {
                //需要给渐变。
                SoundEngine.PlaySound(ManosabaSounds.Menu_MainChoice);
                ManosabaMenuUpdate.GeneralFadingRatios = 0;
                GalleryHud.IsEnable = true;
            }
        }
        public override void DrawString(SpriteBatch sb, Vector2 spritePosition)
        {
            bool isCN = Language.ActiveCulture.Name.Equals("zh-Hans");
            if (!isCN)
                return;

            string textValue = Mod.GetLocalizationKey("Menu.ButtonOption").ToLangValue();
            //实际绘制
            DynamicSpriteFont dynamicSpriteFont = ManosabaFonts.等线.Value;
            Vector2 scale = new(1);
            Vector2 Size = ChatManager.GetStringSize(dynamicSpriteFont, textValue, scale);
            Vector2 ori = Size / 2;
            //绘制的位置一定程度上需要偏移
            //考虑到这里只有一个横条按钮需要用到这个文本。直接硬编码
            Vector2 textPos = spritePosition + Vector2.UnitY * 30f + Vector2.UnitX * -6f;
            ChatManager.DrawColorCodedString(sb, dynamicSpriteFont, textValue, textPos, Color.White * Opacity, 0, ori, scale);
        }


    }
    public class Options : ManosabaButtonClass
    {
        public override bool ShouldDrawText => false;
        public override Texture2D ChosenTexture => ManosabaMenuAssets.Main_OptionChosen.Texture.Value;
        public override Texture2D UnChosenTexture => ManosabaMenuAssets.Main_OptionUnChosen.Texture.Value;
        public override Vector2 Center => new Vector2(Main.screenWidth / 2f - 150f, Main.screenHeight - 125f);
        public override int TargetMenuID => MenuID.Settings;
        public override float ButtonScale => 0.65f;
        public override Rectangle Hitbox => base.Hitbox;
        public override void OnMouseLeftRelease()
        {
            //播放BloomPV的时候做掉这里避免眼疾手快时意外退出
            if (PVs.BloomVideo.PlayBloom)
                return;

            SoundEngine.PlaySound(ManosabaSounds.Menu_MainChoice);
            ManosabaMenuDraw.DrawTextValue = Mod.GetLocalizationKey("Menu.Options").ToLangValue();
            ManosabaMenuUpdate.GeneralFadingRatios = 0;
            ManosabaMenuMethods.ChangeMenu(TargetMenuID);
        }
        public override void DrawString(SpriteBatch sb, Vector2 spritePosition)
        {
            bool isCN = Language.ActiveCulture.Name.Equals("zh-Hans");
            if (!isCN)
                return;

            string textValue = Mod.GetLocalizationKey("Menu.ButtonOption").ToLangValue();
            //实际绘制
            DynamicSpriteFont dynamicSpriteFont = ManosabaFonts.等线.Value;
            Vector2 scale = new(1);
            Vector2 Size = ChatManager.GetStringSize(dynamicSpriteFont, textValue, scale);
            Vector2 ori = Size / 2;
            //绘制的位置一定程度上需要偏移
            //考虑到这里只有一个横条按钮需要用到这个文本。直接硬编码
            DrawText(new Vector2(3.2f, 3.2f), Color.Black);
            for (int i = 0; i < 8; i++)
                DrawText(ToRadians(60 * i).ToRotationVector2() * 1.5f, Color.Black);

            DrawText(Vector2.Zero, IsHover ? Color.HotPink : Color.White);
            void DrawText(Vector2 posMove, Color color)
            {
                Vector2 textPos = spritePosition - Vector2.UnitY * 55f;
                ChatManager.DrawColorCodedString(sb, dynamicSpriteFont, textValue, textPos + posMove, color * Opacity, 0, ori, scale);
            }

        }


    }
    public class Exit : ManosabaButtonClass
    {
        public override bool ShouldDrawText => false;
        public override Texture2D ChosenTexture => ManosabaMenuAssets.Main_ExitChosen.Texture.Value;
        public override Texture2D UnChosenTexture => ManosabaMenuAssets.Main_ExitUnChosen.Texture.Value;
        public override Vector2 Center => new Vector2(Main.screenWidth / 2f - 30f, Main.screenHeight - 75f);
        public override float ButtonScale => 0.65f;
        public override Rectangle Hitbox => base.Hitbox;
        public override void OnMouseLeftRelease()
        {
            //播放BloomPV的时候做掉这里避免眼疾手快时意外退出
            if (PVs.BloomVideo.PlayBloom)
                return;
            Main.instance.Exit();
        }
        public override void DrawString(SpriteBatch sb, Vector2 spritePosition)
        {
            bool isCN = Language.ActiveCulture.Name.Equals("zh-Hans");
            if (!isCN)
                return;
            string textValue = Mod.GetLocalizationKey("Menu.ButtonOption").ToLangValue();
            //实际绘制
            DynamicSpriteFont dynamicSpriteFont = ManosabaFonts.等线.Value;
            Vector2 scale = new(1f);
            Vector2 Size = ChatManager.GetStringSize(dynamicSpriteFont, textValue, scale);
            Vector2 ori = Size / 2;
            //绘制的位置一定程度上需要偏移
            //考虑到这里只有一个横条按钮需要用到这个文本。直接硬编码
            DrawText(new Vector2(1.2f, 1.2f), Color.Black);
            for (int i = 0; i < 8; i++)
                DrawText(ToRadians(60 * i).ToRotationVector2() * 2f, Color.Black);
            DrawText(Vector2.Zero, Color.White);
            void DrawText(Vector2 posMove, Color color)
            {
                Vector2 textPos = spritePosition + Vector2.UnitY * 10f + Vector2.UnitX * -6f;
                ChatManager.DrawColorCodedString(sb, dynamicSpriteFont, textValue, textPos + posMove, color * Opacity, 0, ori, scale);
            }
        }

    }
    /// <summary>
    /// 对tmod内部主菜单相关私有成员的反射访问封装
    /// <br>随着tmod版本更新可能会发生变动，这里一定得时刻查看情况</br>
    /// <br>记得编译的时候缓存为委托避免大量开销</br>
    /// </summary>
    public static class MenuReflect
    {
        #region 一堆构造基础
        public static readonly Type MenuLoaderType;
        public static readonly Type ModMenuType;

        public static readonly Func<object> CurrentMenu;
        public static readonly Func<IList> Menus;
        public static readonly Func<string[]> KnownMenus;

        public static readonly Func<object, bool> GetIsNew;
        public static readonly Action<object, bool> SetIsNew;
        public static readonly Func<object, bool> GetIsAvailable;
        public static readonly Func<object, string> GetFullName;
        public static readonly Func<object, string> GetDisplayName;

        public static readonly Func<bool> NotifyNewThemes;
        public static readonly Action<int> OffsetModMenu;
        #endregion

        //准备一个反射封装器
        static MenuReflect()
        {
            Assembly asm = typeof(ModLoader).Assembly;

            MenuLoaderType = asm.GetType("Terraria.ModLoader.MenuLoader");
            ModMenuType = asm.GetType("Terraria.ModLoader.ModMenu");

            if (MenuLoaderType == null || ModMenuType == null)
                throw new TypeLoadException("找不到 MenuLoader / ModMenu 类型，请检查 tModLoader 版本。");

            CurrentMenu = MakeStaticGetter<object>(MenuLoaderType, "CurrentMenu");
            Menus = MakeStaticGetter<IList>(MenuLoaderType, "menus");
            KnownMenus = MakeStaticGetter<string[]>(MenuLoaderType, "KnownMenus");

            GetIsNew = MakeInstanceGetter<bool>(ModMenuType, "IsNew");
            SetIsNew = MakeInstanceSetter<bool>(ModMenuType, "IsNew");
            GetIsAvailable = MakeInstanceGetter<bool>(ModMenuType, "IsAvailable");
            GetFullName = MakeInstanceGetter<string>(ModMenuType, "FullName");
            GetDisplayName = MakeInstanceGetter<string>(ModMenuType, "DisplayName");

            NotifyNewThemes = MakeStaticGetter<bool>(typeof(ModLoader), "notifyNewMainMenuThemes");
            OffsetModMenu = MakeStaticAction<int>(MenuLoaderType, "OffsetModMenu");
        }

        /// <summary>
        /// 通用访问器生成
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private static MemberInfo FindMember(Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic
                                     | BindingFlags.Static | BindingFlags.Instance
                                     | BindingFlags.FlattenHierarchy;
            return (MemberInfo)type.GetProperty(name, flags) ?? type.GetField(name, flags);
        }

        private static Func<T> MakeStaticGetter<T>(Type type, string name)
        {
            MemberInfo member = FindMember(type, name)
                ?? throw new MissingMemberException(type.FullName, name);

            Expression access = member is PropertyInfo p
                ? Expression.Property(null, p)
                : Expression.Field(null, (FieldInfo)member);

            return Expression.Lambda<Func<T>>(Expression.Convert(access, typeof(T))).Compile();
        }

        private static Func<object, T> MakeInstanceGetter<T>(Type type, string name)
        {
            MemberInfo member = FindMember(type, name)
                ?? throw new MissingMemberException(type.FullName, name);

            ParameterExpression obj = Expression.Parameter(typeof(object), "obj");
            Expression typed = Expression.Convert(obj, type);
            Expression access = member is PropertyInfo p
                ? Expression.Property(typed, p)
                : Expression.Field(typed, (FieldInfo)member);

            return Expression.Lambda<Func<object, T>>(
                Expression.Convert(access, typeof(T)), obj).Compile();
        }

        private static Action<object, T> MakeInstanceSetter<T>(Type type, string name)
        {
            MemberInfo member = FindMember(type, name)
                ?? throw new MissingMemberException(type.FullName, name);

            ParameterExpression obj = Expression.Parameter(typeof(object), "obj");
            ParameterExpression val = Expression.Parameter(typeof(T), "val");
            Expression typed = Expression.Convert(obj, type);
            Expression access = member is PropertyInfo p
                ? Expression.Property(typed, p)
                : Expression.Field(typed, (FieldInfo)member);

            return Expression.Lambda<Action<object, T>>(
                Expression.Assign(access, val), obj, val).Compile();
        }
        /// <summary>
        /// 生成一个调用静态方法的委托，忽略原方法返回值。
        /// </summary>
        private static Action<TArg> MakeStaticAction<TArg>(Type type, string methodName)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic
                                     | BindingFlags.Static | BindingFlags.FlattenHierarchy;

            MethodInfo method = type.GetMethod(methodName, flags, null, new[] { typeof(TArg) }, null)
                ?? throw new MissingMethodException(type.FullName, methodName);

            ParameterExpression arg = Expression.Parameter(typeof(TArg), "arg");
            Expression call = Expression.Call(method, arg);

            //如果方法返回非void，用Block把结果丢弃
            if (method.ReturnType != typeof(void))
                call = Expression.Block(call, Expression.Empty());

            return Expression.Lambda<Action<TArg>>(call, arg).Compile();
        }
    }
    /// <summary>
    /// 因为这个模组的菜单页面把tModLoader自己的菜单管理完全干掉了，而tModLoader不知道为什么
    /// <br>偏偏把切换模组菜单的 <c>MenuLoader.OffsetModMenu</c> 标成了非公开不给用</br>
    /// <br>本来还能靠Krafs.Publicizer把它全部扒出来直接用，但不知道为什么tmod这里不给编译通过了</br>
    /// <br>所以只能被迫全程走反射，并且提前在静态构造里把方法编译成委托，免得每帧都得重新Invoke</br>
    /// </summary>
    public class SwitchMenu : ManosabaHud
    {
        public string TextValue;
        public override void PostUpdate()
        {
            /*
            这一段为使用krafs的情况下的原本的代码，暂时保留了
            ModMenu currentMenu = MenuLoader.CurrentMenu;
            int newMenus;
            lock (MenuLoader.menus)
            {
                string[] knownMenus = MenuLoader.KnownMenus;
                foreach (ModMenu menu in MenuLoader.menus)
                {
                    menu.IsNew = menu.IsAvailable && !knownMenus.Contains(menu.FullName);
                }
                newMenus = MenuLoader.menus.Count((ModMenu m) => m.IsNew);
            }
            string displayName = MenuReflect.GetDisplayName(currentMenu);
            Position = new Vector2(Main.screenWidth / 2, Main.screenHeight - 20);
            DynamicSpriteFont font = FontAssets.MouseText.Value;
            TextValue = $"{Language.GetTextValue("tModLoader.ModMenuSwap")}: {currentMenu.DisplayName}{(newMenus == 0 ? "" : ModLoader.notifyNewMainMenuThemes ? $" ({newMenus} New)" : "")}";
            Vector2 size = ChatManager.GetStringSize(font, ChatManager.ParseMessage(TextValue, DrawColor).ToArray(), Vector2.One);
            Rectangle = Utils.CenteredRectangle(Position, size);
            */
            object currentMenu = MenuReflect.CurrentMenu();
            IList menus = MenuReflect.Menus();
            string[] knownMenus = MenuReflect.KnownMenus();

            int newMenus = 0;
            lock (menus)
            {
                foreach (object menu in menus)
                {
                    bool isNew = MenuReflect.GetIsAvailable(menu)
                              && !knownMenus.Contains(MenuReflect.GetFullName(menu));
                    MenuReflect.SetIsNew(menu, isNew);
                    if (isNew) newMenus++;
                }
            }
            string displayName = MenuReflect.GetDisplayName(currentMenu);
            string newSuffix = newMenus > 0 && MenuReflect.NotifyNewThemes() ? $" ({newMenus} New)" : "";
            DynamicSpriteFont font = FontAssets.MouseText.Value;
            Position = new Vector2(Main.screenWidth * 0.5f, Main.screenHeight - 20f);
            TextValue = $"{Language.GetTextValue("tModLoader.ModMenuSwap")}: {displayName}{newSuffix}";
            Vector2 size = ChatManager.GetStringSize(font, ChatManager.ParseMessage(TextValue, DrawColor).ToArray(), Vector2.One);
            Rectangle = Utils.CenteredRectangle(Position, size * .65f);
        }
        public override void StartHover()
        {
        }
        public override void MouseHover(bool isHover)
        {
            if (isHover)
            {
                if (Main.mouseLeft || Main.mouseRight)
                    Scale2 = Lerp(Scale2, 0.95f, 0.2f);
                else
                    Scale2 = Lerp(Scale2, 1.05f, 0.2f);
            }
            else
            {
                Scale2 = Lerp(Scale2, 1f, 0.2f);
            }
        }
        public override void OnMouseLeftRelease()
        {
            if (ManosabaMenu.CanSwitchToOtherMenu)
            {
                MenuReflect.OffsetModMenu(1);
            }
        }
        public override void OnMouseRightRelease()
        {
            if (ManosabaMenu.CanSwitchToOtherMenu)
            {
                MenuReflect.OffsetModMenu(-1);
            }
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            //这个Ratios是从0到1的，因此这里也是逆向的
            float ratios = (1 - ManosabaMenuUpdate.ButtonsHoverOut);
            float logoRatios = Logo.LogoScaleRatios;
            DynamicSpriteFont font = FontAssets.MouseText.Value;
            Vector2 size = ChatManager.GetStringSize(font, TextValue, Vector2.One);
            ChatManager.DrawColorCodedString(spriteBatch, font, TextValue, Position, Color.Silver * ratios, 0, size / 2, Vector2.One * Scale2);

            //在这里画模组的版本字号。

            Vector2 scale = new(1);
            string TextValue2 = "Ver. 1.3.5.1";
            font = ManosabaFonts.BookAntiqua.Value;
            Vector2 size2 = ChatManager.GetStringSize(font, TextValue, Vector2.One * scale);
            Vector2 ori = size2 / 2;
            Vector2 pos = new Vector2(Main.screenWidth, Main.screenHeight - 40f) + Vector2.UnitX * 50f;
            ChatManager.DrawColorCodedString(Main.spriteBatch, font, TextValue2, pos, Color.White * ratios * logoRatios, 0, ori, Vector2.One * scale);

        }
    }
}

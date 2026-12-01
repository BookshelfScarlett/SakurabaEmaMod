using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Assets.Register
{
    public class ManosabaShaderAssets : ModSystem
    {
        private const string ShaderPath = "SakurabaEmaMod/Assets/Effect/";
        internal const string ShaderPrefix = "SakurabaEmaMod";
        public static Effect AlphaFade;
        public static Effect AlphaFadeNoiseColor;
        public override void Load()
        {
            if (Main.dedServ)
                return;

            static Effect LoadShader(string path)
            {
                return Request<Effect>($"{ShaderPath}{path}", AssetRequestMode.ImmediateLoad).Value;
            }
            AlphaFade = LoadShader(nameof(AlphaFade));
            AlphaFadeNoiseColor = LoadShader("AlphaFade_Noise_OColor");

            RegisterMiscShader(AlphaFade, ToPassName(nameof(AlphaFade)), nameof(AlphaFade));
            RegisterMiscShader(AlphaFadeNoiseColor, ToPassName("AlphaFade_Noise_OColor"), "AlphaFade_Noise_OColor");

            base.Load();
        }
        public override void Unload()
        {
            base.Unload();
        }
        public static string ToPassName(string oriShadername) => ShaderPrefix + oriShadername + "Pass";
        public static void RegisterMiscShader(Effect shader, string passName, string registrationName)
        {
            Ref<Effect> shaderPointer = new(shader);
            MiscShaderData passParamRegistration = new(shaderPointer, passName);
            GameShaders.Misc[$"{ShaderPrefix}:{registrationName}"] = passParamRegistration;
        }
    }
}

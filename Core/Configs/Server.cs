using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace SakurabaEmaMod.Core.Configs
{
    internal class ManosabaServerConfig : ModConfig
    {
        public static ManosabaServerConfig Instance;
        public override void OnLoaded()
        {
            Instance = this;
        }
        public override ConfigScope Mode => ConfigScope.ServerSide;
        [BackgroundColor(192, 54, 64, 192)]
        [ReloadRequired]
        [DefaultValue(false)]
        public bool MinimalLoading { get; set; }

    }
}

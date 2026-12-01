using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Globals.SideTextPanel
{
    public struct SideTextPanelData(TooltipLine line, float scale = 1f, int buffIcon = -1, Texture2D tex = null, bool forceResetSidePnaleSize = false)
    {
        public TooltipLine Line = line;
        public float Size = scale;
        public int buffIcon = buffIcon;
        public Texture2D UseTex = tex;
        public bool ForceResetSidePanelSize = forceResetSidePnaleSize;
    }
}

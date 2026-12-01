using Terraria;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Globals.Instances
{
    public class ManosabaGlobalItems : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public override void PostDrawTooltipLine(Item item, DrawableTooltipLine line)
        {
            base.PostDrawTooltipLine(item, line);
        }
    }
}

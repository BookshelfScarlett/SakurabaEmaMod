using SakurabaEmaMod.Globals.Enums;
using SakurabaEmaMod.Rarity.RarityShiny;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace SakurabaEmaMod.Rarity.RarityDrawHandler
{
    public static partial class RarityDrawHelper
    {
        public static List<RaritySparkle> RaritySpaklesList = new(1000);
        public static void OverrideOtherTooltip(DrawableTooltipLine line, Charactor c)
        {
            switch (c)
            {
                case Charactor.SakurabaEma:
                    EmaFancyText.DrawFlavorName(line);
                    break;
                case Charactor.NikaidouHiro:
                    HiroFancyText.DrawFlavorName(line);

                    break;
                case Charactor.NatsumeAnan:
                    AnanFancyText.DrawFlavorName(line);

                    break;
                case Charactor.JougasakiNoah:
                    NoahFancyText.DrawFlavorName(line);

                    break;
                case Charactor.TachibanaSherry:
                    SherryFancyText.DrawFlavorName(line);
                    break;
                case Charactor.ToonoHanna:

                    break;
                case Charactor.KurobeNanoka:
                    NanokaFancyText.DrawFlavorName(line);

                    break;
                case Charactor.HikamiMeruru:
                    MeruruFancyText.DrawFlavorName(line);
                    break;
                case Charactor.None:
                    break;
            }
        }

        public static void OverrideItemName(DrawableTooltipLine line, Charactor c)
        {
            switch (c)
            {
                case Charactor.SakurabaEma:
                    EmaFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.NikaidouHiro:
                    HiroFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.NatsumeAnan:
                    AnanFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.JougasakiNoah:
                    NoahFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.TachibanaSherry:
                    SherryFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.ToonoHanna:
                    break;
                case Charactor.KurobeNanoka:
                    NanokaFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.HikamiMeruru:
                    MeruruFancyText.UpdateItemNameParticle(line, ref RaritySpaklesList);
                    break;
                case Charactor.None:
                    break;
            }
            if (RaritySpaklesList.Count > 0)
            {
                UpdateTooltipParticles(line, ref RaritySpaklesList);
            }

            switch (c)
            {
                case Charactor.SakurabaEma:
                    EmaFancyText.DrawItemName(line);
                    break;
                case Charactor.NikaidouHiro:
                    HiroFancyText.DrawItemName(line);

                    break;
                case Charactor.NatsumeAnan:
                    AnanFancyText.DrawItemName(line);

                    break;
                case Charactor.JougasakiNoah:
                    NoahFancyText.DrawItemName(line);

                    break;
                case Charactor.TachibanaSherry:
                    SherryFancyText.DrawItemName(line);
                    break;
                case Charactor.ToonoHanna:

                    break;
                case Charactor.KurobeNanoka:
                    NanokaFancyText.DrawItemName(line);

                    break;
                case Charactor.HikamiMeruru:
                    MeruruFancyText.DrawItemName(line);
                    break;
                case Charactor.None:
                    break;
            }
        }
    }
}

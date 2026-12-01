using System.Collections.Generic;

namespace SakurabaEmaMod.Globals.Enums
{
    public enum Charactor
    {
        SakurabaEma,
        NikaidouHiro,
        NatsumeAnan,
        JougasakiNoah,
        TachibanaSherry,
        ToonoHanna,
        KurobeNanoka,
        HikamiMeruru,
        None
    }
    public static class CharactorManager
    {
        public static Dictionary<Charactor, short> CharactorPairs = new()
        {
            { Charactor.SakurabaEma, ManosabaGirlID.SakurabaEma },
            { Charactor.NikaidouHiro, ManosabaGirlID.NikaidouHiro },
            { Charactor.NatsumeAnan, ManosabaGirlID.NatsumeAnan },
            { Charactor.JougasakiNoah, ManosabaGirlID.JougasakiNoah },
            { Charactor.TachibanaSherry, ManosabaGirlID.TachibanaSherry },
            { Charactor.KurobeNanoka, ManosabaGirlID.KurobeNanoka }
        };
        public static Dictionary<Charactor, string> CharactorName = new()
        {
            { Charactor.SakurabaEma, nameof(Charactor.SakurabaEma) },
            { Charactor.NikaidouHiro, nameof(Charactor.NikaidouHiro) },
            { Charactor.NatsumeAnan, nameof(Charactor.NatsumeAnan) },
            { Charactor.JougasakiNoah, nameof(Charactor.JougasakiNoah) },
            { Charactor.TachibanaSherry, nameof(Charactor.TachibanaSherry) },
            { Charactor.KurobeNanoka, nameof(Charactor.KurobeNanoka) }
        };

        public static short ConvertToShortID(this Charactor charactor)
        {
            if (CharactorPairs.TryGetValue(charactor, out short v))
                return v;
            return ManosabaGirlID.SakurabaEma;
        }
        public static string ConvertToName(this Charactor charactor)
        {
            if (CharactorName.TryGetValue(charactor, out string v))
                return v;
            return nameof(Charactor.SakurabaEma);
        }

    }
    public static class ManosabaGirlID
    {
        public const short None = -1;
        public const short SakurabaEma = 0;
        public const short NikaidouHiro = 1;
        public const short NatsumeAnan = 2;
        public const short JougasakiNoah = 3;
        public const short TachibanaSherry = 4;
        public const short ToonoHanna = 5;
        public const short KurobeNanoka = 6;
        public const short HikamiMeruru = 7;

    }
}

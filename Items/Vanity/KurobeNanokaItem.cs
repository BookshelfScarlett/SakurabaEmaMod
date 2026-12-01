namespace SakurabaEmaMod.Items.Vanity
{
    //public class KurobeNanokaItem : CharactorVanity
    //{
    //    public override short SetCharactor => ManosabaGirlID.KurobeNanoka;
    //    public override int SetRarity => RarityType<KurobeNanokaRarity>();
    //    public override TextboxVanity VanityData => new TextboxVanity()
    //    {
    //        BackgroundEdgeColor = Color.White * .95f,
    //        BackgroundColor = Color.Black * .35f,
    //        TextColor = Color.White,
    //        TextEdgeColor = Color.Black,
    //        TitleEdgeColor = Color.White,
    //        TitleColor = Color.Black,
    //    };
    //    public override void ExLoad()
    //    {
    //    }
    //    public override void ExModifyTooltip(List<TooltipLine> tooltips)
    //    {
    //    }
    //    public override bool ExPreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
    //    {

    //        return true;
    //    }
    //    public override void AddRecipes()
    //    {
    //        CreateRecipe().
    //            AddRecipeGroup(RecipeGroupID.Wood, 15).
    //            AddIngredient(ItemID.FallenStar, 1).
    //            AddIngredient(ItemID.WaterBucket).
    //            DisableDecraft().
    //            AddTile(TileID.DyeVat).
    //            Register();
    //    }
    //}
    //public class NanokaPlayer: ModPlayer
    //{
    //    public bool Equipped = false;
    //    public override void ResetEffects()
    //    {
    //        Equipped = false;
    //    }
    //    public override void SaveData(TagCompound tag)
    //    {
    //        tag.Add(nameof(Equipped), Equipped);
    //    }
    //    public override void LoadData(TagCompound tag)
    //    {
    //        Equipped = tag.GetBool(nameof(Equipped));
    //    }
    //    public override void FrameEffects()
    //    {
    //        bool equip = false;
    //        if (Main.gameMenu)
    //        {
    //            GetArmorSlotItem(ref equip);
    //        }
    //        if (equip)
    //        {
    //            string name = nameof(KurobeNanokaItem);
    //            Player.legs = EquipLoader.GetEquipSlot(Mod, name, EquipType.Legs);
    //            Player.body = EquipLoader.GetEquipSlot(Mod, name, EquipType.Body);
    //            Player.head = EquipLoader.GetEquipSlot(Mod, name, EquipType.Head);

    //        }
    //    }
    //    public void GetArmorSlotItem(ref bool equip)
    //    {
    //        foreach (Item item in Player.armor)
    //        {
    //            if (item.type == ItemType<KurobeNanokaItem>())
    //            {
    //                equip = true;
    //                break;
    //            }
    //        }
    //    }
    //}
}

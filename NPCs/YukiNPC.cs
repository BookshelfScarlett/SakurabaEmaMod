using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SakurabaEmaMod.NPCs
{
    [AutoloadHead]
    public class YukiNPC : ModNPC
    {
        public const string ShopName = "Shop";
        public override LocalizedText DeathMessage => this.GetLocalization("DeathMessage");
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 23;
            NPCID.Sets.ExtraFramesCount[Type] = 9; // Generally for Town NPCs, but this is how the NPC does extra things such as sitting in a chair and talking to other NPCs. This is the remaining frames after the walking frames.
            NPCID.Sets.AttackFrameCount[Type] = 3; // The amount of frames in the attacking animation.
            NPCID.Sets.DangerDetectRange[Type] = 700; // The amount of pixels away from the center of the NPC that it tries to attack enemies.
            NPCID.Sets.AttackType[Type] = 2; // The type of attack the Town NPC performs. 0 = throwing, 1 = shooting, 2 = magic, 3 = melee
            NPCID.Sets.AttackTime[Type] = 90; // The amount of time it takes for the NPC's attack animation to be over once it starts.
            NPCID.Sets.AttackAverageChance[Type] = 2; // The denominator for the chance for a Town NPC to attack. Lower numbers make the Town NPC appear more aggressive.
            NPCID.Sets.HatOffsetY[Type] = 4; // For when a party is active, the party hat spawns at a Y offset.
        }
        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly= true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 20250718;
            NPC.defense = 20250718;
            NPC.lifeMax = 20250718;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0;
            AnimationType = NPCID.Clothier;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return true;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            base.HitEffect(hit);
        }
        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
        }
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return base.CanTownNPCSpawn(numTownNPCs);
        }
        public override List<string> SetNPCNameList()
        {
            return base.SetNPCNameList();
        }
        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
        }
        public override string GetChat()
        {
            return base.GetChat();
        }
        public override void SetChatButtons(ref string button, ref string button2)
        {
            base.SetChatButtons(ref button, ref button2);
        }
        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            base.OnChatButtonClicked(firstButton, ref shopName);
        }
        public override void AddShops()
        {
            base.AddShops();
        }
        public override void ModifyActiveShop(string shopName, Item[] items)
        {
            base.ModifyActiveShop(shopName, items);
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npcLoot);
        }
    }
}

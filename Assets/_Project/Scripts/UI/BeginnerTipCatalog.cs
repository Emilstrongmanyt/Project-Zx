using ProjectZx.Core;

namespace ProjectZx.UI
{
    /// <summary>Camp beginner tips — short rotating hints gated by progression.</summary>
    public static class BeginnerTipCatalog
    {
        public readonly struct Tip
        {
            public readonly string Id;
            public readonly string Text;

            public Tip(string id, string text)
            {
                Id = id;
                Text = text;
            }
        }

        static readonly Tip[] All =
        {
            new("shop", "Hint: Mira, left of the fire, arms the camp. Talk to her for permanent upgrades."),
            new("map_knight", "Hint: The dead are still coming. Talk to Captain Bren, right of the fire, and take Emberwilds."),
            new("quest_wizard", "Hint: Thalor holds the ward. His stolen pendant is why the breach stays open — talk to him."),
            new("whirlwind", "Hint: Whirlwind is a very powerful upgrade — consider purchasing it first!"),
            new("joystick", "Hint: You can move the joystick in Settings."),
            new("water", "Hint: Heroes may get stuck in water — open Menu and use Unstuck once per run."),
            new("achievements", "Hint: Earning achievements rewards Gold and extra XP (+5% each)."),
            new("inside_unlock", "Hint: Clear Emberwilds R20, then enter the north door for Warded Halls."),
            new("bank_gold", "Hint: Run gold banks when you die, retreat, or take a stage portal home."),
            new("retreat", "Hint: Open Menu anytime to retreat, bank gold, or set 1x / 2x speed."),
            new("equipment", "Hint: Find gear in runs, then equip rings / necklaces / capes at the treasure chest."),
            new("weapon_path", "Hint: Each class upgrades its own weapon. Build Loadout shows the next material."),
            new("pendant_r10", "Hint: Thalor's pendant drops from the Emberwilds R10 boss — turn it in, then clear R20."),
            new("corvin", "Hint: After Warded Halls R10, free the dark crow — then turn in with Corvin at camp."),
            new("aldric", "Hint: Help Sir Aldric leave Ironvault, then recover his greatsword from R40."),
            new("lyra", "Hint: When Silent Ossuary unlocks, Sister Lyra offers Lyra's Vigil — clear the R50 Minotaur."),
            new("bren_watch", "Hint: After The Endless Front unlocks, Captain Bren offers Bren's Watch — survive to round 50."),
            new("corvin_omen", "Hint: After Bren's Watch, talk to Corvin — Corvin's Omen asks you to hold the Front to round 75."),
            new("corvin_shade", "Hint: After Corvin's Omen, accept Corvin's Shade — banish the ash shade on the Front after R40."),
            new("ash_crown", "Hint: After Corvin's Shade, accept Ash Crown Rising — banish the Ash Wraith on the Front after R55 for Altair."),
            new("kael", "Hint: After Thalor's pendant, Scout Kael appears — push Emberwilds to R8 for gold."),
            new("mira_stock", "Hint: After Thalor's pendant, Mira offers Mira's Stock — Emberwilds to R12 (Shop still available from her quest)."),
            new("kael_flank", "Hint: After Kael's Recon, talk to Kael again for Kael's Flank — Emberwilds to R18."),
            new("nessa", "Hint: When Warded Halls unlock, Herbalist Nessa wants you to reach R15 there."),
            new("garrick", "Hint: After Ironvault opens, Smith Garrick asks you to hold R20."),
            new("tove", "Hint: When Silent Ossuary unlocks, Cartographer Tove needs a chart through R25."),
            new("quest_chip", "Hint: Tap the top-right quest chip to open the right NPC — gold means ready to turn in."),
            new("multi_quest", "Hint: Several camp NPCs can offer tasks at once — the chip shows +N more when you have extras."),
            new("bram", "Hint: Bram is on the west side of camp. The Front stays shut until Cinderfen and the Hollow Choir are cleared."),
            new("sable", "Hint: Warden Sable wants Cinderfen through round 25. Fen Pincer is that wave."),
            new("iseult", "Hint: Cantor Iseult wants the Hollow Choir through round 35. Broken Verse is that wave."),
        };

        public static int Count => All.Length;

        public static Tip Get(int index) => All[index % All.Length];

        /// <summary>Camp ticker text. The weapon tip names the selected class's actual next material.</summary>
        public static string GetDisplayText(Tip tip)
        {
            if (tip.Id == "weapon_path")
                return "Hint: " + WeaponCatalog.GetNextStepLine(GameSave.SelectedClass);
            return tip.Text;
        }

        public static bool IsEligible(string id)
        {
            return id switch
            {
                "whirlwind" => !GameSave.WhirlwindUnlocked,
                "quest_wizard" => !GameSave.QuestGrandWizardsPerilCompleted,
                "inside_unlock" => !GameSave.InsideMapUnlocked,
                "pendant_r10" => GameSave.QuestGrandWizardsPerilAccepted
                    && !GameSave.QuestGrandWizardsPerilCompleted,
                "map_knight" => GameSave.HighestRoundReached < 3,
                "shop" => GameSave.HpUpgradeLevel + GameSave.DamageUpgradeLevel < 2,
                "bank_gold" => GameSave.LifetimeDeaths + GameSave.HighestRoundReached < 5,
                "retreat" => GameSave.HighestRoundReached < 8,
                "equipment" => GameSave.HighestRoundReached >= 5,
                "weapon_path" => WeaponCatalog.TryGetNextTier(GameSave.SelectedClass, out _),
                "joystick" => !GameSave.HasOpenedSettings,
                "corvin" => GameSave.InsideMapUnlocked && !GameSave.QuestGreyWizardCompleted,
                "aldric" => GameSave.DungeonMapUnlocked && !GameSave.QuestKnightsBestFriendCompleted,
                "lyra" => GameSave.CryptMapUnlocked && !GameSave.QuestLyraVigilCompleted,
                "bren_watch" => GameSave.UnlimitedMapUnlocked && !GameSave.QuestBrensWatchCompleted,
                "corvin_omen" => GameSave.QuestBrensWatchCompleted
                    && GameSave.QuestGreyWizardCompleted
                    && !GameSave.QuestCorvinsOmenCompleted,
                "corvin_shade" => GameSave.QuestCorvinsOmenCompleted
                    && !GameSave.QuestCorvinsShadeCompleted,
                "ash_crown" => GameSave.QuestCorvinsShadeCompleted
                    && !GameSave.QuestAshCrownCompleted,
                "kael" => GameSave.QuestGrandWizardsPerilCompleted && !GameSave.QuestKaelsReconCompleted,
                "mira_stock" => GameSave.QuestGrandWizardsPerilCompleted && !GameSave.QuestMirasStockCompleted,
                "kael_flank" => GameSave.QuestKaelsReconCompleted && !GameSave.QuestKaelsFlankCompleted,
                "nessa" => GameSave.InsideMapUnlocked && !GameSave.QuestNessasSalveCompleted,
                "garrick" => GameSave.DungeonMapUnlocked && !GameSave.QuestGarricksAnvilCompleted,
                "tove" => GameSave.CryptMapUnlocked && !GameSave.QuestTovesChartCompleted,
                "bram" => GameSave.HasPrestiged && !GameSave.QuestBramsRoadCompleted,
                "sable" => GameSave.CinderfenMapUnlocked && !GameSave.QuestSablesFenCompleted,
                "iseult" => GameSave.HollowChoirMapUnlocked && !GameSave.QuestIseultsVerseCompleted,
                "quest_chip" => GameSave.QuestGrandWizardsPerilAccepted
                    || GameSave.QuestWardensPathAccepted
                    || GameSave.QuestCorvinsOmenAccepted
                    || GameSave.InsideMapUnlocked,
                "multi_quest" => GameSave.QuestGrandWizardsPerilCompleted,
                _ => true
            };
        }
    }
}

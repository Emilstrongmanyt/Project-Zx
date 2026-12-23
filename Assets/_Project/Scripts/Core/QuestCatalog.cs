using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectZx.Core
{
    public enum QuestId
    {
        GrandWizardsPeril = 1,
        GreyWizardsCrow = 2,
        KnightsBestFriend = 3,
        /// <summary>Thalor follow-up: Emberwilds R20 opens the path to Warded Halls.</summary>
        WardensPath = 4,
        /// <summary>Sister Lyra: silence the Silent Ossuary R50 Minotaur.</summary>
        LyraVigil = 5,
        /// <summary>Captain Bren: hold The Endless Front through round 50.</summary>
        BrensWatch = 6,
        /// <summary>Scout Kael: push Emberwilds to round 15.</summary>
        KaelsRecon = 7,
        /// <summary>Herbalist Nessa: push Warded Halls to round 15.</summary>
        NessasSalve = 8,
        /// <summary>Smith Garrick: push Ironvault to round 20.</summary>
        GarricksAnvil = 9,
        /// <summary>Cartographer Tove: push Silent Ossuary to round 25.</summary>
        TovesChart = 10,
        /// <summary>Ashen Seer Corvin: hold The Endless Front through round 75 — the dead stir.</summary>
        CorvinsOmen = 11,
        /// <summary>Ashen Seer Corvin: banish the ash shade on The Endless Front after R40.</summary>
        CorvinsShade = 12,
        /// <summary>Ashen Seer Corvin: banish the Ash Wraith on The Endless Front after R55 — Altair reward.</summary>
        AshCrownRising = 13,
        /// <summary>Outfitter Mira: push Emberwilds to round 25.</summary>
        MirasStock = 14,
        /// <summary>Scout Kael: push Emberwilds to round 30 (after Recon).</summary>
        KaelsFlank = 15,
        /// <summary>Archmage Thalor: turn in 300,000 gold to unlock Elementalist.</summary>
        EmberTithe = 16,
        /// <summary>Mira: own six equipment pieces.</summary>
        MirasWardrobe = 17,
        /// <summary>Nessa: hold Warded Halls through round 30.</summary>
        NessasLongBrew = 18,
        /// <summary>Garrick: push Ironvault to round 35.</summary>
        GarricksEdge = 19,
        /// <summary>Tove: push Silent Ossuary to round 40.</summary>
        TovesDepths = 20,
        /// <summary>Bren: hold The Endless Front through round 100.</summary>
        BrensLongWatch = 21,
        /// <summary>Vesper: turn in 450,000 gold to unlock Necromancer.</summary>
        VespersPrice = 22
    }

    public enum QuestProgress
    {
        Locked = 0,
        Available = 1,
        Active = 2,
        ReadyToTurnIn = 3,
        Completed = 4
    }

    public readonly struct QuestDefinition
    {
        public QuestId Id { get; }
        public string Title { get; }
        public string OfferText { get; }
        public string ActiveText { get; }
        public string TurnInText { get; }
        public string CompletedText { get; }
        public string ActiveStatusHint { get; }
        public int GoldReward { get; }
        public Func<bool> IsUnlocked { get; }

        public QuestDefinition(
            QuestId id,
            string title,
            string offerText,
            string activeText,
            string turnInText,
            string completedText,
            string activeStatusHint,
            int goldReward,
            Func<bool> isUnlocked)
        {
            Id = id;
            Title = title;
            OfferText = offerText;
            ActiveText = activeText;
            TurnInText = turnInText;
            CompletedText = completedText;
            ActiveStatusHint = activeStatusHint;
            GoldReward = goldReward;
            IsUnlocked = isUnlocked ?? (() => false);
        }
    }

    /// <summary>
    /// Camp quest definitions and progression helpers.
    /// New quests register here; visibility is gated by <see cref="QuestDefinition.IsUnlocked"/>.
    /// </summary>
    public static class QuestCatalog
    {
        public const string TwinLightningPendantName = "Twin Lightning Pendant";
        public const string KnightsGreatswordName = "Knight's Greatsword";

        public static readonly QuestDefinition GrandWizardsPeril = new(
            QuestId.GrandWizardsPeril,
            "Thalor's Pendant",
            "Adventurer — I am Archmage Thalor. After the Second War, this campfire is the last free light. A golem tore from the Emberwilds and stole my Twin Lightning Pendant — without it my circle is muted. Hunt the Emberwilds round 10 boss and bring the pendant home!",
            "The Emberwilds R10 boss still clutches my Twin Lightning Pendant. Strike it down and return to me at the campfire.",
            "The pendant sings again! My thanks — and this gold. But the wound in the wilds still yawns… speak with me when you are ready.",
            "Thalor keeps the circle warm. Speak with me for The Warded Path — Emberwilds R20 opens the halls, and Corvin's fate beyond.",
            "In progress  ·  Retrieve Thalor's pendant from Emberwilds R10",
            800,
            () => true);

        public static readonly QuestDefinition WardensPath = new(
            QuestId.WardensPath,
            "The Warded Path",
            "With the pendant restored, we can press the Emberwilds wound. Defeat the round 20 boss — seal that breach and a door will open into the Warded Halls, my old inner sanctum, now overrun. Gold and a rumor await your return.",
            "Clear Emberwilds R20. At the north door, enter — that opens Warded Halls. Return to Thalor after.",
            "The path is open! Take this gold. Corvin — an Ashen Seer — flew into those halls as a crow and never returned. Speak with me again when you are ready to hunt for him.",
            "The Warded Halls stand open. Free Corvin's crow when you can, press Ironvault when the halls yield, and remember: the Front's omen waits after Bren.",
            "In progress  ·  Emberwilds R20 → enter the north door",
            450,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition GreyWizardsCrow = new(
            QuestId.GreyWizardsCrow,
            "Corvin's Crow",
            "Ashen Seer Corvin flew as a crow to spy on the foe in the Warded Halls — and never returned. Enter Warded Halls Survival; after round 10 a dark crow appears nearby — free him, then meet him back at this campfire (not Thalor).",
            "Warded Halls after R10: look for the sparkling dark crow near you, tap to free him, then turn in with Corvin at camp.",
            "You broke the glamour. I am Corvin — flesh again, and in your debt. Take this gold. Hold the Front with Bren — when that watch is done, the dead will stir, and I will call.",
            "I watch the treeline. Finish Bren's Watch on the Endless Front — then speak with me for the omen.",
            "In progress  ·  Free the crow in Warded Halls (after R10), then talk to Corvin",
            1000,
            () => GameSave.InsideMapUnlocked);

        public static readonly QuestDefinition KnightsBestFriend = new(
            QuestId.KnightsBestFriend,
            "Aldric's Greatsword",
            "I am Sir Aldric of the broken oath. Ironvault was our holdfast in the Second War — I fled when the vault gates failed, and left my greatsword in the beast's grip. Recover it from the Ironvault round 40 boss. Restore my honor, and I will share Flame Enchant — plus 1000 gold.",
            "Ironvault R40 boss still bears my greatsword. Cut it down, pick up the blade, then bring it to me north of camp.",
            "Steel and honor restored! Take the gold — and Flame Enchant (shop / loadout). Beyond Ironvault, Sister Lyra watches the Ossuary when that path opens.",
            "Aldric stands ready by the fire. Ironvault remembers — the Ossuary waits when you are ready. Fight well.",
            "In progress  ·  Recover Aldric's greatsword from Ironvault R40, then talk to Aldric",
            1000,
            () => GameSave.DungeonKnightReturnedToCamp);

        public static readonly QuestDefinition LyraVigil = new(
            QuestId.LyraVigil,
            "Lyra's Vigil",
            "I am Sister Lyra, keeper of quiet graves. The Silent Ossuary was sealed after the Second War — now something pounds the stone from within. Enter Ossuary Survival and defeat the round 50 Minotaur. Silence that wound — the victory gate beyond unlocks The Endless Front.",
            "Silent Ossuary R50 Minotaur: end its vigil, take the victory gate if it appears, then return to me at camp for your reward.",
            "The ossuary sleeps again. Take this gold. Captain Bren (by the maps) can send you to The Endless Front — the war's last open wound. After his watch, Corvin will read the dead.",
            "Lyra tends the ashes. Bren holds the Front; Corvin's omen waits after you stand R50 for the captain.",
            "In progress  ·  Defeat Silent Ossuary R50 Minotaur (then talk to Lyra)",
            1200,
            () => GameSave.CryptMapUnlocked);

        public static readonly QuestDefinition BrensWatch = new(
            QuestId.BrensWatch,
            "Bren's Watch",
            "Captain Bren reporting. The Endless Front is where the Second War never ended — shifting biomes, no mercy. Hold the line through round 50 and return. Do that, and this campfire stays lit a while longer. Gold for every soul who stands with us.",
            "Endless Front Survival — reach round 50, then report to Bren at camp. (Maps button stays available while we talk.)",
            "Fifty rounds on the Front… and you still stand. Take the gold, soldier. The war is not over — Corvin (Ashen Seer by the treeline) senses the dead stirring. Speak with him when you can.",
            "Bren keeps the maps. The Endless Front never sleeps — and Corvin's omen waits by the treeline if you have held R50 for me already.",
            "In progress  ·  Reach Endless Front round 50, then talk to Bren",
            1500,
            () => GameSave.UnlimitedMapUnlocked);

        public static readonly QuestDefinition KaelsRecon = new(
            QuestId.KaelsRecon,
            "Kael's Recon",
            "Scout Kael. Thalor trusts you now — good. I need eyes past the tree line. Push Emberwilds Survival to round 15 and mark what still moves out there. Coin for a clean report.",
            "Emberwilds Survival — reach round 15, then return to me south-west of the fire.",
            "Solid work. The wilds are worse than the maps admit. Take this gold — keep your blade ready for Bren's Front when that path opens.",
            "Kael keeps watch on the Emberwilds trail. Beyond Lyra and Bren, Corvin reads Front omens when the dead stir.",
            "In progress  ·  Reach Emberwilds round 15, then talk to Kael",
            400,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition NessasSalve = new(
            QuestId.NessasSalve,
            "Nessa's Salve",
            "I am Nessa — I brew what the war left broken. The Warded Halls still bleed spore and ash. Survive to round 15 there so I can finish a camp salve from what the halls shed. Gold when you return — the brew stays with the fire, not your pack.",
            "Warded Halls Survival — reach round 15, then find me north of Mira for gold (the salve is for the camp).",
            "The halls gave you enough. This gold is yours — the salve is already steeping by the fire. If a dark crow still watches after R10, free him for Corvin.",
            "Nessa tends herbs by the north stones. Free Corvin's crow in the halls if you have not — then the Front's omen will find you.",
            "In progress  ·  Reach Warded Halls round 15, then talk to Nessa",
            500,
            () => GameSave.InsideMapUnlocked);

        public static readonly QuestDefinition GarricksAnvil = new(
            QuestId.GarricksAnvil,
            "Garrick's Anvil",
            "Name's Garrick. Ironvault ate half my forge when the gates failed. Hold that dungeon through round 20 and prove the vault still answers to steel. I'll pay in gold — and a nod from the anvil.",
            "Ironvault Survival — reach round 20, then report to me east of Thalor.",
            "Twenty rounds and the vault didn't break you. Take the gold. Aldric still wants his greatsword deeper in — R40.",
            "Garrick hammers near the east rise. Ironvault never cools — Aldric's blade, then the Front beyond.",
            "In progress  ·  Reach Ironvault round 20, then talk to Garrick",
            600,
            () => GameSave.DungeonMapUnlocked);

        public static readonly QuestDefinition TovesChart = new(
            QuestId.TovesChart,
            "Tove's Chart",
            "Cartographer Tove. The Silent Ossuary shifts under every torch. Survive through round 25 and tell me what you saw — paths, dead ends, anything that moves. I redraw the chart here; fair gold for a true report.",
            "Silent Ossuary Survival — reach round 25, then return to Tove (you report; the chart stays at camp).",
            "Your marks match the stone. Take this gold. Lyra's vigil still waits at R50 — silence that, and Bren opens the Front; Corvin's omen follows.",
            "Tove redraws the war's wounds by the east path. Lyra → Bren → Corvin: that is the road past the ossuary.",
            "In progress  ·  Reach Silent Ossuary round 25, then talk to Tove",
            700,
            () => GameSave.CryptMapUnlocked);

        public static readonly QuestDefinition CorvinsOmen = new(
            QuestId.CorvinsOmen,
            "Corvin's Omen",
            "The Front held at fifty — and still the ash tastes wrong. I am Corvin. Deeper on the Endless Front the dead stir: bones that should stay buried, banners that should not move. Hold the line through round 75 and return. I must read what walks that far.",
            "Endless Front Survival — reach round 75, then report to Corvin at camp (Bren still holds the map board).",
            "Seventy-five… and the omen is true. Something older than the Second War woke on that line. Take this gold. A shade tore free of that depth — speak with me when you are ready to hunt it.",
            "Corvin watches the Front's deeper dark. The omen at seventy-five was no dream — a shade still walks. Speak with me to banish it.",
            "In progress  ·  Reach Endless Front round 75, then talk to Corvin",
            2000,
            () => GameSave.QuestBrensWatchCompleted && GameSave.QuestGreyWizardCompleted);

        public static readonly QuestDefinition CorvinsShade = new(
            QuestId.CorvinsShade,
            "Corvin's Shade",
            "The omen left a scar. An ash shade — crow-shaped, wrong-hearted — still paces the Endless Front. Enter Front Survival; after round 40 it will near you. Tap to banish it, then return to me. Gold for closing what we opened.",
            "Endless Front after R40: find the sparkling ash shade near you, tap to banish it, then turn in with Corvin.",
            "The shade is dust. The Front breathes a little cleaner. Take this gold. But the Ash Crown — a Pre-War scar — still answers from deeper ash. Speak with me when you are ready.",
            "Corvin keeps the treeline. The ash shade is gone — the Ash Crown still waits. Speak with me for Ash Crown Rising.",
            "In progress  ·  Banish the ash shade on Endless Front (after R40), then talk to Corvin",
            2500,
            () => GameSave.QuestCorvinsOmenCompleted);

        public static readonly QuestDefinition AshCrownRising = new(
            QuestId.AshCrownRising,
            "Ash Crown Rising",
            "The shade was only a herald. The Ash Crown — a Pre-War wound older than the Second War — still crowns the deeper Front. Enter Endless Front Survival; after round 55 an Ash Wraith will near you. Tap to banish it, then return. Gold, and Altair weapons for every class.",
            "Endless Front after R55: find the sparkling Ash Wraith near you, tap to banish it, then turn in with Corvin.",
            "The Ash Wraith is dust — and the Crown's first answer is yours. Take this gold. Altair weapons unlock for every class (Fateful power, Altair look — no AOE splash). The Pre-War scar sleeps… for now.",
            "Corvin watches the ash. The Crown answered once; Altair is yours. When Pre-War wind rises again, the Ashen Seer will know.",
            "In progress  ·  Banish the Ash Wraith on Endless Front (after R55), then talk to Corvin",
            3000,
            () => GameSave.QuestCorvinsShadeCompleted);

        public static readonly QuestDefinition MirasStock = new(
            QuestId.MirasStock,
            "Mira's Stock",
            "I am Mira — outfitter to whoever still draws breath. Push Emberwilds Survival to round 25 and tell me what the packs are carrying. Coin for a true inventory — my shelves stay better stocked when you do.",
            "Emberwilds Survival — reach round 25, then talk to Mira (shop is still open from her quest panel).",
            "Twenty-five rounds of scrap and steel… good. Take this gold. Come back when you need upgrades — the fire stays lit.",
            "Mira keeps the outfitter stall. Emberwilds still pays for eyes that count the packs.",
            "In progress  ·  Reach Emberwilds round 25, then talk to Mira",
            550,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition KaelsFlank = new(
            QuestId.KaelsFlank,
            "Kael's Flank",
            "Recon was the tree line. Now I need the flank — Emberwilds through round 30. Mark choke points and anything that hunts in packs. Gold when you report.",
            "Emberwilds Survival — reach round 30, then return to Kael south-west of the fire.",
            "Thirty rounds and the flank still answers. Take the gold — Bren's Front will need that map someday.",
            "Kael watches the Emberwilds flank. Report clean; the Front waits beyond.",
            "In progress  ·  Reach Emberwilds round 30, then talk to Kael",
            650,
            () => GameSave.QuestKaelsReconCompleted);

        public static readonly QuestDefinition EmberTithe = new(
            QuestId.EmberTithe,
            "The Ember Tithe",
            "The circle can teach a caster who carries no blade. Bring 300,000 gold to this campfire and I will open the Elementalist — fireball, ice boomerang, and thunder strike, cast together.",
            "Gather 300,000 gold, then return it to me here. The tithe spends that gold and unlocks Elementalist in the loadout.",
            "The tithe is paid. Elementalist is yours — choose it in Build Loadout. You cast all three elements and swing no weapon.",
            "Elementalist walks without a blade. Fire, ice, and thunder answer together.",
            "In progress  ·  Bring 300,000 gold to Thalor",
            0,
            () => true);

        public static readonly QuestDefinition MirasWardrobe = new(
            QuestId.MirasWardrobe,
            "Mira's Wardrobe",
            "The shelves know your name now. Own six pieces of equipment — worn or stored — and I will strengthen the Road Cape by 10% while you wear it, plus coin for the trouble.",
            "Own six equipment pieces, then talk to Mira. The shop stays open from this panel.",
            "Six pieces. While you wear the Road Cape, its bonus is 10% higher, and this gold is yours.",
            "Mira's mark is on the Road Cape. Wear it and the extra health holds. The shop is still open.",
            "In progress  ·  Own 6 equipment pieces, then talk to Mira",
            400,
            () => GameSave.QuestMirasStockCompleted);

        public static readonly QuestDefinition NessasLongBrew = new(
            QuestId.NessasLongBrew,
            "Nessa's Long Brew",
            "The first salve was a sip. I need a longer steep. Hold the Warded Halls through round 30 while this task is yours, then return. I will strengthen the Wanderer Cape by 10% while you wear it, and pay gold.",
            "Warded Halls Survival — reach round 30 while this task is active, then find Nessa.",
            "The halls gave the brew what it needed. While you wear the Wanderer Cape, its bonus is 10% higher, and this gold is yours.",
            "Nessa's long brew is steeping. The Wanderer Cape keeps that extra speed while you wear it.",
            "In progress  ·  Reach Warded Halls round 30, then talk to Nessa",
            700,
            () => GameSave.QuestNessasSalveCompleted);

        public static readonly QuestDefinition GarricksEdge = new(
            QuestId.GarricksEdge,
            "Garrick's Edge",
            "Round twenty proved the vault. I want the edge of it — Ironvault through round 35. Bring that depth back and I will strengthen the Silver Signet by 10% while you wear it.",
            "Ironvault Survival — reach round 35, then report to Garrick.",
            "Thirty-five rounds. While you wear the Silver Signet, its bonus is 10% higher, and the gold is on the bench.",
            "Garrick's edge is marked. The Silver Signet keeps that extra crit while you wear it.",
            "In progress  ·  Reach Ironvault round 35, then talk to Garrick",
            800,
            () => GameSave.QuestGarricksAnvilCompleted);

        public static readonly QuestDefinition TovesDepths = new(
            QuestId.TovesDepths,
            "Tove's Depths",
            "The chart stops too early. Walk the Silent Ossuary through round 40 and tell me what the deep stone does. I will strengthen the Pathfinder Hood by 10% while you wear it, and pay gold for a true depth.",
            "Silent Ossuary Survival — reach round 40, then return to Tove.",
            "The deep marks match. While you wear the Pathfinder Hood, its bonus is 10% higher. Take the gold.",
            "Tove's depths are inked. The Pathfinder Hood keeps that extra speed while you wear it.",
            "In progress  ·  Reach Silent Ossuary round 40, then talk to Tove",
            900,
            () => GameSave.QuestTovesChartCompleted);

        public static readonly QuestDefinition BrensLongWatch = new(
            QuestId.BrensLongWatch,
            "Bren's Long Watch",
            "Fifty rounds held the line. The Front does not end. Hold it through round 100 and report. I will strengthen the Bat Cape by 10% while you wear it, and pay gold enough to make the watch worth standing.",
            "Endless Front Survival — reach round 100, then report to Bren. Maps stay available while we talk.",
            "One hundred rounds, and you still answer. While you wear the Bat Cape, its bonus is 10% higher. Take the gold, soldier.",
            "Bren's long watch is filed. The Bat Cape keeps that extra reach while you wear it.",
            "In progress  ·  Reach Endless Front round 100, then talk to Bren",
            2500,
            () => GameSave.QuestBrensWatchCompleted);

        public static readonly QuestDefinition VespersPrice = new(
            QuestId.VespersPrice,
            "Vesper's Price",
            "The dead will answer a staff, if the price is paid. Bring 450,000 gold to this fire and I will open the Necromancer — shadowbolts from the staff, and a raised corpse for every five you finish.",
            "Gather 450,000 gold, then return it to me here. The price spends that gold and unlocks Necromancer in the loadout.",
            "The price is paid. Necromancer is yours — choose it in Build Loadout. Your shadowbolts fly, and the dead walk for you.",
            "Necromancer is open. The staff is in the loadout whenever you want the dead to listen.",
            "In progress  ·  Bring 450,000 gold to Vesper",
            0,
            () => true);

        static readonly QuestDefinition[] AllQuests =
        {
            GrandWizardsPeril,
            WardensPath,
            GreyWizardsCrow,
            KnightsBestFriend,
            LyraVigil,
            BrensWatch,
            CorvinsOmen,
            CorvinsShade,
            AshCrownRising,
            KaelsRecon,
            KaelsFlank,
            MirasStock,
            NessasSalve,
            GarricksAnvil,
            TovesChart,
            EmberTithe,
            MirasWardrobe,
            NessasLongBrew,
            GarricksEdge,
            TovesDepths,
            BrensLongWatch,
            VespersPrice
        };

        public static IReadOnlyList<QuestDefinition> All => AllQuests;

        public static bool TryGet(QuestId id, out QuestDefinition def)
        {
            for (var i = 0; i < AllQuests.Length; i++)
            {
                if (AllQuests[i].Id != id) continue;
                def = AllQuests[i];
                return true;
            }

            def = default;
            return false;
        }

        public static QuestProgress GetProgress(QuestId id)
        {
            if (!TryGet(id, out var def)) return QuestProgress.Locked;
            if (!def.IsUnlocked()) return QuestProgress.Locked;

            switch (id)
            {
                case QuestId.GrandWizardsPeril:
                    if (GameSave.QuestGrandWizardsPerilCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestGrandWizardsPerilAccepted) return QuestProgress.Available;
                    return GameSave.HasTwinLightningPendant
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.WardensPath:
                    if (GameSave.QuestWardensPathCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestWardensPathAccepted) return QuestProgress.Available;
                    return GameSave.QuestWardensPathBossDefeated || GameSave.InsideMapUnlocked
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.GreyWizardsCrow:
                    if (GameSave.QuestGreyWizardCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestGreyWizardAccepted) return QuestProgress.Available;
                    return GameSave.QuestGreyWizardRescued
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.KnightsBestFriend:
                    if (GameSave.QuestKnightsBestFriendCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestKnightsBestFriendAccepted) return QuestProgress.Available;
                    return GameSave.HasKnightsGreatsword
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.LyraVigil:
                    if (GameSave.QuestLyraVigilCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestLyraVigilAccepted) return QuestProgress.Available;
                    return GameSave.QuestLyraVigilBossDefeated || GameSave.CryptSurvivalCleared
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.BrensWatch:
                    if (GameSave.QuestBrensWatchCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestBrensWatchAccepted) return QuestProgress.Available;
                    return GameSave.QuestBrensWatchMilestone
                        || GameSave.UnlimitedHighestRoundReached >= 50
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.CorvinsOmen:
                    if (GameSave.QuestCorvinsOmenCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestCorvinsOmenAccepted) return QuestProgress.Available;
                    return GameSave.QuestCorvinsOmenMilestone
                        || GameSave.UnlimitedHighestRoundReached >= 75
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.CorvinsShade:
                    if (GameSave.QuestCorvinsShadeCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestCorvinsShadeAccepted) return QuestProgress.Available;
                    return GameSave.QuestCorvinsShadeBanished
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.AshCrownRising:
                    if (GameSave.QuestAshCrownCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestAshCrownAccepted) return QuestProgress.Available;
                    return GameSave.QuestAshCrownBanished
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.KaelsRecon:
                    if (GameSave.QuestKaelsReconCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestKaelsReconAccepted) return QuestProgress.Available;
                    return GameSave.QuestKaelsReconMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.KaelsFlank:
                    if (GameSave.QuestKaelsFlankCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestKaelsFlankAccepted) return QuestProgress.Available;
                    return GameSave.QuestKaelsFlankMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.MirasStock:
                    if (GameSave.QuestMirasStockCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestMirasStockAccepted) return QuestProgress.Available;
                    return GameSave.QuestMirasStockMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.NessasSalve:
                    if (GameSave.QuestNessasSalveCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestNessasSalveAccepted) return QuestProgress.Available;
                    return GameSave.QuestNessasSalveMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.GarricksAnvil:
                    if (GameSave.QuestGarricksAnvilCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestGarricksAnvilAccepted) return QuestProgress.Available;
                    return GameSave.QuestGarricksAnvilMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.TovesChart:
                    if (GameSave.QuestTovesChartCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestTovesChartAccepted) return QuestProgress.Available;
                    return GameSave.QuestTovesChartMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.EmberTithe:
                    if (GameSave.QuestEmberTitheCompleted || GameSave.ElementalistUnlocked)
                        return QuestProgress.Completed;
                    if (!GameSave.QuestEmberTitheAccepted) return QuestProgress.Available;
                    return GameSave.Gold >= GameSave.ElementalistUnlockGold
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.MirasWardrobe:
                    if (GameSave.QuestMirasWardrobeCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestMirasWardrobeAccepted) return QuestProgress.Available;
                    return EquipmentCatalog.OwnedCount() >= 6
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.NessasLongBrew:
                    if (GameSave.QuestNessasLongBrewCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestNessasLongBrewAccepted) return QuestProgress.Available;
                    return GameSave.QuestNessasLongBrewMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.GarricksEdge:
                    if (GameSave.QuestGarricksEdgeCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestGarricksEdgeAccepted) return QuestProgress.Available;
                    return GameSave.QuestGarricksEdgeMilestone || GameSave.DungeonHighestRoundReached >= 35
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.TovesDepths:
                    if (GameSave.QuestTovesDepthsCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestTovesDepthsAccepted) return QuestProgress.Available;
                    return GameSave.QuestTovesDepthsMilestone || GameSave.CryptHighestRoundReached >= 40
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.BrensLongWatch:
                    if (GameSave.QuestBrensLongWatchCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestBrensLongWatchAccepted) return QuestProgress.Available;
                    return GameSave.QuestBrensLongWatchMilestone || GameSave.UnlimitedHighestRoundReached >= 100
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.VespersPrice:
                    if (GameSave.QuestVespersPriceCompleted || GameSave.NecromancerUnlocked)
                        return QuestProgress.Completed;
                    if (!GameSave.QuestVespersPriceAccepted) return QuestProgress.Available;
                    return GameSave.Gold >= GameSave.NecromancerUnlockGold
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                default:
                    return QuestProgress.Locked;
            }
        }

        /// <summary>
        /// Thalor's camp pool: pendant + gate always; crow only while still Available/Active
        /// (turn-in and completed crow dialogue belong to Corvin).
        /// </summary>
        public static QuestId[] GetThalorQuestIds()
        {
            var crow = GetProgress(QuestId.GreyWizardsCrow);
            if (crow == QuestProgress.Available || crow == QuestProgress.Active)
            {
                return new[]
                {
                    QuestId.GrandWizardsPeril,
                    QuestId.WardensPath,
                    QuestId.GreyWizardsCrow,
                    QuestId.EmberTithe
                };
            }

            return new[]
            {
                QuestId.GrandWizardsPeril,
                QuestId.WardensPath,
                QuestId.EmberTithe
            };
        }

        /// <summary>Ashen Seer Corvin — crow, omen, shade, Ash Crown.</summary>
        public static readonly QuestId[] CorvinQuestIds =
        {
            QuestId.GreyWizardsCrow,
            QuestId.CorvinsOmen,
            QuestId.CorvinsShade,
            QuestId.AshCrownRising
        };

        public static readonly QuestId[] KnightQuestIds =
        {
            QuestId.KnightsBestFriend
        };

        public static readonly QuestId[] LyraQuestIds =
        {
            QuestId.LyraVigil
        };

        public static readonly QuestId[] BrenQuestIds =
        {
            QuestId.BrensWatch,
            QuestId.BrensLongWatch
        };

        public static readonly QuestId[] KaelQuestIds =
        {
            QuestId.KaelsRecon,
            QuestId.KaelsFlank
        };

        public static readonly QuestId[] MiraQuestIds =
        {
            QuestId.MirasStock,
            QuestId.MirasWardrobe
        };

        public static readonly QuestId[] NessaQuestIds =
        {
            QuestId.NessasSalve,
            QuestId.NessasLongBrew
        };

        public static readonly QuestId[] GarrickQuestIds =
        {
            QuestId.GarricksAnvil,
            QuestId.GarricksEdge
        };

        public static readonly QuestId[] ToveQuestIds =
        {
            QuestId.TovesChart,
            QuestId.TovesDepths
        };

        public static readonly QuestId[] VesperQuestIds =
        {
            QuestId.VespersPrice
        };

        /// <summary>Legacy helper — Thalor pool.</summary>
        public static bool TryGetPrimaryOpenQuest(out QuestDefinition def, out QuestProgress progress)
            => TryGetPrimaryOpenQuest(GetThalorQuestIds(), out def, out progress);

        public static bool TryGetPrimaryOpenQuest(
            QuestId[] pool, out QuestDefinition def, out QuestProgress progress)
        {
            if (pool == null || pool.Length == 0)
            {
                def = default;
                progress = QuestProgress.Locked;
                return false;
            }

            if (TryFindByProgress(pool, QuestProgress.ReadyToTurnIn, out def, out progress))
                return true;
            if (TryFindByProgress(pool, QuestProgress.Active, out def, out progress))
                return true;
            if (TryFindByProgress(pool, QuestProgress.Available, out def, out progress))
                return true;

            for (var i = pool.Length - 1; i >= 0; i--)
            {
                if (!TryGet(pool[i], out var completedDef)) continue;
                var status = GetProgress(completedDef.Id);
                if (status != QuestProgress.Completed) continue;
                def = completedDef;
                progress = status;
                return true;
            }

            if (TryGet(pool[0], out def))
            {
                progress = GetProgress(def.Id);
                return true;
            }

            def = default;
            progress = QuestProgress.Locked;
            return false;
        }

        static bool TryFindByProgress(
            QuestId[] pool,
            QuestProgress wanted,
            out QuestDefinition def,
            out QuestProgress progress)
        {
            for (var i = 0; i < pool.Length; i++)
            {
                if (!TryGet(pool[i], out var candidate)) continue;
                var status = GetProgress(candidate.Id);
                if (status != wanted) continue;
                def = candidate;
                progress = status;
                return true;
            }

            def = default;
            progress = QuestProgress.Locked;
            return false;
        }

        /// <summary>Giver pool for a quest — used so the objective chip opens the right NPC dialogue.</summary>
        public static QuestId[] GetQuestPoolFor(QuestId id)
        {
            if (id == QuestId.GreyWizardsCrow)
            {
                var crow = GetProgress(QuestId.GreyWizardsCrow);
                if (crow == QuestProgress.ReadyToTurnIn || crow == QuestProgress.Completed)
                    return CorvinQuestIds;
                return GetThalorQuestIds();
            }

            return id switch
            {
                QuestId.KnightsBestFriend => KnightQuestIds,
                QuestId.LyraVigil => LyraQuestIds,
                QuestId.BrensWatch => BrenQuestIds,
                QuestId.BrensLongWatch => BrenQuestIds,
                QuestId.CorvinsOmen => CorvinQuestIds,
                QuestId.CorvinsShade => CorvinQuestIds,
                QuestId.AshCrownRising => CorvinQuestIds,
                QuestId.KaelsRecon => KaelQuestIds,
                QuestId.KaelsFlank => KaelQuestIds,
                QuestId.MirasStock => MiraQuestIds,
                QuestId.MirasWardrobe => MiraQuestIds,
                QuestId.NessasSalve => NessaQuestIds,
                QuestId.NessasLongBrew => NessaQuestIds,
                QuestId.GarricksAnvil => GarrickQuestIds,
                QuestId.GarricksEdge => GarrickQuestIds,
                QuestId.TovesChart => ToveQuestIds,
                QuestId.TovesDepths => ToveQuestIds,
                QuestId.VespersPrice => VesperQuestIds,
                _ => GetThalorQuestIds()
            };
        }

        /// <summary>True when this giver still has a task to accept, finish, or turn in.</summary>
        public static bool HasOpenWork(QuestId[] pool)
        {
            if (pool == null) return false;
            for (var i = 0; i < pool.Length; i++)
            {
                var progress = GetProgress(pool[i]);
                if (progress == QuestProgress.Available
                    || progress == QuestProgress.Active
                    || progress == QuestProgress.ReadyToTurnIn)
                    return true;
            }

            return false;
        }

        /// <summary>Name shown on the idle greeting, even when the sample quest still points at another giver.</summary>
        public static string GetPoolGiverName(QuestId[] pool)
        {
            if (pool == CorvinQuestIds) return "Corvin";
            if (pool == KnightQuestIds) return "Aldric";
            if (pool == LyraQuestIds) return "Lyra";
            if (pool == BrenQuestIds) return "Bren";
            if (pool == KaelQuestIds) return "Kael";
            if (pool == MiraQuestIds) return "Mira";
            if (pool == NessaQuestIds) return "Nessa";
            if (pool == GarrickQuestIds) return "Garrick";
            if (pool == ToveQuestIds) return "Tove";
            if (pool == VesperQuestIds) return "Vesper";
            return "Thalor";
        }

        /// <summary>
        /// Short line when a giver has nothing to accept, track, or turn in.
        /// Skips the quest log so finished NPCs stay easy to leave.
        /// </summary>
        public static string GetIdleGreeting(QuestId[] pool)
        {
            var finished = false;
            if (pool != null)
            {
                for (var i = 0; i < pool.Length; i++)
                {
                    if (GetProgress(pool[i]) == QuestProgress.Completed)
                    {
                        finished = true;
                        break;
                    }
                }
            }

            if (pool == KnightQuestIds)
                return finished
                    ? "The yard is quiet, and my sword is home. I have no further task."
                    : "I have no charge for you yet. Return when Ironvault calls.";
            if (pool == LyraQuestIds)
                return finished
                    ? "The vigil is kept. Rest — I have nothing more to ask."
                    : "The ossuary is still sealed to you. I will call when it opens.";
            if (pool == BrenQuestIds)
                return finished
                    ? "The watch is filed. Come back when the Front stirs again."
                    : "No briefing today. Come back when the Front is yours.";
            if (pool == CorvinQuestIds)
                return finished
                    ? "The dead are quiet, and the Crown has answered. I have no omen left."
                    : "The wind is empty. I have no omen for you yet.";
            if (pool == KaelQuestIds)
                return finished
                    ? "Scouts are home. I have nothing left to assign."
                    : "No trail for you yet. I'll wave you over when the wilds need eyes.";
            if (pool == MiraQuestIds)
                return finished
                    ? "The stock is counted. I have no errand left — the shop is still open."
                    : "Shelves are full, and I have no job for you yet.";
            if (pool == NessaQuestIds)
                return finished
                    ? "The salves are set. Healers have no errand left."
                    : "I have no herbs to send you after yet.";
            if (pool == GarrickQuestIds)
                return finished
                    ? "The anvil is cold. No commission remains."
                    : "No work on the bench. Come back when the vault is open.";
            if (pool == ToveQuestIds)
                return finished
                    ? "The last chart is inked. I have no new road."
                    : "My table is bare of work for you. Return when the ossuary opens.";
            if (pool == VesperQuestIds)
                return finished
                    ? "The price is paid. The dead already know your name."
                    : "I keep the price. Come back when you can pay it.";

            return finished
                ? "You have walked every path I know. The fire is enough — I have no new task."
                : "The circle is quiet. I have nothing to ask until the road opens.";
        }

        /// <summary>Short NPC name for HUD / toast copy.</summary>
        public static string GetGiverDisplayName(QuestId id)
        {
            if (id == QuestId.GreyWizardsCrow)
            {
                var crow = GetProgress(QuestId.GreyWizardsCrow);
                if (crow == QuestProgress.ReadyToTurnIn || crow == QuestProgress.Completed)
                    return "Corvin";
                return "Thalor";
            }

            return id switch
            {
                QuestId.KnightsBestFriend => "Aldric",
                QuestId.LyraVigil => "Lyra",
                QuestId.BrensWatch => "Bren",
                QuestId.BrensLongWatch => "Bren",
                QuestId.CorvinsOmen => "Corvin",
                QuestId.CorvinsShade => "Corvin",
                QuestId.AshCrownRising => "Corvin",
                QuestId.KaelsRecon => "Kael",
                QuestId.KaelsFlank => "Kael",
                QuestId.MirasStock => "Mira",
                QuestId.MirasWardrobe => "Mira",
                QuestId.NessasSalve => "Nessa",
                QuestId.NessasLongBrew => "Nessa",
                QuestId.GarricksAnvil => "Garrick",
                QuestId.GarricksEdge => "Garrick",
                QuestId.TovesChart => "Tove",
                QuestId.TovesDepths => "Tove",
                QuestId.VespersPrice => "Vesper",
                _ => "Thalor"
            };
        }

        /// <summary>Compact multi-quest status list for a giver's dialogue panel.</summary>
        public static string BuildQuestLog(QuestId[] pool, QuestId focusId)
        {
            if (pool == null || pool.Length == 0) return string.Empty;
            var sb = new StringBuilder();
            var first = true;
            for (var i = 0; i < pool.Length; i++)
            {
                if (!TryGet(pool[i], out var def)) continue;
                var progress = GetProgress(def.Id);
                if (progress == QuestProgress.Locked) continue;
                if (!first) sb.Append('\n');
                first = false;
                var mark = def.Id == focusId ? ">" : "-";
                sb.Append(mark).Append(' ').Append(def.Title).Append(" — ").Append(ProgressLabel(progress));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Camp-wide digest of open tasks (ready → active → available). Used when a giver has only one quest
        /// so players still see other camp work at a glance.
        /// </summary>
        public static string BuildCampQuestDigest(QuestId focusId, int maxLines = 4)
        {
            var sb = new StringBuilder();
            var lines = 0;
            void AppendBucket(QuestProgress wanted)
            {
                for (var i = 0; i < AllQuests.Length && lines < maxLines; i++)
                {
                    var def = AllQuests[i];
                    var progress = GetProgress(def.Id);
                    if (progress != wanted) continue;
                    if (lines > 0) sb.Append('\n');
                    var mark = def.Id == focusId ? ">" : "-";
                    sb.Append(mark).Append(' ')
                        .Append(GetGiverDisplayName(def.Id)).Append(": ")
                        .Append(def.Title).Append(" — ").Append(ProgressLabel(progress));
                    lines++;
                }
            }

            AppendBucket(QuestProgress.ReadyToTurnIn);
            AppendBucket(QuestProgress.Active);
            AppendBucket(QuestProgress.Available);
            return sb.ToString();
        }

        public static int CountQuestsInProgress(QuestProgress progress)
        {
            var n = 0;
            for (var i = 0; i < AllQuests.Length; i++)
            {
                if (GetProgress(AllQuests[i].Id) == progress)
                    n++;
            }

            return n;
        }

        public static string ProgressLabel(QuestProgress progress) => progress switch
        {
            QuestProgress.Available => "Available",
            QuestProgress.Active => "In progress",
            QuestProgress.ReadyToTurnIn => "Ready to turn in",
            QuestProgress.Completed => "Completed",
            _ => "Locked"
        };

        public static string RewardSummary(QuestDefinition def)
        {
            if (def.Id == QuestId.KnightsBestFriend)
                return $"{def.GoldReward} Gold + Flame Enchant";
            if (def.Id == QuestId.AshCrownRising)
                return $"{def.GoldReward} Gold + Altair weapons";
            if (def.Id == QuestId.EmberTithe)
                return "Elementalist class";
            if (def.Id == QuestId.VespersPrice)
                return "Necromancer class";
            if (def.Id == QuestId.MirasWardrobe)
                return $"{def.GoldReward} Gold + 10% Road Cape";
            if (def.Id == QuestId.NessasLongBrew)
                return $"{def.GoldReward} Gold + 10% Wanderer Cape";
            if (def.Id == QuestId.GarricksEdge)
                return $"{def.GoldReward} Gold + 10% Silver Signet";
            if (def.Id == QuestId.TovesDepths)
                return $"{def.GoldReward} Gold + 10% Pathfinder Hood";
            if (def.Id == QuestId.BrensLongWatch)
                return $"{def.GoldReward} Gold + 10% Bat Cape";
            return $"{def.GoldReward} Gold";
        }

        public static bool TryAccept(QuestId id)
        {
            if (GetProgress(id) != QuestProgress.Available) return false;
            switch (id)
            {
                case QuestId.GrandWizardsPeril:
                    GameSave.QuestGrandWizardsPerilAccepted = true;
                    return true;
                case QuestId.WardensPath:
                    GameSave.QuestWardensPathAccepted = true;
                    return true;
                case QuestId.GreyWizardsCrow:
                    GameSave.QuestGreyWizardAccepted = true;
                    return true;
                case QuestId.KnightsBestFriend:
                    GameSave.QuestKnightsBestFriendAccepted = true;
                    return true;
                case QuestId.LyraVigil:
                    GameSave.QuestLyraVigilAccepted = true;
                    return true;
                case QuestId.BrensWatch:
                    GameSave.QuestBrensWatchAccepted = true;
                    return true;
                case QuestId.CorvinsOmen:
                    GameSave.QuestCorvinsOmenAccepted = true;
                    return true;
                case QuestId.CorvinsShade:
                    GameSave.QuestCorvinsShadeAccepted = true;
                    return true;
                case QuestId.AshCrownRising:
                    GameSave.QuestAshCrownAccepted = true;
                    return true;
                case QuestId.KaelsRecon:
                    GameSave.QuestKaelsReconAccepted = true;
                    return true;
                case QuestId.KaelsFlank:
                    GameSave.QuestKaelsFlankAccepted = true;
                    return true;
                case QuestId.MirasStock:
                    GameSave.QuestMirasStockAccepted = true;
                    return true;
                case QuestId.NessasSalve:
                    GameSave.QuestNessasSalveAccepted = true;
                    return true;
                case QuestId.GarricksAnvil:
                    GameSave.QuestGarricksAnvilAccepted = true;
                    return true;
                case QuestId.TovesChart:
                    GameSave.QuestTovesChartAccepted = true;
                    return true;
                case QuestId.EmberTithe:
                    GameSave.QuestEmberTitheAccepted = true;
                    return true;
                case QuestId.MirasWardrobe:
                    GameSave.QuestMirasWardrobeAccepted = true;
                    return true;
                case QuestId.NessasLongBrew:
                    GameSave.QuestNessasLongBrewAccepted = true;
                    return true;
                case QuestId.GarricksEdge:
                    GameSave.QuestGarricksEdgeAccepted = true;
                    return true;
                case QuestId.TovesDepths:
                    GameSave.QuestTovesDepthsAccepted = true;
                    return true;
                case QuestId.BrensLongWatch:
                    GameSave.QuestBrensLongWatchAccepted = true;
                    return true;
                case QuestId.VespersPrice:
                    GameSave.QuestVespersPriceAccepted = true;
                    return true;
                default:
                    return false;
            }
        }

        public static bool TryTurnIn(QuestId id, out int goldAwarded)
        {
            goldAwarded = 0;
            if (GetProgress(id) != QuestProgress.ReadyToTurnIn) return false;
            if (!TryGet(id, out var def)) return false;

            switch (id)
            {
                case QuestId.GrandWizardsPeril:
                    if (!GameSave.HasTwinLightningPendant) return false;
                    GameSave.HasTwinLightningPendant = false;
                    GameSave.QuestGrandWizardsPerilCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.WardensPath:
                    if (!GameSave.QuestWardensPathBossDefeated && !GameSave.InsideMapUnlocked)
                        return false;
                    GameSave.QuestWardensPathBossDefeated = true;
                    GameSave.QuestWardensPathCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.GreyWizardsCrow:
                    if (!GameSave.QuestGreyWizardRescued) return false;
                    GameSave.QuestGreyWizardCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.KnightsBestFriend:
                    if (!GameSave.HasKnightsGreatsword) return false;
                    GameSave.HasKnightsGreatsword = false;
                    GameSave.QuestKnightsBestFriendCompleted = true;
                    GameSave.FlameEnchantUnlocked = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.LyraVigil:
                    if (!GameSave.QuestLyraVigilBossDefeated && !GameSave.CryptSurvivalCleared)
                        return false;
                    GameSave.QuestLyraVigilBossDefeated = true;
                    GameSave.QuestLyraVigilCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.BrensWatch:
                    if (!GameSave.QuestBrensWatchMilestone && GameSave.UnlimitedHighestRoundReached < 50)
                        return false;
                    GameSave.QuestBrensWatchMilestone = true;
                    GameSave.QuestBrensWatchCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.CorvinsOmen:
                    if (!GameSave.QuestCorvinsOmenMilestone && GameSave.UnlimitedHighestRoundReached < 75)
                        return false;
                    GameSave.QuestCorvinsOmenMilestone = true;
                    GameSave.QuestCorvinsOmenCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.CorvinsShade:
                    if (!GameSave.QuestCorvinsShadeBanished) return false;
                    GameSave.QuestCorvinsShadeCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.AshCrownRising:
                    if (!GameSave.QuestAshCrownBanished) return false;
                    GameSave.QuestAshCrownCompleted = true;
                    GameSave.AltairUnlocked = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.KaelsRecon:
                    if (!GameSave.QuestKaelsReconMilestone) return false;
                    GameSave.QuestKaelsReconCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.KaelsFlank:
                    if (!GameSave.QuestKaelsFlankMilestone) return false;
                    GameSave.QuestKaelsFlankCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.MirasStock:
                    if (!GameSave.QuestMirasStockMilestone) return false;
                    GameSave.QuestMirasStockCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.NessasSalve:
                    if (!GameSave.QuestNessasSalveMilestone) return false;
                    GameSave.QuestNessasSalveCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.GarricksAnvil:
                    if (!GameSave.QuestGarricksAnvilMilestone) return false;
                    GameSave.QuestGarricksAnvilCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.TovesChart:
                    if (!GameSave.QuestTovesChartMilestone) return false;
                    GameSave.QuestTovesChartCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.EmberTithe:
                    if (GameSave.Gold < GameSave.ElementalistUnlockGold) return false;
                    if (!GameSave.TrySpendGold(GameSave.ElementalistUnlockGold)) return false;
                    GameSave.QuestEmberTitheCompleted = true;
                    GameSave.ElementalistUnlocked = true;
                    goldAwarded = 0;
                    return true;

                case QuestId.MirasWardrobe:
                    if (EquipmentCatalog.OwnedCount() < 6) return false;
                    GameSave.QuestMirasWardrobeCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.NessasLongBrew:
                    if (!GameSave.QuestNessasLongBrewMilestone) return false;
                    GameSave.QuestNessasLongBrewCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.GarricksEdge:
                    if (!GameSave.QuestGarricksEdgeMilestone && GameSave.DungeonHighestRoundReached < 35)
                        return false;
                    GameSave.QuestGarricksEdgeMilestone = true;
                    GameSave.QuestGarricksEdgeCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.TovesDepths:
                    if (!GameSave.QuestTovesDepthsMilestone && GameSave.CryptHighestRoundReached < 40)
                        return false;
                    GameSave.QuestTovesDepthsMilestone = true;
                    GameSave.QuestTovesDepthsCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.BrensLongWatch:
                    if (!GameSave.QuestBrensLongWatchMilestone && GameSave.UnlimitedHighestRoundReached < 100)
                        return false;
                    GameSave.QuestBrensLongWatchMilestone = true;
                    GameSave.QuestBrensLongWatchCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.VespersPrice:
                    if (GameSave.Gold < GameSave.NecromancerUnlockGold) return false;
                    if (!GameSave.TrySpendGold(GameSave.NecromancerUnlockGold)) return false;
                    GameSave.QuestVespersPriceCompleted = true;
                    GameSave.NecromancerUnlocked = true;
                    goldAwarded = 0;
                    return true;

                default:
                    return false;
            }
        }

        static void AwardGold(int amount, out int goldAwarded)
        {
            goldAwarded = amount;
            GameSave.Gold += amount;
            GameSave.LifetimeGoldEarned += amount;
        }

        public static bool ShouldDropTwinLightningPendant(bool isOutsideRoundTenBoss)
        {
            if (!isOutsideRoundTenBoss) return false;
            if (GetProgress(QuestId.GrandWizardsPeril) != QuestProgress.Active) return false;
            return !GameSave.HasTwinLightningPendant;
        }

        public static void NotifyOutsideRoundTwentyCleared()
        {
            GameSave.QuestWardensPathBossDefeated = true;
        }

        public static void NotifyCryptRoundFiftyCleared()
        {
            GameSave.QuestLyraVigilBossDefeated = true;
        }

        /// <summary>Call when Endless Front depth is recorded.</summary>
        public static void NotifyUnlimitedRound(int round)
        {
            if (round >= 50 && GetProgress(QuestId.BrensWatch) == QuestProgress.Active)
                GameSave.QuestBrensWatchMilestone = true;

            if (round >= 75 && GetProgress(QuestId.CorvinsOmen) == QuestProgress.Active)
                GameSave.QuestCorvinsOmenMilestone = true;

            if (round >= 100 && GetProgress(QuestId.BrensLongWatch) == QuestProgress.Active)
                GameSave.QuestBrensLongWatchMilestone = true;
        }

        /// <summary>In-run banner when a Front quest milestone is first hit this clear.</summary>
        public static string TryBuildUnlimitedQuestBanner(int round)
        {
            if (round == 50 && GetProgress(QuestId.BrensWatch) == QuestProgress.Active)
                return "Bren's Watch — round 50 held! Report to Bren at camp.";
            if (round == 75 && GetProgress(QuestId.CorvinsOmen) == QuestProgress.Active)
                return "Corvin's Omen — round 75 held! Report to Corvin at camp.";
            if (round == 100 && GetProgress(QuestId.BrensLongWatch) == QuestProgress.Active)
                return "Bren's Long Watch — round 100 held! Report to Bren at camp.";
            return string.Empty;
        }

        /// <summary>Side-quest round milestones keyed to the map the player actually cleared.</summary>
        public static void NotifySurvivalRound(SurvivalMapKind mapKind, int round)
        {
            if (round <= 0) return;

            if (mapKind == SurvivalMapKind.Outside
                && round >= 15
                && GetProgress(QuestId.KaelsRecon) == QuestProgress.Active)
            {
                GameSave.QuestKaelsReconMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Outside
                && round >= 25
                && GetProgress(QuestId.MirasStock) == QuestProgress.Active)
            {
                GameSave.QuestMirasStockMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Outside
                && round >= 30
                && GetProgress(QuestId.KaelsFlank) == QuestProgress.Active)
            {
                GameSave.QuestKaelsFlankMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Inside
                && round >= 15
                && GetProgress(QuestId.NessasSalve) == QuestProgress.Active)
            {
                GameSave.QuestNessasSalveMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Dungeon
                && round >= 20
                && GetProgress(QuestId.GarricksAnvil) == QuestProgress.Active)
            {
                GameSave.QuestGarricksAnvilMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Crypt
                && round >= 25
                && GetProgress(QuestId.TovesChart) == QuestProgress.Active)
            {
                GameSave.QuestTovesChartMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Inside
                && round >= 30
                && GetProgress(QuestId.NessasLongBrew) == QuestProgress.Active)
            {
                GameSave.QuestNessasLongBrewMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Dungeon
                && round >= 35
                && GetProgress(QuestId.GarricksEdge) == QuestProgress.Active)
            {
                GameSave.QuestGarricksEdgeMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Crypt
                && round >= 40
                && GetProgress(QuestId.TovesDepths) == QuestProgress.Active)
            {
                GameSave.QuestTovesDepthsMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Unlimited)
                NotifyUnlimitedRound(round);
        }

        public static bool ShouldSpawnDarkBird(SurvivalMapKind mapKind, int round)
        {
            if (mapKind != SurvivalMapKind.Inside) return false;
            if (round < 10) return false;
            if (GetProgress(QuestId.GreyWizardsCrow) != QuestProgress.Active) return false;
            return !GameSave.QuestGreyWizardRescued;
        }

        public static bool ShouldSpawnFrontShade(SurvivalMapKind mapKind, int round)
        {
            if (mapKind != SurvivalMapKind.Unlimited) return false;
            if (round < 40) return false;
            if (GetProgress(QuestId.CorvinsShade) != QuestProgress.Active) return false;
            return !GameSave.QuestCorvinsShadeBanished;
        }

        public static bool ShouldSpawnAshWraith(SurvivalMapKind mapKind, int round)
        {
            if (mapKind != SurvivalMapKind.Unlimited) return false;
            if (round < 55) return false;
            if (GetProgress(QuestId.AshCrownRising) != QuestProgress.Active) return false;
            return !GameSave.QuestAshCrownBanished;
        }

        /// <summary>Dialogue body with Corvin waiting-lines and chapter handoffs.</summary>
        public static string GetQuestBodyText(QuestId id, QuestProgress progress)
        {
            if (!TryGet(id, out var def)) return "Come back when you are ready for a new task.";

            if (id == QuestId.GreyWizardsCrow && progress == QuestProgress.Completed)
            {
                var omen = GetProgress(QuestId.CorvinsOmen);
                if (omen == QuestProgress.Locked && !GameSave.QuestBrensWatchCompleted)
                {
                    return "I taste ash on the wind, but the Front is not yet yours. Finish Bren's Watch at the maps — then return. The omen will open, and I will call.";
                }

                if (omen == QuestProgress.Available)
                    return "Bren's watch is done. The dead stir — accept Corvin's Omen when you are ready (Next if you still see this crow tale).";

                if (omen == QuestProgress.Active || omen == QuestProgress.ReadyToTurnIn)
                    return "The omen is already in motion. Hold the Front — or turn it in when ready.";

                var shade = GetProgress(QuestId.CorvinsShade);
                if (shade == QuestProgress.Available)
                    return "The crow debt is paid. A shade still walks the Front — speak with me of Corvin's Shade.";
            }

            if (id == QuestId.CorvinsOmen && progress == QuestProgress.Completed)
            {
                var shade = GetProgress(QuestId.CorvinsShade);
                if (shade == QuestProgress.Available)
                    return "The omen was true. A shade tore free of that depth — accept Corvin's Shade when you are ready to hunt it.";
                if (shade == QuestProgress.Active || shade == QuestProgress.ReadyToTurnIn)
                    return "The shade still paces the Front after R40. Banish it, then return to me.";
                if (shade == QuestProgress.Completed)
                {
                    var crown = GetProgress(QuestId.AshCrownRising);
                    if (crown == QuestProgress.Available)
                        return "The shade is gone. The Ash Crown still answers — accept Ash Crown Rising when you are ready.";
                    return def.CompletedText;
                }
            }

            if (id == QuestId.CorvinsShade && progress == QuestProgress.Completed)
            {
                var crown = GetProgress(QuestId.AshCrownRising);
                if (crown == QuestProgress.Available)
                    return "The shade is dust. The Ash Crown — a Pre-War scar — still waits. Accept Ash Crown Rising when you are ready.";
                if (crown == QuestProgress.Active || crown == QuestProgress.ReadyToTurnIn)
                    return "The Ash Wraith still paces the Front after R55. Banish it, then return to me.";
                if (crown == QuestProgress.Completed)
                    return "The Crown answered. Altair is yours — rest by the fire.";
            }

            if (id == QuestId.MirasStock && progress == QuestProgress.Completed)
            {
                var wardrobe = GetProgress(QuestId.MirasWardrobe);
                if (wardrobe == QuestProgress.Available)
                    return "The stock is counted. Own six pieces and I will add 10% to the Road Cape — accept Mira's Wardrobe.";
                if (wardrobe == QuestProgress.Active || wardrobe == QuestProgress.ReadyToTurnIn)
                    return "The wardrobe is still open. Six pieces, then the Road Cape bonus rises by 10%.";
            }

            if (id == QuestId.NessasSalve && progress == QuestProgress.Completed)
            {
                var brew = GetProgress(QuestId.NessasLongBrew);
                if (brew == QuestProgress.Available)
                    return "The first salve is set. When you are ready, take Nessa's Long Brew — Warded Halls through round 30.";
                if (brew == QuestProgress.Active || brew == QuestProgress.ReadyToTurnIn)
                    return "The long brew is still steeping. Hold the halls through round 30, then return.";
            }

            if (id == QuestId.GarricksAnvil && progress == QuestProgress.Completed)
            {
                var edge = GetProgress(QuestId.GarricksEdge);
                if (edge == QuestProgress.Available)
                    return "The anvil remembers round twenty. Take Garrick's Edge — Ironvault through round 35 — when you want the signet strengthened.";
                if (edge == QuestProgress.Active || edge == QuestProgress.ReadyToTurnIn)
                    return "The edge is still open. Ironvault round 35, then +10% to the Silver Signet.";
            }

            if (id == QuestId.TovesChart && progress == QuestProgress.Completed)
            {
                var depths = GetProgress(QuestId.TovesDepths);
                if (depths == QuestProgress.Available)
                    return "The first chart is inked. Tove's Depths waits — Silent Ossuary through round 40.";
                if (depths == QuestProgress.Active || depths == QuestProgress.ReadyToTurnIn)
                    return "The depths are still unmarked. Ossuary round 40, then +10% to the Pathfinder Hood.";
            }

            if (id == QuestId.BrensWatch && progress == QuestProgress.Completed)
            {
                var watch = GetProgress(QuestId.BrensLongWatch);
                if (watch == QuestProgress.Available)
                    return "Fifty rounds held. The Front has no end — accept Bren's Long Watch through round 100. Corvin still reads the dead when you are ready.";
                if (watch == QuestProgress.Active || watch == QuestProgress.ReadyToTurnIn)
                    return "The long watch is open. Hold the Front through round 100, then report.";
            }

            if (id == QuestId.MirasWardrobe && progress == QuestProgress.Active)
            {
                return $"{def.ActiveText}\n\nPieces owned: {EquipmentCatalog.OwnedCount()} / 6.";
            }

            if (id == QuestId.KaelsRecon && progress == QuestProgress.Completed)
            {
                var flank = GetProgress(QuestId.KaelsFlank);
                if (flank == QuestProgress.Available)
                    return "Recon is filed. When you are ready, take Kael's Flank — Emberwilds through round 30.";
                if (flank == QuestProgress.Active || flank == QuestProgress.ReadyToTurnIn)
                    return "The flank is still open — Emberwilds R30, then report back.";
            }

            if (id == QuestId.EmberTithe && progress == QuestProgress.Active)
            {
                var have = Math.Max(0, GameSave.Gold);
                var need = GameSave.ElementalistUnlockGold;
                return $"{def.ActiveText}\n\nGold on hand: {have:N0} / {need:N0}.";
            }

            if (id == QuestId.VespersPrice && progress == QuestProgress.Active)
            {
                var have = Math.Max(0, GameSave.Gold);
                var need = GameSave.NecromancerUnlockGold;
                return $"{def.ActiveText}\n\nGold on hand: {have:N0} / {need:N0}.";
            }

            return progress switch
            {
                QuestProgress.Available => def.OfferText,
                QuestProgress.Active => def.ActiveText,
                QuestProgress.ReadyToTurnIn => def.TurnInText,
                QuestProgress.Completed => def.CompletedText,
                _ => "Come back when you are ready for a new task."
            };
        }

        public static bool ShouldDropKnightsGreatsword(bool isDungeonRoundFortyBoss)
        {
            if (!isDungeonRoundFortyBoss) return false;
            if (GetProgress(QuestId.KnightsBestFriend) != QuestProgress.Active) return false;
            return !GameSave.HasKnightsGreatsword;
        }

        public static bool UsesQuestPortrait(QuestId id) => true;

        public static string EmberTitheProgressLine()
        {
            var have = Math.Max(0, GameSave.Gold);
            var need = GameSave.ElementalistUnlockGold;
            return $"In progress  ·  {have:N0} / {need:N0} gold for Thalor";
        }

        public static string VespersPriceProgressLine()
        {
            var have = Math.Max(0, GameSave.Gold);
            var need = GameSave.NecromancerUnlockGold;
            return $"In progress  ·  {have:N0} / {need:N0} gold for Vesper";
        }

        public static string BuildHudObjectiveLine()
        {
            if (TryFindHudQuest(QuestProgress.ReadyToTurnIn, out var readyDef, out _))
            {
                var readyExtra = CountQuestsInProgress(QuestProgress.ReadyToTurnIn) - 1;
                var readyMore = readyExtra > 0 ? $"  (+{readyExtra} more)" : string.Empty;
                return $"Talk to {GetGiverDisplayName(readyDef.Id)} — {readyDef.Title} ready!{readyMore}";
            }

            if (TryFindHudQuest(QuestProgress.Active, out var activeDef, out _))
            {
                var hint = activeDef.Id == QuestId.EmberTithe
                    ? EmberTitheProgressLine()
                    : activeDef.Id == QuestId.VespersPrice
                        ? VespersPriceProgressLine()
                    : string.IsNullOrEmpty(activeDef.ActiveStatusHint)
                        ? activeDef.Title
                        : activeDef.ActiveStatusHint;
                var activeExtra = CountQuestsInProgress(QuestProgress.Active) - 1;
                var more = activeExtra > 0 ? $"  (+{activeExtra} more)" : string.Empty;
                return $"{hint}{more}";
            }

            if (TryFindHudQuest(QuestProgress.Available, out var availableDef, out _))
            {
                return $"New task — talk to {GetGiverDisplayName(availableDef.Id)} ({availableDef.Title})";
            }

            return string.Empty;
        }

        public static bool TryGetReadyToTurnInQuest(out QuestDefinition def)
        {
            return TryFindHudQuest(QuestProgress.ReadyToTurnIn, out def, out _);
        }

        public static bool TryGetActiveQuest(out QuestDefinition def)
        {
            return TryFindHudQuest(QuestProgress.Active, out def, out _);
        }

        public static bool TryFindHudQuestAvailable(out QuestDefinition def)
        {
            return TryFindHudQuest(QuestProgress.Available, out def, out _);
        }

        public static bool HasReadyToTurnInQuest() =>
            TryGetReadyToTurnInQuest(out _);

        static bool TryFindHudQuest(
            QuestProgress wanted,
            out QuestDefinition def,
            out QuestProgress progress)
        {
            for (var i = 0; i < AllQuests.Length; i++)
            {
                var candidate = AllQuests[i];
                var status = GetProgress(candidate.Id);
                if (status != wanted) continue;
                def = candidate;
                progress = status;
                return true;
            }

            def = default;
            progress = QuestProgress.Locked;
            return false;
        }
    }
}

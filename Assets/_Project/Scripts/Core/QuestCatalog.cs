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
        /// <summary>Scout Kael: push Emberwilds to round 8.</summary>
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
        /// <summary>Outfitter Mira: push Emberwilds to round 12.</summary>
        MirasStock = 14,
        /// <summary>Scout Kael: push Emberwilds to round 18 (after Recon).</summary>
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
        VespersPrice = 22,
        /// <summary>Pyre-keeper Bram: walk the ossuary again after the gift.</summary>
        BramsRoad = 23,
        /// <summary>Warden Sable: reach Cinderfen round 25.</summary>
        SablesFen = 24,
        /// <summary>Warden Sable: kill the Cinderfen round 60 lord and take the gate.</summary>
        SablesGate = 25,
        /// <summary>Cantor Iseult: reach Hollow Choir round 35.</summary>
        IseultsVerse = 26,
        /// <summary>Cantor Iseult: kill the Hollow Choir round 70 beast and take the gate.</summary>
        IseultsSilence = 27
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
            "I am Archmage Thalor. The Second War broke the kingdom, and this fire is the last ward still burning. A golem tore my Twin Lightning Pendant out of the circle. Without it the dead keep pouring from the Emberwilds, and we cannot rebuild or call the others home. Kill the round 10 boss and bring the pendant back.",
            "The Emberwilds round 10 boss still holds the pendant. Cut it down. Every pack you break is one less wave thrown at the fire. Return to me here.",
            "The pendant sings, and the ward steadies. Take this gold. The breach is not closed — round 20 still feeds the dead. Speak with me when you can walk it.",
            "The circle holds, barely. Emberwilds round 20 opens the Warded Halls. Kael, Mira, Aldric, Lyra, and Corvin are still lost. Bring them home.",
            "In progress  ·  Retrieve Thalor's pendant from Emberwilds R10",
            800,
            () => true);

        public static readonly QuestDefinition WardensPath = new(
            QuestId.WardensPath,
            "The Warded Path",
            "The pendant is home, but Emberwilds still bleeds into the camp. Defeat the round 20 boss and enter the north door. That opens the Warded Halls — my sanctum, now a nest. We rebuild from the rooms we take back. Gold when you return.",
            "Clear Emberwilds round 20, then enter the north door. That opens the Warded Halls. Come back to me after.",
            "The path is open. Take this gold. Corvin, our Ashen Seer, flew into those halls as a crow and never came back. Speak with me when you are ready to find him.",
            "The halls stand open. Free Corvin when you can. Ironvault is the holdfast we lost, and Bren still needs the Front held after that.",
            "In progress  ·  Emberwilds R20 → enter the north door",
            450,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition GreyWizardsCrow = new(
            QuestId.GreyWizardsCrow,
            "Corvin's Crow",
            "I sent Corvin into the Warded Halls as a crow, to see what the dead were building. He never flew home. Enter the halls. After round 10 a dark crow glitters near you — free him, then meet him at this fire. Not me. Him.",
            "In the Warded Halls after round 10, find the sparkling dark crow, tap to free him, then speak with Corvin at camp.",
            "You broke the glamour. I am Corvin — flesh again, and the camp is not lost while you stand. Take this gold. Hold the Front with Bren. When that watch is done, the older dead will stir, and I will call.",
            "I watch the tree line for the camp. Finish Bren's Watch on the Endless Front, then ask me what the dead are doing.",
            "In progress  ·  Free the crow in Warded Halls (after R10), then talk to Corvin",
            1000,
            () => GameSave.InsideMapUnlocked);

        public static readonly QuestDefinition KnightsBestFriend = new(
            QuestId.KnightsBestFriend,
            "Aldric's Greatsword",
            "I am Sir Aldric, and my oath broke the night Ironvault fell. I ran when the gates failed and left my greatsword in the beast that took the holdfast. Bring it back from the round 40 boss. Give me my name again, and I will teach Flame Enchant — plus 1000 gold for the camp.",
            "The Ironvault round 40 boss still wears my sword. Cut it down, pick up the blade, and bring it to me north of the fire.",
            "The steel is home, and so is the oath. Take the gold, and Flame Enchant in the shop. Sister Lyra keeps the Ossuary when that road opens — the war's graves are not quiet.",
            "I stand at the fire again. Ironvault remembers us. The Ossuary is next, when you are ready to put its dead back down.",
            "In progress  ·  Recover Aldric's greatsword from Ironvault R40, then talk to Aldric",
            1000,
            () => GameSave.DungeonKnightReturnedToCamp);

        public static readonly QuestDefinition LyraVigil = new(
            QuestId.LyraVigil,
            "Lyra's Vigil",
            "I am Sister Lyra. We sealed the Silent Ossuary when the Second War ended, and something has been pounding the stone ever since. The camp cannot rest while our dead are used against us. Enter the Ossuary and kill the round 50 Minotaur. The gate beyond opens the Endless Front.",
            "Silence the Silent Ossuary round 50 Minotaur. Take the victory gate if it appears, then return to me.",
            "The ossuary sleeps. Take this gold. Captain Bren, by the maps, can send you to the Endless Front — the wound that never closed. After his watch, Corvin will read what still walks there.",
            "I tend the ashes so the camp can sleep. Bren holds the Front. Corvin's omen waits once you have stood round 50 for the captain.",
            "In progress  ·  Defeat Silent Ossuary R50 Minotaur (then talk to Lyra)",
            1200,
            () => GameSave.CryptMapUnlocked);

        public static readonly QuestDefinition BrensWatch = new(
            QuestId.BrensWatch,
            "Bren's Watch",
            "Captain Bren. The Endless Front is where the Second War refused to die — the ground shifts, and the dead do not tire. Hold it through round 50. If that line breaks, this fire goes out and everyone we pulled home dies with it. Gold for whoever stands.",
            "Endless Front — reach round 50, then report to me. The maps stay open while we talk.",
            "Fifty rounds, and you are still standing. Take the gold. The war is not over. Corvin, by the tree line, says something older than the war is waking. Speak with him.",
            "I keep the maps, and the Front never sleeps. If you have already held round 50, Corvin's omen is waiting by the trees.",
            "In progress  ·  Reach Endless Front round 50, then talk to Bren",
            1500,
            () => GameSave.UnlimitedMapUnlocked);

        public static readonly QuestDefinition KaelsRecon = new(
            QuestId.KaelsRecon,
            "Kael's Recon",
            "Scout Kael. Thalor trusts you, so I will too. The camp is blind past the tree line, and we cannot rebuild a wall against an enemy we have not seen. Push Emberwilds to round 8 and tell me what still moves. Coin for a clean report.",
            "Emberwilds — reach round 8, then return to me south-west of the fire.",
            "The wilds are worse than the maps admit. The dead are not wandering. They are marching on the fire. Take this gold, and keep your blade ready for Bren's Front.",
            "I keep the Emberwilds trail so the camp is not surprised. When Lyra and Bren have done their work, Corvin reads what the Front is hiding.",
            "In progress  ·  Reach Emberwilds round 8, then talk to Kael",
            400,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition NessasSalve = new(
            QuestId.NessasSalve,
            "Nessa's Salve",
            "I am Nessa. I brew for the people this war keeps breaking. The Warded Halls still bleed spore and ash onto anyone we drag home. Survive there to round 15 so I can finish a salve for the camp. The gold is yours. The brew stays by the fire.",
            "Warded Halls — reach round 15, then find me north of Mira. The salve is for the camp, not your pack.",
            "The halls gave me what the brew needed. This gold is yours, and the salve is already steeping by the fire. If a dark crow still watches after round 10, free him. That is Corvin. We do not leave our own in the dark.",
            "I tend the herbs by the north stones so the wounded can stand again. Free Corvin's crow if you have not. The Front's omen comes after.",
            "In progress  ·  Reach Warded Halls round 15, then talk to Nessa",
            500,
            () => GameSave.InsideMapUnlocked);

        public static readonly QuestDefinition GarricksAnvil = new(
            QuestId.GarricksAnvil,
            "Garrick's Anvil",
            "Name's Garrick. Ironvault ate half my forge the night the gates failed, and the camp has been repairing itself with splinters ever since. Hold that dungeon through round 20. Prove the vault still answers to steel, and I can shoe the walls we still mean to raise. Gold, and a nod from the anvil.",
            "Ironvault — reach round 20, then report to me east of Thalor.",
            "Twenty rounds, and the vault did not break you. Take the gold. Aldric's greatsword is still deeper in, on the round 40 beast. Bring the knight home and the camp stands taller.",
            "I hammer by the east rise so the next wall is real. Aldric's blade is the debt inside Ironvault. The Front waits beyond it.",
            "In progress  ·  Reach Ironvault round 20, then talk to Garrick",
            600,
            () => GameSave.DungeonMapUnlocked);

        public static readonly QuestDefinition TovesChart = new(
            QuestId.TovesChart,
            "Tove's Chart",
            "Cartographer Tove. The Silent Ossuary moves under every torch, and a camp that cannot map its dead will bury the living in the wrong room. Survive through round 25 and tell me the paths, the dead ends, and what still walks. I redraw the chart here. Fair gold for a true report.",
            "Silent Ossuary — reach round 25, then return to me. You report. The chart stays at camp.",
            "Your marks match the stone. Take this gold. Lyra's vigil is still the round 50 Minotaur. Silence that, Bren opens the Front, and Corvin reads what the Front is hiding.",
            "I redraw the war's wounds by the east path so no one walks into them blind. Lyra, then Bren, then Corvin. That is the road past the ossuary.",
            "In progress  ·  Reach Silent Ossuary round 25, then talk to Tove",
            700,
            () => GameSave.CryptMapUnlocked);

        public static readonly QuestDefinition CorvinsOmen = new(
            QuestId.CorvinsOmen,
            "Corvin's Omen",
            "The Front held at fifty, and the ash still tastes wrong. I am Corvin. Deeper out there, bones that should have stayed buried are standing up, and banners from before the Second War are moving. Hold the line through round 75. I have to know what is walking that far before it reaches the fire.",
            "Endless Front — reach round 75, then report to me. Bren still keeps the map board.",
            "Seventy-five, and the omen is true. Something older than the Second War woke on that line. Take this gold. A shade tore loose from that depth. Speak with me when you are ready to hunt it.",
            "I watch the Front's deeper dark so the camp is not taken in its sleep. The omen was no dream. A shade still walks. Ask me to banish it.",
            "In progress  ·  Reach Endless Front round 75, then talk to Corvin",
            2000,
            () => GameSave.QuestBrensWatchCompleted && GameSave.QuestGreyWizardCompleted);

        public static readonly QuestDefinition CorvinsShade = new(
            QuestId.CorvinsShade,
            "Corvin's Shade",
            "The omen left a scar on the people we saved. An ash shade — crow-shaped, and wrong in the heart — still paces the Endless Front, wearing a face the camp remembers. Enter the Front. After round 40 it comes near. Tap to banish it, then return. Gold for closing what the war opened.",
            "On the Endless Front after round 40, find the sparkling ash shade, tap to banish it, then speak with me.",
            "The shade is dust. The Front breathes a little cleaner, and one less ghost knows the way to the fire. Take this gold. The Ash Crown, a wound from before the war, still answers from deeper ash. Speak with me when you are ready.",
            "The shade is gone. The Ash Crown is not. Ask me when you are ready to face what crowned it.",
            "In progress  ·  Banish the ash shade on Endless Front (after R40), then talk to Corvin",
            2500,
            () => GameSave.QuestCorvinsOmenCompleted);

        public static readonly QuestDefinition AshCrownRising = new(
            QuestId.AshCrownRising,
            "Ash Crown Rising",
            "The shade was only the herald. The Ash Crown is a wound older than the Second War, and it is what keeps teaching the dead our names. Enter the Endless Front. After round 55 an Ash Wraith comes near. Tap to banish it, then return. Gold, and Altair weapons for every class — steel that remembers the ward.",
            "On the Endless Front after round 55, find the sparkling Ash Wraith, tap to banish it, then speak with me.",
            "The wraith is dust, and the Crown has answered you once. Take this gold. Altair unlocks for every class: Fateful power, Altair's look, and no splash. The old scar sleeps. For now.",
            "I watch the ash so the camp hears the next wind before the dead do. Altair is yours. If the pre-war dark rises again, I will know.",
            "In progress  ·  Banish the Ash Wraith on Endless Front (after R55), then talk to Corvin",
            3000,
            () => GameSave.QuestCorvinsShadeCompleted);

        public static readonly QuestDefinition MirasStock = new(
            QuestId.MirasStock,
            "Mira's Stock",
            "I am Mira. I outfit whoever is still breathing, and the shelves are guessing. Push Emberwilds to round 12 and tell me what the packs are carrying — bone, iron, or worse. Coin for a true count. A camp that knows its enemy can arm the next person who walks out.",
            "Emberwilds — reach round 12, then talk to me. The shop stays open from this panel.",
            "Round 12, and now I know what is walking out of the wilds. Take this gold. Come back when the camp needs a stronger shelf. The fire stays lit if we keep clothing the living.",
            "The stall is open. Emberwilds still pays for eyes that count the packs before they count us.",
            "In progress  ·  Reach Emberwilds round 12, then talk to Mira",
            550,
            () => GameSave.QuestGrandWizardsPerilCompleted);

        public static readonly QuestDefinition KaelsFlank = new(
            QuestId.KaelsFlank,
            "Kael's Flank",
            "Recon was only the tree line. The dead are sliding around it. I need the flank — Emberwilds through round 18. Mark the choke points and anything that hunts in a pack. If we miss the flank, they reach the fire while we are looking straight ahead.",
            "Emberwilds — reach round 18, then return to me south-west of the fire.",
            "Round 18, and the flank still answers. Take the gold. Bren will need this map when the Front opens. A camp that knows its side door survives the night.",
            "I watch the Emberwilds flank so the camp is not taken from the side. The Front is the road after this.",
            "In progress  ·  Reach Emberwilds round 18, then talk to Kael",
            650,
            () => GameSave.QuestKaelsReconCompleted);

        public static readonly QuestDefinition EmberTithe = new(
            QuestId.EmberTithe,
            "The Ember Tithe",
            "The ward needs a caster who is the circle, not a sword standing in front of it. Bring 300,000 gold to this fire. I will open the Elementalist — fireball, ice boomerang, and thunder strike, cast together, the way the pendant was meant to be used.",
            "Gather 300,000 gold and bring it here. The tithe spends that gold and unlocks Elementalist in the loadout.",
            "The tithe is paid. Elementalist is yours — choose it in Build Loadout. You carry no weapon. Fire, ice, and thunder answer for the camp.",
            "Elementalist walks without a blade. The three elements keep the ward speaking.",
            "In progress  ·  Bring 300,000 gold to Thalor",
            0,
            () => true);

        public static readonly QuestDefinition MirasWardrobe = new(
            QuestId.MirasWardrobe,
            "Mira's Wardrobe",
            "The shelves know your name. Own six pieces of equipment, worn or stored, and I will restitch the Road Cape for the road home. While you wear it, it grants +33 Max HP. Coin for the trouble.",
            "Own six equipment pieces, then talk to me. The shop stays open from this panel.",
            "Six pieces, and the camp can clothe its own. While you wear the Road Cape, it grants +33 Max HP. This gold is yours.",
            "My mark is on the Road Cape. Wear it and the extra health holds. The shop is still open.",
            "In progress  ·  Own 6 equipment pieces, then talk to Mira",
            400,
            () => GameSave.QuestMirasStockCompleted);

        public static readonly QuestDefinition NessasLongBrew = new(
            QuestId.NessasLongBrew,
            "Nessa's Long Brew",
            "The first salve was a sip, and the wounded are still coming home from the halls. Hold the Warded Halls through round 30 while this task is yours, then return. I will steep the Wanderer Cape so it grants +13.2% move speed while you wear it, and I will pay gold.",
            "Warded Halls — reach round 30 while this task is active, then find me.",
            "The halls gave the long brew what it needed. While you wear the Wanderer Cape, it grants +13.2% move speed. This gold is yours.",
            "The long brew is steeping by the fire. The Wanderer Cape keeps that extra speed while you wear it.",
            "In progress  ·  Reach Warded Halls round 30, then talk to Nessa",
            700,
            () => GameSave.QuestNessasSalveCompleted);

        public static readonly QuestDefinition GarricksEdge = new(
            QuestId.GarricksEdge,
            "Garrick's Edge",
            "Round 20 proved the vault still stands. I want the edge of it — Ironvault through round 35 — so the next blade we hang by the fire is not a guess. Bring that depth back and the Silver Signet will grant +6.6% crit chance while you wear it.",
            "Ironvault — reach round 35, then report to me.",
            "Thirty-five rounds. The edge is real. While you wear the Silver Signet, it grants +6.6% crit chance. The gold is on the bench.",
            "The edge is marked. The Silver Signet keeps that extra crit while you wear it.",
            "In progress  ·  Reach Ironvault round 35, then talk to Garrick",
            800,
            () => GameSave.QuestGarricksAnvilCompleted);

        public static readonly QuestDefinition TovesDepths = new(
            QuestId.TovesDepths,
            "Tove's Depths",
            "The chart stops where the brave stop, and that is how people die. Walk the Silent Ossuary through round 40 and tell me what the deep stone does. I will line the Pathfinder Hood so it grants +11% move speed while you wear it, and pay gold for a true depth.",
            "Silent Ossuary — reach round 40, then return to me.",
            "The deep marks match. While you wear the Pathfinder Hood, it grants +11% move speed. Take the gold. The camp can finally walk that far without guessing.",
            "The depths are inked. The Pathfinder Hood keeps that extra speed while you wear it.",
            "In progress  ·  Reach Silent Ossuary round 40, then talk to Tove",
            900,
            () => GameSave.QuestTovesChartCompleted);

        public static readonly QuestDefinition BrensLongWatch = new(
            QuestId.BrensLongWatch,
            "Bren's Long Watch",
            "Fifty rounds held the line. The Front does not end, and neither does the camp's need of it. Hold through round 100 and report. I will cut the Bat Cape so it grants +22% loot range while you wear it, and pay gold enough to make the watch worth standing.",
            "Endless Front — reach round 100, then report to me. The maps stay open while we talk.",
            "One hundred rounds, and you still answer the fire. While you wear the Bat Cape, it grants +22% loot range. Take the gold, soldier.",
            "The long watch is filed. The Bat Cape keeps that extra reach while you wear it.",
            "In progress  ·  Reach Endless Front round 100, then talk to Bren",
            2500,
            () => GameSave.QuestBrensWatchCompleted);

        public static readonly QuestDefinition VespersPrice = new(
            QuestId.VespersPrice,
            "Vesper's Price",
            "The dead already answer the breach. They can answer us instead. Bring 450,000 gold to this fire and I will open the Necromancer — shadowbolts from the staff, and a raised corpse for every five you finish. Better they walk home for the camp than against it.",
            "Gather 450,000 gold and bring it here. The price spends that gold and unlocks Necromancer in the loadout.",
            "The price is paid. Necromancer is yours — choose it in Build Loadout. Your shadowbolts fly, and the dead walk beside the fire instead of toward it.",
            "Necromancer is open. The staff is in the loadout whenever you need the dead to listen.",
            "In progress  ·  Bring 450,000 gold to Vesper",
            0,
            () => true);

        public static readonly QuestDefinition BramsRoad = new(
            QuestId.BramsRoad,
            "The Second Road",
            "I am Bram. The dark gift took the roads, the gold, and the ranks. It did not take the dead. Walk the ossuary again and kill the round 50 Minotaur. Come back and I will point you at the fen.",
            "Silent Ossuary round 50. Kill the Minotaur, then take the gate to Cinderfen.",
            "The beast is down and the gate is taken. Cinderfen is open. Warden Sable stands on the west side of camp.",
            "Sable has the fen. Round 60 opens the Hollow Choir.",
            "In progress  ·  Kill the Silent Ossuary round 50 Minotaur",
            1200,
            () => GameSave.HasPrestiged);

        public static readonly QuestDefinition SablesFen = new(
            QuestId.SablesFen,
            "Sable's Fen",
            "Warden Sable. The fen is ash that used to be graves. Round 25 is a pincer, Fen Pincer. Live through it and tell me the packs are still marching. Coin for the report.",
            "Cinderfen — reach round 25, then come back. Fen Pincer is the wave I need counted.",
            "Round 25 held. Take the gold. The gate is the round 60 boss. Ask me for that when you want it.",
            "The pincer is marked. The Fen Gate is the next ask.",
            "In progress  ·  Reach Cinderfen round 25",
            1600,
            () => GameSave.CinderfenMapUnlocked);

        public static readonly QuestDefinition SablesGate = new(
            QuestId.SablesGate,
            "The Fen Gate",
            "Round 60 is the lord of that ash. Kill it and take the gate. That opens the Hollow Choir.",
            "Cinderfen round 60. Kill the boss and take the gate if it is still there, then talk to me.",
            "The fen gate is open. Take the gold. Cantor Iseult stands once the choir lets her. Round 70 is her silence, and only that opens the Front.",
            "I keep the west post. The choir is Iseult's.",
            "In progress  ·  Cinderfen round 60, then take the gate",
            2000,
            () => GameSave.QuestSablesFenCompleted);

        public static readonly QuestDefinition IseultsVerse = new(
            QuestId.IseultsVerse,
            "Iseult's Verse",
            "I am Iseult. The nave still sings. Round 35 is the broken verse, a pincer and a caster line. Live through it and tell me the words are failing. Gold for a true report.",
            "Hollow Choir — reach round 35, then return. Broken Verse is the wave.",
            "The verse cracked. Take the gold. When you are ready I will ask you to silence round 70. That is the gate back to the Front.",
            "The verse is cracked. Round 70 is the silence.",
            "In progress  ·  Reach Hollow Choir round 35",
            1800,
            () => GameSave.HollowChoirMapUnlocked);

        public static readonly QuestDefinition IseultsSilence = new(
            QuestId.IseultsSilence,
            "Silence the Choir",
            "Round 70 is the thing the ossuary was pounding for. Kill it and take the gate. The Front opens, and Bren can count rounds again.",
            "Hollow Choir round 70. Kill the boss, take the gate, then come back.",
            "The nave is quiet. Take the gold. The Endless Front is open. Bren has the maps. The gift did not get stronger.",
            "I keep the east stones. The Front is Bren's watch again.",
            "In progress  ·  Hollow Choir round 70, then take the gate",
            2400,
            () => GameSave.QuestIseultsVerseCompleted);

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
            VespersPrice,
            BramsRoad,
            SablesFen,
            SablesGate,
            IseultsVerse,
            IseultsSilence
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
                        || (FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 50)
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.CorvinsOmen:
                    if (GameSave.QuestCorvinsOmenCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestCorvinsOmenAccepted) return QuestProgress.Available;
                    return GameSave.QuestCorvinsOmenMilestone
                        || (FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 75)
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
                    return GameSave.QuestBrensLongWatchMilestone
                        || (FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 100)
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.BramsRoad:
                    if (GameSave.QuestBramsRoadCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestBramsRoadAccepted) return QuestProgress.Available;
                    return GameSave.QuestBramsRoadBossDefeated || GameSave.CryptSurvivalCleared
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.SablesFen:
                    if (GameSave.QuestSablesFenCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestSablesFenAccepted) return QuestProgress.Available;
                    return GameSave.QuestSablesFenMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.SablesGate:
                    if (GameSave.QuestSablesGateCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestSablesGateAccepted) return QuestProgress.Available;
                    return GameSave.QuestSablesGateBossDefeated || GameSave.CinderfenSurvivalCleared
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.IseultsVerse:
                    if (GameSave.QuestIseultsVerseCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestIseultsVerseAccepted) return QuestProgress.Available;
                    return GameSave.QuestIseultsVerseMilestone
                        ? QuestProgress.ReadyToTurnIn
                        : QuestProgress.Active;

                case QuestId.IseultsSilence:
                    if (GameSave.QuestIseultsSilenceCompleted) return QuestProgress.Completed;
                    if (!GameSave.QuestIseultsSilenceAccepted) return QuestProgress.Available;
                    return GameSave.QuestIseultsSilenceBossDefeated || GameSave.HollowChoirSurvivalCleared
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

        public static readonly QuestId[] BramQuestIds =
        {
            QuestId.BramsRoad
        };

        public static readonly QuestId[] SableQuestIds =
        {
            QuestId.SablesFen,
            QuestId.SablesGate
        };

        public static readonly QuestId[] IseultQuestIds =
        {
            QuestId.IseultsVerse,
            QuestId.IseultsSilence
        };

        /// <summary>
        /// While the gift is on and either new clear is missing, a kept Front best is not quest credit.
        /// </summary>
        static bool FrontHistoricalBestCounts()
        {
            if (!GameSave.HasPrestiged) return true;
            return GameSave.CinderfenSurvivalCleared && GameSave.HollowChoirSurvivalCleared;
        }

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
                QuestId.BramsRoad => BramQuestIds,
                QuestId.SablesFen => SableQuestIds,
                QuestId.SablesGate => SableQuestIds,
                QuestId.IseultsVerse => IseultQuestIds,
                QuestId.IseultsSilence => IseultQuestIds,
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
            if (pool == BramQuestIds) return "Bram";
            if (pool == SableQuestIds) return "Sable";
            if (pool == IseultQuestIds) return "Iseult";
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
                    ? "The sword is home, and so is the oath. I have no further task. Hold the fire."
                    : "Ironvault has not opened to you yet. When it does, I will be waiting to take my sword back.";
            if (pool == LyraQuestIds)
            {
                if (GameSave.HasPrestiged && finished)
                    return "The second vigil is kept. The fen is not my road. I have nothing more to ask.";
                return finished
                    ? "The vigil is kept. The graves are quiet. I have nothing more to ask."
                    : "The ossuary is still sealed. I will call when its dead start pounding again.";
            }
            if (pool == BrenQuestIds)
            {
                if (GameSave.HasPrestiged && !GameSave.UnlimitedMapUnlocked)
                    return "Clear Cinderfen and the Hollow Choir. Then I will open the maps.";
                return finished
                    ? "The watch is filed. Come back if the Front stirs toward the fire again."
                    : "No briefing yet. The Front opens after the ossuary. That is the war's last open wound.";
            }
            if (pool == BramQuestIds)
                return finished
                    ? "The second road is marked. Sable has the fen. I have nothing more to ask."
                    : "Walk the ossuary again. The gate there opens Cinderfen.";
            if (pool == SableQuestIds)
                return finished
                    ? "I keep the west post. The choir is Iseult's."
                    : "The fen is ash. Round 25 is the pincer I need counted.";
            if (pool == IseultQuestIds)
                return finished
                    ? "I keep the east stones. The Front is Bren's watch again."
                    : "The nave still sings. Live through the verse, then we can talk about silence.";
            if (pool == CorvinQuestIds)
                return finished
                    ? "The dead are quiet, and the Crown has answered. I have no omen left."
                    : "The wind is empty. Find me in the halls first — I am the crow that did not come home.";
            if (pool == KaelQuestIds)
                return finished
                    ? "The trails are marked. I have nothing left to assign. The camp can see past the trees."
                    : "No trail yet. Speak with Thalor first. I need eyes only after the pendant is home.";
            if (pool == MiraQuestIds)
                return finished
                    ? "The stock is counted. No errand left — the shop is open, and the living stay clothed."
                    : "No job yet. Help Thalor bring the pendant home, then I can ask what the packs are carrying.";
            if (pool == NessaQuestIds)
                return finished
                    ? "The salves are set by the fire. The wounded have what I can give."
                    : "No herbs to chase yet. The halls have to open before I can brew for the people we drag home.";
            if (pool == GarrickQuestIds)
                return finished
                    ? "The anvil has what it needs. No commission remains. The next wall will hold."
                    : "No work on the bench. Come back when Ironvault is open and the forge has something to answer.";
            if (pool == ToveQuestIds)
                return finished
                    ? "The last chart is inked. No one has to walk that dark blind."
                    : "My table is bare. Return when the ossuary opens and the camp needs a true map.";
            if (pool == VesperQuestIds)
                return finished
                    ? "The price is paid. The dead walk for the camp now, not against it."
                    : "I keep the price. Come back when you can pay it, if you want the dead to answer us.";

            return finished
                ? "You have walked every path I know. The fire is holding. I have no new task."
                : "The circle is quiet until the pendant is home. Without it, the dead do not stop.";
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
                QuestId.BramsRoad => "Bram",
                QuestId.SablesFen => "Sable",
                QuestId.SablesGate => "Sable",
                QuestId.IseultsVerse => "Iseult",
                QuestId.IseultsSilence => "Iseult",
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
                case QuestId.BramsRoad:
                    GameSave.QuestBramsRoadAccepted = true;
                    return true;
                case QuestId.SablesFen:
                    GameSave.QuestSablesFenAccepted = true;
                    return true;
                case QuestId.SablesGate:
                    GameSave.QuestSablesGateAccepted = true;
                    return true;
                case QuestId.IseultsVerse:
                    GameSave.QuestIseultsVerseAccepted = true;
                    return true;
                case QuestId.IseultsSilence:
                    GameSave.QuestIseultsSilenceAccepted = true;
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
                    if (!GameSave.QuestBrensWatchMilestone
                        && !(FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 50))
                        return false;
                    GameSave.QuestBrensWatchMilestone = true;
                    GameSave.QuestBrensWatchCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.CorvinsOmen:
                    if (!GameSave.QuestCorvinsOmenMilestone
                        && !(FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 75))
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
                    if (!GameSave.QuestBrensLongWatchMilestone
                        && !(FrontHistoricalBestCounts() && GameSave.UnlimitedHighestRoundReached >= 100))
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

                case QuestId.BramsRoad:
                    if (!GameSave.QuestBramsRoadBossDefeated && !GameSave.CryptSurvivalCleared)
                        return false;
                    GameSave.QuestBramsRoadBossDefeated = true;
                    GameSave.QuestBramsRoadCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.SablesFen:
                    if (!GameSave.QuestSablesFenMilestone) return false;
                    GameSave.QuestSablesFenCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.SablesGate:
                    if (!GameSave.QuestSablesGateBossDefeated && !GameSave.CinderfenSurvivalCleared)
                        return false;
                    GameSave.QuestSablesGateBossDefeated = true;
                    GameSave.QuestSablesGateCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.IseultsVerse:
                    if (!GameSave.QuestIseultsVerseMilestone) return false;
                    GameSave.QuestIseultsVerseCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
                    return true;

                case QuestId.IseultsSilence:
                    if (!GameSave.QuestIseultsSilenceBossDefeated && !GameSave.HollowChoirSurvivalCleared)
                        return false;
                    GameSave.QuestIseultsSilenceBossDefeated = true;
                    GameSave.QuestIseultsSilenceCompleted = true;
                    AwardGold(def.GoldReward, out goldAwarded);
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
            GameSave.QuestBramsRoadBossDefeated = true;
        }

        public static void NotifyCinderfenRoundSixtyCleared()
        {
            GameSave.QuestSablesGateBossDefeated = true;
        }

        public static void NotifyHollowChoirRoundSeventyCleared()
        {
            GameSave.QuestIseultsSilenceBossDefeated = true;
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
                && round >= 8
                && GetProgress(QuestId.KaelsRecon) == QuestProgress.Active)
            {
                GameSave.QuestKaelsReconMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Outside
                && round >= 12
                && GetProgress(QuestId.MirasStock) == QuestProgress.Active)
            {
                GameSave.QuestMirasStockMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Outside
                && round >= 18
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

            if (mapKind == SurvivalMapKind.Cinderfen
                && round >= 25
                && GetProgress(QuestId.SablesFen) == QuestProgress.Active)
            {
                GameSave.QuestSablesFenMilestone = true;
            }

            if (mapKind == SurvivalMapKind.HollowChoir
                && round >= 35
                && GetProgress(QuestId.IseultsVerse) == QuestProgress.Active)
            {
                GameSave.QuestIseultsVerseMilestone = true;
            }

            if (mapKind == SurvivalMapKind.Unlimited)
                NotifyUnlimitedRound(round);
        }

        /// <summary>A finished task whose giver also has the next task, so it can be handed off in the run.</summary>
        public readonly struct FieldQuestHandoff
        {
            public QuestId Ready { get; }
            public QuestId Follow { get; }

            public FieldQuestHandoff(QuestId ready, QuestId follow)
            {
                Ready = ready;
                Follow = follow;
            }
        }

        static readonly (SurvivalMapKind Map, QuestId Ready, QuestId Follow)[] FieldHandoffRules =
        {
            (SurvivalMapKind.Outside, QuestId.KaelsRecon, QuestId.KaelsFlank),
            (SurvivalMapKind.Outside, QuestId.MirasStock, QuestId.MirasWardrobe),
            (SurvivalMapKind.Outside, QuestId.GrandWizardsPeril, QuestId.WardensPath),
            (SurvivalMapKind.Inside, QuestId.NessasSalve, QuestId.NessasLongBrew),
            (SurvivalMapKind.Dungeon, QuestId.GarricksAnvil, QuestId.GarricksEdge),
            (SurvivalMapKind.Crypt, QuestId.TovesChart, QuestId.TovesDepths),
            (SurvivalMapKind.Unlimited, QuestId.BrensWatch, QuestId.BrensLongWatch),
            (SurvivalMapKind.Unlimited, QuestId.CorvinsOmen, QuestId.CorvinsShade),
            (SurvivalMapKind.Unlimited, QuestId.CorvinsShade, QuestId.AshCrownRising),
            (SurvivalMapKind.Cinderfen, QuestId.SablesFen, QuestId.SablesGate),
            (SurvivalMapKind.HollowChoir, QuestId.IseultsVerse, QuestId.IseultsSilence)
        };

        static readonly List<FieldQuestHandoff> FieldHandoffBuffer = new();

        /// <summary>
        /// Ready quests on this map whose next task opens the moment they are turned in.
        /// The returned list is reused on the next call.
        /// </summary>
        public static List<FieldQuestHandoff> GetFieldHandoffs(SurvivalMapKind map)
        {
            FieldHandoffBuffer.Clear();
            for (var i = 0; i < FieldHandoffRules.Length; i++)
            {
                var rule = FieldHandoffRules[i];
                if (rule.Map != map) continue;
                TryAddFieldHandoff(rule.Ready, rule.Follow);
            }

            if (map == SurvivalMapKind.Inside
                && GameSave.QuestBrensWatchCompleted)
            {
                TryAddFieldHandoff(QuestId.GreyWizardsCrow, QuestId.CorvinsOmen);
            }

            return FieldHandoffBuffer;
        }

        static void TryAddFieldHandoff(QuestId ready, QuestId follow)
        {
            if (GetProgress(ready) != QuestProgress.ReadyToTurnIn) return;
            if (GetProgress(follow) == QuestProgress.Completed) return;
            FieldHandoffBuffer.Add(new FieldQuestHandoff(ready, follow));
        }

        public static string BuildFieldHandoffBody(QuestId ready, QuestId follow)
        {
            var body = GetQuestBodyText(ready, QuestProgress.ReadyToTurnIn);
            if (!TryGet(follow, out var next)) return body;
            return $"{body}\n\nNext: {next.Title}\n{next.ActiveStatusHint}";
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

            if (id == QuestId.LyraVigil && GameSave.HasPrestiged)
            {
                return progress switch
                {
                    QuestProgress.Available => "The ossuary was quiet once. The gift woke the stone under it. Kill the round 50 Minotaur again. The gate opens Cinderfen.",
                    QuestProgress.Active => "Silent Ossuary round 50. The Minotaur again. The gate opens Cinderfen.",
                    QuestProgress.ReadyToTurnIn => "You silenced it. Cinderfen is open. Bram and Sable have the next road. Take the gold.",
                    QuestProgress.Completed => "The vigil held a second time. Cinderfen is the next road.",
                    _ => "Come back when you are ready for a new task."
                };
            }

            if (id == QuestId.BramsRoad
                && progress == QuestProgress.ReadyToTurnIn
                && !GameSave.CryptSurvivalCleared)
            {
                return "The beast is down. Take the gate it dropped. That opens Cinderfen.";
            }

            if (id == QuestId.SablesGate
                && progress == QuestProgress.ReadyToTurnIn
                && !GameSave.CinderfenSurvivalCleared)
            {
                return "The lord is down. Take the gate it dropped. That opens the Hollow Choir.";
            }

            if (id == QuestId.IseultsSilence
                && progress == QuestProgress.ReadyToTurnIn
                && !GameSave.HollowChoirSurvivalCleared)
            {
                return "The thing is down. Take the gate it dropped. That opens the Endless Front.";
            }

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
                    return "Recon is filed. When you are ready, take Kael's Flank — Emberwilds through round 18.";
                if (flank == QuestProgress.Active || flank == QuestProgress.ReadyToTurnIn)
                    return "The flank is still open — Emberwilds R18, then report back.";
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

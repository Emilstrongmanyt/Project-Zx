using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.UI;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// Door dropped after clearing Emberwilds (Outside) survival round 20.
    /// Entering shows a win recap (Camp / Enter Warded Halls).
    /// </summary>
    public class ArenaDoor : MonoBehaviour
    {
        bool _used;

        public static void Spawn(Vector3 position)
        {
            var door = GameFactory.CreateArenaDoor(position);
            door.AddComponent<ArenaDoor>();
        }

        public bool TryEnter(Transform player)
        {
            if (_used || player == null) return false;
            if (Vector2.Distance(player.position, transform.position) > 2.2f) return false;

            _used = true;
            Achievements.UnlockDungeonDelver();
            GameSave.InsideMapUnlocked = true;
            GameSave.TryGrantStageOneHeroTalent();
            // Next Emberwilds start still runs past the door. Side quests finish by R18.
            GameSave.EmberwildsDoorEntered = true;

            var stats = player.GetComponent<PlayerStats>();
            stats?.BankRunGoldToSave();

            var session = SurvivalSession.Instance;
            if (session != null)
            {
                session.BeginStageClearExit(
                    nextMap: SurvivalMapKind.Inside,
                    title: "Emberwilds Cleared!",
                    unlockSummary: GameSave.HasUnspentHeroTalent
                        ? "Warded Halls Survival unlocked!\nSpearman class unlocked at camp.\nChoose a hero talent with Sage Elowen."
                        : "Warded Halls Survival unlocked!\nSpearman class unlocked at camp.");
            }
            else
            {
                GameSessionContext.ClearPendingNextMap();
                GameFactory.LoadScene(GameScenes.MainMenuMap);
            }

            return true;
        }
    }
}

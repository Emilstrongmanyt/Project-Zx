using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// Gate after Hollow Choir round 70. Entering clears the nave and opens the Endless Front again.
    /// This type is the only new writer of <see cref="GameSave.UnlimitedMapUnlocked"/>.
    /// </summary>
    public class ArenaChoirGate : MonoBehaviour
    {
        bool _used;

        public static void Spawn(Vector3 position)
        {
            var gate = GameFactory.CreateArenaChoirGate(position);
            gate.AddComponent<ArenaChoirGate>();
        }

        public bool TryEnter(Transform player)
        {
            if (_used || player == null) return false;
            if (!GameSave.HasPrestiged) return false;
            if (Vector2.Distance(player.position, transform.position) > 2.2f) return false;

            _used = true;
            GameSave.HollowChoirSurvivalCleared = true;
            GameSave.RecordHollowChoirRound(70);
            GameSave.UnlimitedMapUnlocked = true;
            Achievements.UnlockEndlessHorizon();

            var stats = player.GetComponent<PlayerStats>();
            stats?.BankRunGoldToSave();

            var session = SurvivalSession.Instance;
            if (session != null)
            {
                session.BeginStageClearExit(
                    nextMap: null,
                    title: "Hollow Choir Cleared!",
                    unlockSummary: "The Endless Front is open again.\nCaptain Bren has the maps.");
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

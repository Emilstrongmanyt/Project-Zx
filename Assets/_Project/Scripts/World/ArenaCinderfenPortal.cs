using ProjectZx.Core;
using ProjectZx.Player;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// Portal after Cinderfen round 60. Entering clears the fen and opens the Hollow Choir.
    /// Boss death alone does not set the cleared flag.
    /// </summary>
    public class ArenaCinderfenPortal : MonoBehaviour
    {
        bool _used;

        public static void Spawn(Vector3 position)
        {
            var portal = GameFactory.CreateArenaCinderfenPortal(position);
            portal.AddComponent<ArenaCinderfenPortal>();
        }

        public bool TryEnter(Transform player)
        {
            if (_used || player == null) return false;
            if (Vector2.Distance(player.position, transform.position) > 2.2f) return false;

            _used = true;
            GameSave.CinderfenSurvivalCleared = true;
            GameSave.HollowChoirMapUnlocked = true;
            GameSave.RecordCinderfenRound(60);

            var stats = player.GetComponent<PlayerStats>();
            stats?.BankRunGoldToSave();

            var session = SurvivalSession.Instance;
            if (session != null)
            {
                session.BeginStageClearExit(
                    nextMap: SurvivalMapKind.HollowChoir,
                    title: "Cinderfen Cleared!",
                    unlockSummary: "The Hollow Choir is open.\nThe Endless Front stays shut.");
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

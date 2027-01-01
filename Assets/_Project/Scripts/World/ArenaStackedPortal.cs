using ProjectZx.Core;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// In-run stair gate. Floors 1–4 advance. Floor 5 returns to camp. No gold bank and no round keys.
    /// </summary>
    public class ArenaStackedPortal : MonoBehaviour
    {
        bool _used;
        bool _returnCamp;
        int _nextLevel;

        public static ArenaStackedPortal Spawn(Vector3 position, bool returnCamp, int nextLevel)
        {
            var gate = GameFactory.CreateArenaVictoryGate(position);
            gate.name = "ArenaStackedPortal";
            var portal = gate.AddComponent<ArenaStackedPortal>();
            portal._returnCamp = returnCamp;
            portal._nextLevel = nextLevel;
            return portal;
        }

        public bool TryEnter(Transform player)
        {
            if (_used || player == null) return false;
            if (Vector2.Distance(player.position, transform.position) > 2.2f) return false;

            var session = StackedFrontSession.Instance;
            if (session == null) return false;

            _used = true;
            if (_returnCamp)
                session.CompleteRun();
            else
                session.BeginFloor(_nextLevel);
            return true;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using ProjectZx.Core;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.World
{
    /// <summary>
    /// Fixed stair floor. Owns its tile loop so the field stays land at border depth 0.
    /// CreateTiledField would paint a water collar inside the playable walls.
    /// </summary>
    public class StackedFrontBaker : MonoBehaviour
    {
        public const int TilesPerFrame = 256;
        public const int DestroysPerFrame = 256;

        public int LastBakeFrames { get; private set; }

        GameObject _floorRoot;
        GameObject _wallRoot;
        GameObject _propRoot;
        readonly List<Vector2> _bossHomes = new();

        public sealed class Pacer
        {
            int _count;

            /// <summary>True when this destroy fills the frame budget and the caller should yield.</summary>
            public bool Tick()
            {
                _count++;
                if (_count < DestroysPerFrame)
                    return false;
                _count = 0;
                return true;
            }
        }

        public static void ApplyAtmosphere(StackedFrontFloor floor)
        {
            var dungeon = floor.Level >= 3;
            var cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = floor.Level >= 5
                    ? new Color(0.05f, 0.04f, 0.07f)
                    : dungeon
                        ? new Color(0.08f, 0.07f, 0.1f)
                        : new Color(0.22f, 0.12f, 0.08f);
            }

            if (dungeon)
                AudioManager.Instance?.PlayDungeonBgm();
            else
                AudioManager.Instance?.PlayOutsideBgm();
        }

        public IEnumerator DestroyContents(Pacer pace)
        {
            if (pace == null) yield break;
            yield return DestroyChildren(_floorRoot, pace);
            yield return DestroyChildren(_wallRoot, pace);
            yield return DestroyChildren(_propRoot, pace);
            yield return DestroyRoot(_floorRoot, pace);
            _floorRoot = null;
            yield return DestroyRoot(_wallRoot, pace);
            _wallRoot = null;
            yield return DestroyRoot(_propRoot, pace);
            _propRoot = null;
        }

        public IEnumerator Bake(StackedFrontFloor floor)
        {
            LastBakeFrames = 0;
            ApplyAtmosphere(floor);
            CacheHomes(floor);

            _floorRoot = new GameObject("AshstairFloor");
            _wallRoot = new GameObject("AshstairWalls");
            _propRoot = new GameObject("AshstairProps");

            var dungeon = floor.Level >= 3;
            const float tileSize = 1f;
            var cols = Mathf.CeilToInt(floor.OuterWidth / tileSize);
            var rows = Mathf.CeilToInt(floor.OuterHeight / tileSize);
            var originX = -(cols * tileSize) * 0.5f + tileSize * 0.5f;
            var originY = -(rows * tileSize) * 0.5f + tileSize * 0.5f;
            var tint = floor.Level >= 5
                ? new Color(0.55f, 0.42f, 0.5f, 1f)
                : floor.Level >= 4
                    ? new Color(0.62f, 0.36f, 0.28f, 1f)
                    : dungeon ? Color.white : new Color(0.72f, 0.48f, 0.32f, 1f);
            var batch = 0;

            for (var row = 0; row < rows; row++)
            for (var col = 0; col < cols; col++)
            {
                if (batch >= TilesPerFrame)
                {
                    batch = 0;
                    LastBakeFrames++;
                    yield return null;
                }

                var tileIndex = col + row * 7;
                var sprite = dungeon
                    ? ArtLibrary.GetDungeonTile(tileIndex)
                    : ArtLibrary.GetOutsideTile(tileIndex);
                if (sprite == null) continue;

                var pos = new Vector3(originX + col * tileSize, originY + row * tileSize, 0f);
                var tileScale = ArtLibrary.GetTileScale(sprite, tileSize);
                var tile = GameFactory.CreateSprite(
                    $"Tile_{col}_{row}",
                    sprite,
                    pos,
                    tileScale,
                    ArenaBounds.FloorSortOrder);
                var renderer = tile.GetComponent<SpriteRenderer>();
                GameFactory.ApplyFloorMaterialPublic(renderer);
                if (renderer != null)
                    renderer.color = tint;
                tile.transform.SetParent(_floorRoot.transform, true);
                batch++;
            }

            LastBakeFrames++;
            BuildWalls(floor);
            PlaceLandmarks(floor);
        }

        void CacheHomes(StackedFrontFloor floor)
        {
            _bossHomes.Clear();
            var bosses = floor.Bosses;
            if (bosses == null) return;
            for (var i = 0; i < bosses.Length; i++)
                _bossHomes.Add(bosses[i].Home);
        }

        void BuildWalls(StackedFrontFloor floor)
        {
            var parent = _wallRoot.transform;
            var x = floor.PlayableHalf.x;
            var y = floor.PlayableHalf.y;
            AddWall("North", new Vector2(-x, y), new Vector2(x, y), parent);
            AddWall("SouthWest", new Vector2(-x, -y), new Vector2(-2.5f, -y), parent);
            AddWall("SouthEast", new Vector2(2.5f, -y), new Vector2(x, -y), parent);
            AddWall("West", new Vector2(-x, -y), new Vector2(-x, y), parent);
            AddWall("East", new Vector2(x, -y), new Vector2(x, y), parent);

            if (floor.Level == 3)
            {
                AddWall("RibNorthWest", new Vector2(-18f, 16f), new Vector2(-3f, 16f), parent);
                AddWall("RibNorthEast", new Vector2(3f, 16f), new Vector2(18f, 16f), parent);
                AddWall("RibSouthWest", new Vector2(-18f, -16f), new Vector2(-3f, -16f), parent);
                AddWall("RibSouthEast", new Vector2(3f, -16f), new Vector2(18f, -16f), parent);
                AddWall("RibWestSouth", new Vector2(-18f, -16f), new Vector2(-18f, -3f), parent);
                AddWall("RibWestNorth", new Vector2(-18f, 3f), new Vector2(-18f, 16f), parent);
                AddWall("RibEastSouth", new Vector2(18f, -16f), new Vector2(18f, -3f), parent);
                AddWall("RibEastNorth", new Vector2(18f, 3f), new Vector2(18f, 16f), parent);
                return;
            }

            if (floor.Level == 4)
            {
                // Three lanes. The north gap sits west, the south gap sits east.
                AddWall("SpanNorthLeft", new Vector2(-x, 12f), new Vector2(-28f, 12f), parent);
                AddWall("SpanNorthRight", new Vector2(-16f, 12f), new Vector2(x, 12f), parent);
                AddWall("SpanSouthLeft", new Vector2(-x, -12f), new Vector2(16f, -12f), parent);
                AddWall("SpanSouthRight", new Vector2(28f, -12f), new Vector2(x, -12f), parent);
                return;
            }

            if (floor.Level != 5) return;

            // Inner ring with a gate on each side. The crown stands in the middle.
            AddWall("CrownNorthWest", new Vector2(-16f, 16f), new Vector2(-4f, 16f), parent);
            AddWall("CrownNorthEast", new Vector2(4f, 16f), new Vector2(16f, 16f), parent);
            AddWall("CrownSouthWest", new Vector2(-16f, -16f), new Vector2(-4f, -16f), parent);
            AddWall("CrownSouthEast", new Vector2(4f, -16f), new Vector2(16f, -16f), parent);
            AddWall("CrownWestSouth", new Vector2(-16f, -16f), new Vector2(-16f, -4f), parent);
            AddWall("CrownWestNorth", new Vector2(-16f, 4f), new Vector2(-16f, 16f), parent);
            AddWall("CrownEastSouth", new Vector2(16f, -16f), new Vector2(16f, -4f), parent);
            AddWall("CrownEastNorth", new Vector2(16f, 4f), new Vector2(16f, 16f), parent);
        }

        static void AddWall(string name, Vector2 from, Vector2 to, Transform parent)
        {
            var delta = to - from;
            var length = delta.magnitude;
            if (length < 0.2f) return;

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = (from + to) * 0.5f;
            go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.freezeRotation = true;

            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(length, 0.8f);
            box.edgeRadius = 0.15f;
        }

        void PlaceLandmarks(StackedFrontFloor floor)
        {
            switch (floor.Level)
            {
                case 1:
                    PlaceSolidSprite("Well", "prop_18_TX_Props_Well", new Vector2(-14f, 10f), 2.15f, 1.5f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(14f, -8f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-16f, -6f), 2f, 1.1f);
                    PlaceRock(new Vector2(12f, 10f));
                    PlaceRock(new Vector2(16f, 8f));
                    PlaceRock(new Vector2(-8f, -14f));
                    PlaceBrazier(new Vector2(5f, 8f));
                    PlaceBrazier(new Vector2(-5f, -8f));
                    break;
                case 2:
                    PlacePillarRow();
                    break;
                case 3:
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-24f, 0f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-24f, 12f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(24f, 0f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(24f, -12f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-10f, 22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(10f, 22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-10f, -22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(10f, -22f), 2f, 1.1f);
                    break;
                case 4:
                    PlaceBrazier(new Vector2(-36f, 22f));
                    PlaceBrazier(new Vector2(36f, 22f));
                    PlaceBrazier(new Vector2(-36f, 0f));
                    PlaceBrazier(new Vector2(36f, -22f));
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(0f, 22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(0f, -22f), 2f, 1.1f);
                    break;
                case 5:
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-22f, 22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(22f, 22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(-22f, -22f), 2f, 1.1f);
                    PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(22f, -22f), 2f, 1.1f);
                    PlaceBrazier(new Vector2(-30f, 0f));
                    PlaceBrazier(new Vector2(30f, 0f));
                    break;
            }
        }

        void PlacePillarRow()
        {
            float[] xs = { -24f, -16f, -8f, 8f, 16f, 24f };
            float[] ys = { 8f, -8f };
            for (var y = 0; y < ys.Length; y++)
            for (var x = 0; x < xs.Length; x++)
                PlaceSolidSprite("Pillar", "rock_21_TX_Props_Pillar", new Vector2(xs[x], ys[y]), 2f, 1.1f);
        }

        void PlaceSolidSprite(string name, string resource, Vector2 point, float scale, float worldRadius)
        {
            if (InsideBossPad(point)) return;
            var sprite = ArtLibrary.CampSupplySprite(resource);
            if (sprite == null)
            {
                Debug.LogWarning($"[ProjectZx] Ashstair missing prop sprite {resource}.");
                return;
            }

            var go = GameFactory.CreateSprite(name, sprite, new Vector3(point.x, point.y, 0f), scale, 4);
            go.AddComponent<YSortRenderer>().Configure(2);
            go.AddComponent<ArenaObstacle>();
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = worldRadius / Mathf.Max(0.001f, scale);
            col.offset = Vector2.zero;
            col.isTrigger = false;
            go.transform.SetParent(_propRoot.transform, true);
        }

        void PlaceRock(Vector2 point)
        {
            if (InsideBossPad(point)) return;
            var go = GameFactory.CreateStoneObstacle(new Vector3(point.x, point.y, 0f), 1f);
            var circle = go.GetComponent<CircleCollider2D>();
            if (circle == null)
                circle = go.AddComponent<CircleCollider2D>();
            var scale = Mathf.Max(0.001f, go.transform.localScale.x);
            circle.radius = 1f / scale;
            circle.offset = Vector2.zero;
            circle.isTrigger = false;
            go.transform.SetParent(_propRoot.transform, true);
        }

        void PlaceBrazier(Vector2 point)
        {
            if (InsideBossPad(point)) return;
            var sprite = ArtLibrary.CampSupplySprite("rock_20_TX_Props_Stone_Lantern");
            if (sprite == null)
            {
                Debug.LogWarning("[ProjectZx] Ashstair missing lantern sprite.");
                return;
            }

            var go = GameFactory.CreateSprite("Brazier", sprite, new Vector3(point.x, point.y, 0f), 1.6f, 4);
            var renderer = go.GetComponent<SpriteRenderer>();
            if (renderer != null)
                renderer.color = new Color(1f, 0.5f, 0.25f, 1f);
            go.AddComponent<YSortRenderer>().Configure(2);
            go.transform.SetParent(_propRoot.transform, true);
        }

        bool InsideBossPad(Vector2 point)
        {
            for (var i = 0; i < _bossHomes.Count; i++)
            {
                if (Vector2.Distance(point, _bossHomes[i]) > StackedFrontCatalog.BossPropClearRadius)
                    continue;
                Debug.LogWarning($"[ProjectZx] Ashstair prop at {point} is inside a boss pad and was skipped.");
                return true;
            }

            return false;
        }

        static IEnumerator DestroyChildren(GameObject root, Pacer pace)
        {
            if (root == null) yield break;
            var transform = root.transform;
            var count = transform.childCount;
            var kids = new GameObject[count];
            for (var i = 0; i < count; i++)
                kids[i] = transform.GetChild(i).gameObject;

            for (var i = 0; i < kids.Length; i++)
            {
                if (kids[i] == null) continue;
                Destroy(kids[i]);
                if (pace.Tick())
                    yield return null;
            }
        }

        static IEnumerator DestroyRoot(GameObject root, Pacer pace)
        {
            if (root == null) yield break;
            Destroy(root);
            if (pace.Tick())
                yield return null;
        }
    }
}

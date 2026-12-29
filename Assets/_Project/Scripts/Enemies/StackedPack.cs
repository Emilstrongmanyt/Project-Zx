using System.Collections.Generic;
using ProjectZx.Waves;
using UnityEngine;

namespace ProjectZx.Enemies
{
    /// <summary>
    /// One stair pack. Roam stays inside the anchor disc until CommitHunt, then chase is sticky.
    /// </summary>
    public sealed class StackedPack
    {
        readonly List<EnemyActor> _members = new();

        public Vector2 Anchor { get; set; }
        public bool Hunting { get; private set; }

        /// <summary>
        /// Session clears this during the spawn lock. Roam and CommitHunt both no-op while it is false.
        /// Default allows roam; this PR has no session.
        /// </summary>
        public bool AllowRoam { get; set; } = true;

        public IReadOnlyList<EnemyActor> Members => _members;

        public StackedPack(Vector2 anchor)
        {
            Anchor = anchor;
        }

        public void Add(EnemyActor member)
        {
            if (member == null || _members.Contains(member)) return;
            _members.Add(member);
            member.AssignStackedPack(this);
        }

        public void CommitHunt()
        {
            if (!AllowRoam || Hunting) return;
            Hunting = true;
        }

        /// <summary>Point inside the roam disc. False while forbidden or already hunting.</summary>
        public bool Roam(out Vector2 point)
        {
            point = Anchor;
            if (!AllowRoam || Hunting) return false;
            point = Anchor + Random.insideUnitCircle * StackedFrontCatalog.RoamRadius;
            return true;
        }
    }
}

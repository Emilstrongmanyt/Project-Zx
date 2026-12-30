using System.Collections.Generic;
using ProjectZx.Combat;
using ProjectZx.Core;
using ProjectZx.HeroEditor;
using ProjectZx.UI;
using ProjectZx.Enemies;
using ProjectZx.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace ProjectZx.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TapMovement : MonoBehaviour
    {
        const float ArrivalDistance = 0.12f;
        const float NpcTapRadius = 2.4f;
        // Slightly larger skin + rounded water/tree colliders reduce edge snagging.
        const float CastSkin = 0.08f;
        const float StuckClearDelay = 0.35f;
        float _heroTalentTapTime = -10f;

        /// <summary>Shared with enemy move speed so chases keep the same gap, just slower.</summary>
        public const float MovePaceScale = 0.70f;
        /// <summary>Default walk speed: −15% from the original 4.5, then the shared pace scale.</summary>
        public const float DefaultBaseSpeed = 4.5f * 0.85f * MovePaceScale;

        [SerializeField] float baseSpeed = DefaultBaseSpeed;
        [SerializeField] bool allowNpcInteraction = true;

        /// <summary>Current world move speed (shop + run multipliers applied).</summary>
        public float CurrentMoveSpeed => GetSpeed();

        /// <summary>True while the joystick, a walk target, or body velocity is moving this hero.</summary>
        public bool IsMoving
        {
            get
            {
                var joyDir = GameSave.UsesJoystickMovement && MovementJoystick.Instance != null
                    ? MovementJoystick.Instance.Direction
                    : Vector2.zero;
                return joyDir.sqrMagnitude > 0.01f
                       || PadDrivingHero()
                       || _moveTarget.HasValue
                       || (_rb != null && _rb.linearVelocity.sqrMagnitude > 0.01f);
            }
        }

        Vector2? _moveTarget;
        NpcInteractable _pendingNpc;
        ArenaDoor _pendingDoor;
        ArenaGateway _pendingGateway;
        ArenaCryptPortal _pendingCryptPortal;
        ArenaVictoryGate _pendingVictoryGate;
        ArenaCinderfenPortal _pendingCinderfenPortal;
        ArenaChoirGate _pendingChoirGate;
        ArenaStackedPortal _pendingStackedPortal;
        static bool _loggedGamepad;
        Camera _camera;
        Rigidbody2D _rb;
        SpriteRenderer _renderer;
        Sprite _idle;
        Sprite _walk;
        Sprite _walkA;
        Sprite _walkB;
        PlayableHero _hero;
        bool _facesRightByDefault;
        float _walkAnimTimer;
        bool _useWalkFrameA = true;
        int _chaseTouchId = -1;
        bool _chaseMouse;
        float _blockedTimer;
        readonly List<RaycastHit2D> _castHits = new();
        HeroEditorCharacterView _heroView;
        PlayerCombat _batter;
        SpearmanCombat _spearman;
        SamuraiCombat _samurai;
        BowmanCombat _bowman;
        MagicianCombat _magician;

        public void Configure(bool npcInteraction, PlayableHero hero = PlayableHero.RollZy)
        {
            allowNpcInteraction = npcInteraction;
            _hero = GameSave.SanitizeHero(hero);
            ApplyHeroSprites();
        }

        void ApplyHeroSprites()
        {
            var set = ArtLibrary.GetHeroSprites(_hero);
            _idle = set.Idle ?? ArtLibrary.PlayerIdle;
            _walkA = set.WalkA ?? ArtLibrary.PlayerWalk;
            _walkB = set.WalkB ?? _walkA;
            _walk = _walkA;
            _facesRightByDefault = set.FacesRightByDefault;
            if (_renderer != null) _renderer.sprite = _idle;
        }

        void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            Touch.onFingerDown += OnFingerDown;
            Touch.onFingerMove += OnFingerMove;
            Touch.onFingerUp += OnFingerUp;
        }

        void OnDisable()
        {
            Touch.onFingerDown -= OnFingerDown;
            Touch.onFingerMove -= OnFingerMove;
            Touch.onFingerUp -= OnFingerUp;
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _camera = ArenaBounds.CachedMainCamera;

            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.useFullKinematicContacts = true;

            CacheCombatViews();
        }

        void CacheCombatViews()
        {
            _heroView = GetComponent<HeroEditorCharacterView>();
            _batter = GetComponent<PlayerCombat>();
            _spearman = GetComponent<SpearmanCombat>();
            _samurai = GetComponent<SamuraiCombat>();
            _bowman = GetComponent<BowmanCombat>();
            _magician = GetComponent<MagicianCombat>();
        }

        void Update()
        {
            MaybeLogGamepad();
            if (GamepadAPressed())
                HandleGamepadA();
            ReadMouse();
            UpdateSprite();
        }

        void FixedUpdate()
        {
            var padStick = ReadGamepadStick();
            if (padStick.sqrMagnitude > 0f)
            {
                var blocked = (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen)
                    || (GameHud.Instance != null && GameHud.Instance.IsGamePaused);
                if (!blocked)
                {
                    _moveTarget = null;
                    _pendingNpc = null;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _chaseTouchId = -1;
                    _chaseMouse = false;
                    _blockedTimer = 0f;
                    MoveByDelta(padStick.normalized * GetSpeed() * Time.fixedDeltaTime);
                    return;
                }
            }

            if (GameSave.UsesJoystickMovement)
            {
                var joystick = MovementJoystick.Instance;
                var joyDir = joystick != null ? joystick.Direction : Vector2.zero;
                if (joyDir.sqrMagnitude > 0.01f)
                {
                    _moveTarget = null;
                    _pendingNpc = null;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _chaseTouchId = -1;
                    _chaseMouse = false;
                    _blockedTimer = 0f;
                    MoveByDelta(joyDir.normalized * GetSpeed() * Time.fixedDeltaTime);
                    return;
                }

                _rb.linearVelocity = Vector2.zero;
                TryCompletePendingNpcInteract();
                TryCompletePendingDoor();
                TryCompletePendingGateway();
                TryCompletePendingCryptPortal();
                TryCompletePendingVictoryGate();
                TryCompletePendingCinderfenPortal();
                TryCompletePendingChoirGate();
                TryCompletePendingStackedPortal();
                return;
            }

            // Tap / hold movement mode only.
            if (_moveTarget == null)
            {
                _rb.linearVelocity = Vector2.zero;
                TryCompletePendingNpcInteract();
                TryCompletePendingDoor();
                TryCompletePendingGateway();
                TryCompletePendingCryptPortal();
                TryCompletePendingVictoryGate();
                TryCompletePendingCinderfenPortal();
                TryCompletePendingChoirGate();
                TryCompletePendingStackedPortal();
                return;
            }

            var target = _moveTarget.Value;
            var delta = target - _rb.position;

            if (delta.magnitude < ArrivalDistance)
            {
                _rb.linearVelocity = Vector2.zero;
                if (_chaseTouchId < 0 && !_chaseMouse)
                    _moveTarget = null;
                TryCompletePendingNpcInteract();
                TryCompletePendingDoor();
                TryCompletePendingGateway();
                TryCompletePendingCryptPortal();
                TryCompletePendingVictoryGate();
                TryCompletePendingCinderfenPortal();
                TryCompletePendingChoirGate();
                TryCompletePendingStackedPortal();
                return;
            }

            var step = GetSpeed() * Time.fixedDeltaTime;
            if (MoveByDelta(Vector2.ClampMagnitude(delta, step)))
                _blockedTimer = 0f;
            else
                _blockedTimer += Time.fixedDeltaTime;

            if (_blockedTimer >= StuckClearDelay && _chaseTouchId < 0 && !_chaseMouse)
                _moveTarget = null;

            TryCompletePendingNpcInteract();
            TryCompletePendingDoor();
            TryCompletePendingGateway();
            TryCompletePendingCryptPortal();
            TryCompletePendingVictoryGate();
                TryCompletePendingCinderfenPortal();
                TryCompletePendingChoirGate();
                TryCompletePendingStackedPortal();
        }

        float GetSpeed()
        {
            var stats = GetComponent<PlayerStats>();
            var runSpeed = stats != null ? stats.RunSpeedMultiplier : 1f;
            var hpRatio = stats != null && stats.MaxHp > 0 ? (float)stats.CurrentHp / stats.MaxHp : 1f;
            return baseSpeed * GameSave.SpeedMultiplier * runSpeed
                   * EquipmentCatalog.CombinedMoveSpeedMultiplier()
                   * EquipmentCatalog.LowHealthMoveMultiplier(hpRatio)
                   * HeroTalentController.MoveSpeedMultiplier;
        }

        bool MoveByDelta(Vector2 delta)
        {
            if (delta.sqrMagnitude < 0.00001f)
            {
                _rb.linearVelocity = Vector2.zero;
                return false;
            }

            if (TryMoveDelta(delta, out var hitNormal))
                return true;

            var distance = delta.magnitude;
            var direction = delta / distance;

            if (hitNormal.sqrMagnitude > 0.0001f)
            {
                var slide = direction - Vector2.Dot(direction, hitNormal) * hitNormal;
                if (slide.sqrMagnitude > 0.0001f && TryMoveDelta(slide.normalized * distance, out _))
                    return true;
            }

            var perp = new Vector2(-direction.y, direction.x) * distance;
            if (TryMoveDelta(perp, out _) || TryMoveDelta(-perp, out _))
                return true;

            var blendedA = (direction + perp.normalized).normalized * distance * 0.75f;
            if (TryMoveDelta(blendedA, out _))
                return true;

            var blendedB = (direction - perp.normalized).normalized * distance * 0.75f;
            if (TryMoveDelta(blendedB, out _))
                return true;

            _rb.linearVelocity = Vector2.zero;
            return false;
        }

        bool TryMoveDelta(Vector2 delta, out Vector2 hitNormal)
        {
            hitNormal = Vector2.zero;
            if (delta.sqrMagnitude < 0.00001f) return false;

            var distance = delta.magnitude;
            var direction = delta / distance;
            var filter = new ContactFilter2D();
            filter.useTriggers = false;
            filter.useLayerMask = false;

            _castHits.Clear();
            var hitCount = _rb.Cast(direction, filter, _castHits, distance);
            var allowed = distance;
            if (hitCount > 0)
            {
                var blockingIndex = FindFirstBlockingHit(hitCount);
                if (blockingIndex < 0)
                    allowed = distance;
                else
                {
                    hitNormal = _castHits[blockingIndex].normal;
                    allowed = Mathf.Max(0f, _castHits[blockingIndex].distance - CastSkin);
                }
            }

            if (allowed <= 0.0001f) return false;

            var proposed = _rb.position + direction * allowed;
            ArenaBounds.ConstrainPosition(proposed, out var next, out var wrapDelta);
            // Kinematic: MovePosition only. Setting position AND linearVelocity stacked and
            // roughly doubled speed after the wrap hard-sync change.
            _rb.MovePosition(next);
            _rb.linearVelocity = Vector2.zero;
            // On wrap, force RB/transform sync the same frame so the companion can follow.
            if (wrapDelta.sqrMagnitude > 0.25f)
            {
                _rb.position = next;
                transform.position = new Vector3(next.x, next.y, transform.position.z);
                // Keep one-tap destinations on the same relative side after the torus jump.
                if (_moveTarget.HasValue)
                    _moveTarget = _moveTarget.Value + wrapDelta;
                ArenaBounds.ApplyWorldWrapDelta(wrapDelta);
            }

            return true;
        }

        int FindFirstBlockingHit(int hitCount)
        {
            for (var i = 0; i < hitCount; i++)
            {
                var col = _castHits[i].collider;
                if (col == null) continue;

                var enemy = col.GetComponent<EnemyActor>() ?? col.GetComponentInParent<EnemyActor>();
                if (enemy != null && !enemy.IsAlive) continue;

                return i;
            }

            return -1;
        }

        void OnFingerDown(Finger finger)
        {
            if (finger == null) return;
            BeginPointer(finger.screenPosition, finger.index);
        }

        void OnFingerMove(Finger finger)
        {
            if (finger == null || finger.index != _chaseTouchId) return;
            UpdateChaseTarget(finger.screenPosition);
        }

        void OnFingerUp(Finger finger)
        {
            if (finger == null || finger.index != _chaseTouchId) return;
            EndChase();
        }

        void ReadMouse()
        {
            if (_camera == null) _camera = ArenaBounds.CachedMainCamera;
            if (_camera == null) return;

            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
                BeginPointer(mouse.position.ReadValue(), -1);

            if (_chaseMouse && mouse.leftButton.isPressed)
                UpdateChaseTarget(mouse.position.ReadValue());

            if (_chaseMouse && mouse.leftButton.wasReleasedThisFrame)
                EndChase();
        }

        void BeginPointer(Vector2 screenPos, int touchId)
        {
            if (GameHud.Instance != null && GameHud.Instance.IsGamePaused) return;
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return;
            if (MovementJoystick.Instance != null && MovementJoystick.Instance.IsPointerOver(screenPos)) return;
            if (IsPointerOverBlockingUi(screenPos)) return;
            if (TryConsumeHeroTalentDoubleTap()) return;

            // In joystick mode, taps only walk-to/interact with NPCs and doors (no free move targets).
            if (GameSave.UsesJoystickMovement)
            {
                TrySetMoveTarget(screenPos, isChase: false, movementAllowed: false);
                return;
            }

            _chaseTouchId = touchId;
            _chaseMouse = touchId < 0;
            TrySetMoveTarget(screenPos, isChase: false, movementAllowed: true);
        }

        void UpdateChaseTarget(Vector2 screenPos)
        {
            if (!GameSave.UsesTapHoldMovement) return;
            if (GameHud.Instance != null && GameHud.Instance.IsGamePaused) return;
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return;
            if (MovementJoystick.Instance != null && MovementJoystick.Instance.IsPointerOver(screenPos)) return;
            if (IsPointerOverBlockingUi(screenPos)) return;
            TrySetMoveTarget(screenPos, true, movementAllowed: true);
        }

        void EndChase()
        {
            _chaseTouchId = -1;
            _chaseMouse = false;
        }

        void TrySetMoveTarget(Vector2 screenPos, bool isChase, bool movementAllowed)
        {
            if (_camera == null) _camera = ArenaBounds.CachedMainCamera;
            if (_camera == null) return;

            var world = ScreenToWorld(screenPos);

            if (allowNpcInteraction && TryHandleNpcTap(world, isChase))
                return;

            if (!isChase)
            {
                var door = FindDoorAtTap(world);
                if (door != null)
                {
                    if (door.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingDoor = door;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = door.transform.position;
                    return;
                }

                var gateway = FindGatewayAtTap(world);
                if (gateway != null)
                {
                    if (gateway.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingGateway = gateway;
                    _pendingDoor = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = gateway.transform.position;
                    return;
                }

                var cryptPortal = FindCryptPortalAtTap(world);
                if (cryptPortal != null)
                {
                    if (cryptPortal.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingCryptPortal = cryptPortal;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = cryptPortal.transform.position;
                    return;
                }

                var victory = FindVictoryGateAtTap(world);
                if (victory != null)
                {
                    if (victory.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingVictoryGate = victory;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = victory.transform.position;
                    return;
                }

                var fenPortal = FindCinderfenPortalAtTap(world);
                if (fenPortal != null)
                {
                    if (fenPortal.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingCinderfenPortal = fenPortal;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = fenPortal.transform.position;
                    return;
                }

                var choirGate = FindChoirGateAtTap(world);
                if (choirGate != null)
                {
                    if (choirGate.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingChoirGate = choirGate;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingStackedPortal = null;
                    _pendingNpc = null;
                    _moveTarget = choirGate.transform.position;
                    return;
                }

                var stackedPortal = FindStackedPortalAtTap(world);
                if (stackedPortal != null)
                {
                    if (stackedPortal.TryEnter(transform))
                    {
                        ClearMovement();
                        return;
                    }

                    if (!movementAllowed) return;

                    _pendingStackedPortal = stackedPortal;
                    _pendingDoor = null;
                    _pendingGateway = null;
                    _pendingCryptPortal = null;
                    _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingNpc = null;
                    _moveTarget = stackedPortal.transform.position;
                    return;
                }
            }

            if (!movementAllowed) return;

            if (isChase)
            {
                _pendingNpc = null;
                _pendingDoor = null;
                _pendingGateway = null;
                _pendingCryptPortal = null;
                _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
            }

            if (IsWaterAt(world)) return;

            _moveTarget = world;
        }

        static bool IsWaterAt(Vector2 world)
        {
            var hits = Physics2D.OverlapPointAll(world);
            foreach (var hit in hits)
            {
                if (hit == null) continue;
                if (hit.GetComponent<WaterTile>() != null || hit.GetComponentInParent<WaterTile>() != null)
                    return true;
            }

            return false;
        }

        bool TryHandleNpcTap(Vector2 world, bool isChase)
        {
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return false;

            var npc = FindNpcAtTap(world);
            if (npc == null) return false;

            if (npc.TryInteract(transform))
            {
                ClearMovement();
                return true;
            }

            if (isChase) return false;

            _pendingNpc = npc;
            _pendingDoor = null;
            _pendingGateway = null;
            _pendingCryptPortal = null;
            _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
            _moveTarget = npc.transform.position;
            return true;
        }

        void TryCompletePendingNpcInteract()
        {
            if (_pendingNpc == null) return;
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return;
            if (!NpcInRange(_pendingNpc)) return;

            if (_pendingNpc.TryInteract(transform))
                ClearMovement();
        }

        void TryCompletePendingDoor()
        {
            if (_pendingDoor == null) return;
            if (Vector2.Distance(transform.position, _pendingDoor.transform.position) > 2.2f) return;
            if (_pendingDoor.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingGateway()
        {
            if (_pendingGateway == null) return;
            if (Vector2.Distance(transform.position, _pendingGateway.transform.position) > 2.2f) return;
            if (_pendingGateway.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingCryptPortal()
        {
            if (_pendingCryptPortal == null) return;
            if (Vector2.Distance(transform.position, _pendingCryptPortal.transform.position) > 2.2f) return;
            if (_pendingCryptPortal.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingVictoryGate()
        {
            if (_pendingVictoryGate == null) return;
            if (Vector2.Distance(transform.position, _pendingVictoryGate.transform.position) > 2.2f) return;
            if (_pendingVictoryGate.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingCinderfenPortal()
        {
            if (_pendingCinderfenPortal == null) return;
            if (Vector2.Distance(transform.position, _pendingCinderfenPortal.transform.position) > 2.2f) return;
            if (_pendingCinderfenPortal.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingChoirGate()
        {
            if (_pendingChoirGate == null) return;
            if (Vector2.Distance(transform.position, _pendingChoirGate.transform.position) > 2.2f) return;
            if (_pendingChoirGate.TryEnter(transform))
                ClearMovement();
        }

        void TryCompletePendingStackedPortal()
        {
            if (_pendingStackedPortal == null) return;
            if (Vector2.Distance(transform.position, _pendingStackedPortal.transform.position) > 2.2f) return;
            if (_pendingStackedPortal.TryEnter(transform))
                ClearMovement();
        }

        static ArenaStackedPortal FindStackedPortalAtTap(Vector2 worldPos)
        {
            var portals = UnityEngine.Object.FindObjectsByType<ArenaStackedPortal>();
            ArenaStackedPortal best = null;
            var bestDist = float.MaxValue;

            foreach (var portal in portals)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(worldPos, portal.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = portal;
            }

            return best;
        }

        static ArenaDoor FindDoorAtTap(Vector2 worldPos)
        {
            var doors = UnityEngine.Object.FindObjectsByType<ArenaDoor>();
            ArenaDoor best = null;
            var bestDist = float.MaxValue;

            foreach (var door in doors)
            {
                if (door == null) continue;
                var dist = Vector2.Distance(worldPos, door.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = door;
            }

            return best;
        }

        static ArenaVictoryGate FindVictoryGateAtTap(Vector2 worldPos)
        {
            var gates = UnityEngine.Object.FindObjectsByType<ArenaVictoryGate>();
            ArenaVictoryGate best = null;
            var bestDist = float.MaxValue;

            foreach (var gate in gates)
            {
                if (gate == null) continue;
                var dist = Vector2.Distance(worldPos, gate.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = gate;
            }

            return best;
        }

        static ArenaCinderfenPortal FindCinderfenPortalAtTap(Vector2 worldPos)
        {
            var portals = UnityEngine.Object.FindObjectsByType<ArenaCinderfenPortal>();
            ArenaCinderfenPortal best = null;
            var bestDist = float.MaxValue;

            foreach (var portal in portals)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(worldPos, portal.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = portal;
            }

            return best;
        }

        static ArenaChoirGate FindChoirGateAtTap(Vector2 worldPos)
        {
            var gates = UnityEngine.Object.FindObjectsByType<ArenaChoirGate>();
            ArenaChoirGate best = null;
            var bestDist = float.MaxValue;

            foreach (var gate in gates)
            {
                if (gate == null) continue;
                var dist = Vector2.Distance(worldPos, gate.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = gate;
            }

            return best;
        }

        static ArenaCryptPortal FindCryptPortalAtTap(Vector2 worldPos)
        {
            var portals = UnityEngine.Object.FindObjectsByType<ArenaCryptPortal>();
            ArenaCryptPortal best = null;
            var bestDist = float.MaxValue;

            foreach (var portal in portals)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(worldPos, portal.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = portal;
            }

            return best;
        }

        static ArenaGateway FindGatewayAtTap(Vector2 worldPos)
        {
            var gateways = UnityEngine.Object.FindObjectsByType<ArenaGateway>();
            ArenaGateway best = null;
            var bestDist = float.MaxValue;

            foreach (var gateway in gateways)
            {
                if (gateway == null) continue;
                var dist = Vector2.Distance(worldPos, gateway.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = gateway;
            }

            return best;
        }

        bool NpcInRange(NpcInteractable npc)
        {
            if (npc == null) return false;
            return Vector2.Distance(transform.position, npc.transform.position) <= npc.InteractRangeWorld;
        }

        static NpcInteractable FindNpcAtTap(Vector2 worldPos)
        {
            var npcs = UnityEngine.Object.FindObjectsByType<NpcInteractable>();
            NpcInteractable best = null;
            var bestDist = float.MaxValue;

            foreach (var npc in npcs)
            {
                if (npc == null) continue;
                var dist = Vector2.Distance(worldPos, npc.transform.position);
                if (dist > NpcTapRadius || dist >= bestDist) continue;
                bestDist = dist;
                best = npc;
            }

            return best;
        }

        bool TryConsumeHeroTalentDoubleTap()
        {
            if (GameHud.Instance == null) return false;
            var id = GameSave.ChosenHeroTalent;
            if (!HeroTalentCatalog.IsTierOne(id)) return false;

            var now = Time.unscaledTime;
            if (now - _heroTalentTapTime > HeroTalentCatalog.DoubleTapSeconds)
            {
                _heroTalentTapTime = now;
                return false;
            }

            return ActivateDoubleTapAction();
        }

        bool ActivateDoubleTapAction()
        {
            if (GameHud.Instance == null) return false;
            var id = GameSave.ChosenHeroTalent;
            if (!HeroTalentCatalog.IsTierOne(id)) return false;

            _heroTalentTapTime = -10f;
            ClearMovement();

            var talent = GetComponent<HeroTalentController>();
            if (talent == null)
                talent = gameObject.AddComponent<HeroTalentController>();
            talent.TryActivate();
            return true;
        }

        void ClearMovement()
        {
            _moveTarget = null;
            _pendingNpc = null;
            _pendingDoor = null;
            _pendingGateway = null;
            _pendingCryptPortal = null;
            _pendingVictoryGate = null;
                    _pendingCinderfenPortal = null;
                    _pendingChoirGate = null;
                    _pendingStackedPortal = null;
            _chaseTouchId = -1;
            _chaseMouse = false;
            _blockedTimer = 0f;
            _rb.linearVelocity = Vector2.zero;
        }

        bool IsPointerOverBlockingUi(Vector2 screenPos)
        {
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen)
                return true;

            if (EventSystem.current == null) return false;

            var eventData = new PointerEventData(EventSystem.current) { position = screenPos };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            foreach (var result in results)
            {
                if (result.gameObject == null || !result.gameObject.activeInHierarchy) continue;
                if (result.gameObject.GetComponentInParent<Button>() != null) return true;

                var image = result.gameObject.GetComponent<Image>();
                if (image == null || !image.raycastTarget) continue;
                var name = result.gameObject.name;
                if (name == "ShopPanel" || name == "LoadoutPanel" || name == "StatsPanel"
                    || name == "AchievementsPanel" || name == "MapPanel" || name == "LevelUpPanel"
                    || name == "EpicTalentPanel" || name == "FieldQuestPanel" || name == "CampfirePanel" || name == "RetreatPanel"
                    || name == "MenuPanel" || name == "WeaponPathPanel"
                    || name == "EquipmentPanel" || name == "SettingsPanel" || name == "QuestPanel"
                    || name == "ShopInfoPanel" || name == "HeroTalentPanel")
                    return true;
            }

            return false;
        }

        Vector2 ScreenToWorld(Vector2 screen)
        {
            var z = Mathf.Abs(_camera.transform.position.z);
            return _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, z));
        }

        void UpdateSprite()
        {
            if (_heroView == null && _batter == null && _spearman == null
                && _samurai == null && _bowman == null && _magician == null)
                CacheCombatViews();

            var heroView = _heroView;
            var useHeroEditor = heroView != null && heroView.IsReady;

            if (_batter != null && _batter.IsSwinging) return;
            if (_spearman != null && _spearman.IsThrusting) return;
            if (_samurai != null && _samurai.IsSwiping) return;
            if (_bowman != null && _bowman.IsDrawing) return;
            if (_magician != null && _magician.IsCasting) return;

            var padDir = PadDrivingHero() ? ReadGamepadStick() : Vector2.zero;
            var joyDir = padDir.sqrMagnitude > 0f
                ? padDir
                : GameSave.UsesJoystickMovement && MovementJoystick.Instance != null
                    ? MovementJoystick.Instance.Direction
                    : Vector2.zero;
            var moving = joyDir.sqrMagnitude > 0.01f || _moveTarget != null || _rb.linearVelocity.sqrMagnitude > 0.01f;

            if (useHeroEditor)
            {
                heroView.SetMoving(moving);

                var faceXHe = joyDir.sqrMagnitude > 0.01f
                    ? joyDir.x
                    : _moveTarget.HasValue
                        ? _moveTarget.Value.x - transform.position.x
                        : _rb.linearVelocity.x;
                if (faceXHe != 0f)
                    heroView.SetFacing(faceXHe > 0f);
                return;
            }

            if (_renderer == null) return;

            if (!moving)
            {
                _walkAnimTimer = 0f;
                _useWalkFrameA = true;
                _renderer.sprite = _idle;
                return;
            }

            _walkAnimTimer -= Time.deltaTime;
            if (_walkAnimTimer <= 0f)
            {
                _walkAnimTimer = 0.18f;
                _useWalkFrameA = !_useWalkFrameA;
            }

            _renderer.sprite = _useWalkFrameA ? _walkA : _walkB;

            var faceX = joyDir.sqrMagnitude > 0.01f
                ? joyDir.x
                : _moveTarget.HasValue
                    ? _moveTarget.Value.x - transform.position.x
                    : _rb.linearVelocity.x;

            if (faceX == 0f) return;

            _renderer.flipX = _facesRightByDefault ? faceX < 0f : faceX < 0f;
        }

        static Vector2 ReadGamepadStick()
        {
            if (!GameSave.GamepadEnabled) return Vector2.zero;
            var pad = Gamepad.current;
            if (pad == null) return Vector2.zero;
            var stick = pad.leftStick.ReadValue();
            if (stick.sqrMagnitude < 0.19f * 0.19f) return Vector2.zero;
            return Vector2.ClampMagnitude(stick, 1f);
        }

        static bool GamepadAPressed()
        {
            if (!GameSave.GamepadEnabled) return false;
            var pad = Gamepad.current;
            return pad != null && pad.buttonSouth.wasPressedThisFrame;
        }

        static bool PadDrivingHero()
        {
            if (!GameSave.GamepadEnabled) return false;
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return false;
            if (GameHud.Instance != null && GameHud.Instance.IsGamePaused) return false;
            return ReadGamepadStick().sqrMagnitude > 0f;
        }

        static void MaybeLogGamepad()
        {
            if (_loggedGamepad) return;
            var pad = Gamepad.current;
            if (pad == null) return;
            _loggedGamepad = true;
            Debug.Log($"[ProjectZx] Controller connected: {pad.displayName}");
        }

        void HandleGamepadA()
        {
            if (HubUi.Instance != null && HubUi.Instance.IsAnyMenuOpen) return;
            if (GameHud.Instance != null && GameHud.Instance.IsGamePaused) return;
            if (TryInteractNearest()) return;
            ActivateDoubleTapAction();
        }

        bool TryInteractNearest()
        {
            var origin = (Vector2)transform.position;
            var bestDist = float.MaxValue;
            var kind = 0;
            NpcInteractable npcHit = null;
            ArenaDoor doorHit = null;
            ArenaGateway gatewayHit = null;
            ArenaCryptPortal cryptHit = null;
            ArenaVictoryGate victoryHit = null;
            ArenaCinderfenPortal fenHit = null;
            ArenaChoirGate choirHit = null;
            ArenaStackedPortal stairHit = null;

            var npcs = UnityEngine.Object.FindObjectsByType<NpcInteractable>();
            foreach (var npc in npcs)
            {
                if (npc == null) continue;
                var dist = Vector2.Distance(origin, npc.transform.position);
                if (dist > npc.InteractRangeWorld || dist >= bestDist) continue;
                bestDist = dist;
                kind = 1;
                npcHit = npc;
            }

            var doors = UnityEngine.Object.FindObjectsByType<ArenaDoor>();
            foreach (var door in doors)
            {
                if (door == null) continue;
                var dist = Vector2.Distance(origin, door.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 2;
                doorHit = door;
            }

            var gateways = UnityEngine.Object.FindObjectsByType<ArenaGateway>();
            foreach (var gateway in gateways)
            {
                if (gateway == null) continue;
                var dist = Vector2.Distance(origin, gateway.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 3;
                gatewayHit = gateway;
            }

            var crypts = UnityEngine.Object.FindObjectsByType<ArenaCryptPortal>();
            foreach (var portal in crypts)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(origin, portal.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 4;
                cryptHit = portal;
            }

            var victories = UnityEngine.Object.FindObjectsByType<ArenaVictoryGate>();
            foreach (var gate in victories)
            {
                if (gate == null) continue;
                var dist = Vector2.Distance(origin, gate.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 5;
                victoryHit = gate;
            }

            var fens = UnityEngine.Object.FindObjectsByType<ArenaCinderfenPortal>();
            foreach (var portal in fens)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(origin, portal.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 6;
                fenHit = portal;
            }

            var choirs = UnityEngine.Object.FindObjectsByType<ArenaChoirGate>();
            foreach (var gate in choirs)
            {
                if (gate == null) continue;
                var dist = Vector2.Distance(origin, gate.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 7;
                choirHit = gate;
            }

            var stairs = UnityEngine.Object.FindObjectsByType<ArenaStackedPortal>();
            foreach (var portal in stairs)
            {
                if (portal == null) continue;
                var dist = Vector2.Distance(origin, portal.transform.position);
                if (dist > 2.2f || dist >= bestDist) continue;
                bestDist = dist;
                kind = 8;
                stairHit = portal;
            }

            switch (kind)
            {
                case 1: return npcHit.TryInteract(transform);
                case 2: return doorHit.TryEnter(transform);
                case 3: return gatewayHit.TryEnter(transform);
                case 4: return cryptHit.TryEnter(transform);
                case 5: return victoryHit.TryEnter(transform);
                case 6: return fenHit.TryEnter(transform);
                case 7: return choirHit.TryEnter(transform);
                case 8: return stairHit.TryEnter(transform);
                default: return false;
            }
        }
    }
}